namespace Domain.Entities;

public class VideoMetadata
{
    public Guid Id { get; set; }
    public int? CursoId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public string Category { get; set; }

    public string FileName { get; set; }
    public DateTime DateUpdate { get; set; }

    public int DurationSeconds { get; set; }

    public long SizeBytes { get; set; }

    public bool IsPublic { get; set; }

    public virtual Course Course { get; set; }


}