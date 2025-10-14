
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Aplication.Common;
using Application.Dto;
using Application.Helpers;
using Application.ingoing;
using Application.Interface;
using Application.outgoing;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;


namespace Application.UseCases;

public class UserUseCases : IUserUseCases
{
    private readonly IUserTokenManager _TokenManager;

    private readonly ITokenService _tokenService;


    private readonly IConfiguration _configuration;

    // private readonly IUserConsentsRepository _userConsents;
    private readonly IUserRepository _userRepository;
    private readonly IEmailUseCases _emailServisces;
    private readonly IMapper _mapper;


    public UserUseCases(
        IUserRepository userRepository,
        IMapper mapper,
        IEmailUseCases emailServisces,
        IUserTokenManager userTokenManager,
        ITokenService tokenService,
        IConfiguration configuration
        )
    {
        _userRepository = userRepository;
        _emailServisces = emailServisces;
        _mapper = mapper;
        _TokenManager = userTokenManager;
        _tokenService = tokenService;
        _configuration = configuration;

    }

    public async Task<TokenType> LoginAsync(LoginUser data)
    {
        var user = await _userRepository.VerifyUser(data.UserName, data.Password);
        if (user.Item1 != null)
        {
            if (user.Item2)
            {
                var token = await _userRepository.GetOtpLoginByAsyn(user.Item1);
                var message = new Message(new string[] { user.Item1.Email! }, "Confirmar Email por el link", token);
                _emailServisces.SendMail(message);
                // Si requiere 2FA, retorna null y el controlador puede manejar el mensaje
                return null;
            }
            // var claims = await _userRepository.AddClaimForUser(user.Item1);
            // var response = _tokenService.GetToken(claims);
            // var TokenRefresh = _tokenService.GenerateRefreshToken();
            // await _TokenManager.SetRefreshTokenAsync(user.Item1, TokenRefresh);
            // return new TokenType()
            // {
            //     TokenAccess = new JwtSecurityTokenHandler().WriteToken(response),
            //     TokenRefresh = TokenRefresh,
            // };
            return await SaveTokens(user.Item1);
        }
        throw new Exception("Usuario o contraseña incorrectos");
    }

    public async Task<TokenType> Login2FAAsync(Login2FARequest data)
    {
        var user = await _userRepository.GetUserInterfaceByNameAsync(data.UserName);
        if (user != null)
        {
            var isValid = await _userRepository.Verify2FA(user, data.Token);
            if (isValid)
            {
                // var claims = await _userRepository.AddClaimForUser(user);
                // var response = _tokenService.GetToken(claims);
                // var TokenRefresh = _tokenService.GenerateRefreshToken();
                // await _TokenManager.SetRefreshTokenAsync(user, TokenRefresh);
                // return new TokenType()
                // {
                //     TokenAccess = new JwtSecurityTokenHandler().WriteToken(response),
                //     TokenRefresh = TokenRefresh,
                // };
                return await SaveTokens(user);
            }
        }
        throw new Exception("Token inválido o usuario incorrecto");
    }

    public async Task<string?> RefreshTokenAsync(string token)
    {
        var res = await IsTokenExpiry(token);
        if (res.Item1) throw new Exception("Token Expirado");

        var jwt = await _tokenService.RenewAccessTokenAsync(res.Item2!);
        if (jwt != null)
        {
            return jwt;
        }
        throw new Exception("Código inválido");
    }

