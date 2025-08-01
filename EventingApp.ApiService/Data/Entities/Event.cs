using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EventingApp.ApiService.Data.Enum;

namespace EventingApp.ApiService.Data.Entities;

[Table("events")]
public class Event
{
    public const int MaxTitleCharacters = 100;
    public const int MaxDescriptionCharacters = 1024;
    public const int MaxLocationCharacters = 256;
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    [MaxLength(MaxTitleCharacters)]
    public required string Title { get; set; }
    [MaxLength(MaxDescriptionCharacters)]
    public string? Description { get; set; }
    [MaxLength(MaxLocationCharacters)]
    public required string Location { get; set; }
    
    [Required] public required LocationType LocationType { get; set; }
    
    public required Guid CreatedBy { get; set; }
    [ForeignKey(nameof(CreatedBy))] public User Creator { get; set; } //Navigation Property
    
    [Required]public required DateTime StartTime { get; set; }
   [Required] public required DateTime EndTime { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedTIme { get; set; }

    public ICollection<Attendee> Attendees { get; set; } = new List<Attendee>();
}