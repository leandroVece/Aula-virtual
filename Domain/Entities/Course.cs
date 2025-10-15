using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Course
{

    [Key]
    public int Id { get; set; }


    [Required]
    [MaxLength(250)]
    public string Title { get; set; }

    public string Description { get; set; }

    public Guid UserId { get; set; }

    public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;

    public ICollection<VideoMetadata> Videos { get; set; } = new List<VideoMetadata>();

    // public virtual IUser User { get; set; }
}