    //Retorno el str por fines de prueba
    public async Task<string> RegisterAsync(RegisterUserWithConsents data)
    {
        var exsit = await _userRepository.UserEmailExist(data.registerUser.Email);
        if (exsit)
            throw new Exception("El usuario Ya existe");


        var createUserResponse = await _userRepository.CreateUserWithTokenAsyn(data.registerUser);
        if (createUserResponse != null)
        {

            // var consents = _mapper.Map<UserConsents>(data.userConsents);
            // consents.Id_userFk = createUserResponse.User.Id;
            // await _userConsents.CreateConsentAsync(consents); //consentimiento
            await _userRepository.AssingRoleToUserAsyn(createUserResponse.User, new List<string> { "user" });

            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(createUserResponse.Token));
            var message = bodyEmail("confirm-email", encodedToken, data.registerUser.Email);
            _emailServisces.SendMail(message);
            return encodedToken;

        }
        return "Error De usuario o contraseña";
    }

    public async Task<(bool Success, string Message)> ConfirmEmailAsync(string token, string email)
    {
        try
        {
            var user = await _userRepository.GetUserByEmail(email);

            if (user == null)
            {
                return (false, "El usuario no existe");
            }
            // Decodifica el token recibido por URL

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            var result = await _userRepository.ConfirmEmailAsync(user, decodedToken);
            if (result.Succeeded)
            {
                return (true, "Correo confirmado correctamente");
            }
            else
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                return (false, $"No se pudo confirmar el correo: {errorMsg}");
            }
        }
        catch (System.Exception ex)
        {
            return (false, "Error al confirmar el correo: " + ex.Message);
        }
    }

    public async Task ForgotPasswordAsync(string email)
    {
        var user = await _userRepository.GetUserByEmail(email);
        if (user != null)
        {
            var token = await _userRepository.GeneratePasswordReset(user);
            var encodedToken = Uri.EscapeDataString(token);
            // var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var message = bodyEmail("reset-password", encodedToken, email);
            _emailServisces.SendMail(message);
            return;
        }
        throw new Exception("El correo no existe");
    }

    public async Task ResetPasswordAsync(PaswordReset data)
    {
        var user = await _userRepository.GetUserByEmail(data.Email);
        if (user != null)
        {
            var reset = await _userRepository.ResetPassword(user, data.Token, data.Password);
            if (!reset.Succeeded)
                throw new Exception(string.Join("; ", reset.Errors.Select(e => e.Description)));
            return;
        }
        throw new Exception("El usuario no Existe");
    }

    public async Task<UserDto> GetUser(Guid id)
    {
        var res = await _userRepository.GetUserById(id);
        return _mapper.Map<UserDto>(res);
    }



    // public async Task<UserPerfil> getPerfil(string id)
    // {
    //     var res = await _userRepository.GetUserPerfil(id);
    //     return res;
    // }

    // public async Task<List<UserListDto>> getUsers(PaginacionUser pag)
    // {
    //     var res = await _userRepository.GetUserList(pag);
    //     return res;
    // }
    private Message bodyEmail(string endpoint, string token, string email)
    {
        var confirmationLink = $"{_configuration["Frontend:BaseUrl"]}/{endpoint}?token={token}&email={email}";
        var htmlBody = EmailTemplateBuilder.GetConfirmationEmail(confirmationLink);

        var message = new Message(new string[] { email! }, "Confirmar Email por el link", htmlBody!) { IsHtml = true };
        return message;
    }

    private async Task<TokenType> SaveTokens(IUser user)
    {
        var daysExpiry = DateTime.Now.AddDays(int.Parse(_configuration["JWT: TokenRefreshInDays"]));
        var claims = await _userRepository.AddClaimForUser(user);
        var response = _tokenService.GetToken(claims);
        var TokenRefresh = _tokenService.GenerateRefreshToken();
        await _TokenManager.SetRefreshTokenAsync(user, TokenRefresh);
        await _TokenManager.SetRefreshTokenExpiryAsync(user, daysExpiry);

        return new TokenType()
        {
            TokenAccess = new JwtSecurityTokenHandler().WriteToken(response),
            TokenRefresh = TokenRefresh,
        };

    }

    private async Task<(bool, IUser?)> IsTokenExpiry(string token)
    {
        var idUser = await _TokenManager.GetIdUserByTokenAsync(token);
        if (idUser == null)
            return (true, null);

        var user = await _userRepository.GetUserById(idUser.Value);
        var expiry = await _TokenManager.GetRefreshTokenExpiryAsync(user);

        if (expiry <= DateTime.Now)
        {
            return (false, user);
        }
        return (true, null);
    }



}