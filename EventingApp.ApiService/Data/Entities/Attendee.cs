using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EventingApp.ApiService.Data.Enum;
using Microsoft.EntityFrameworkCore;

namespace EventingApp.ApiService.Data.Entities;

[Table("attendees")]
[Index(nameof(EventId))]
public class Attendee
{
    public const int MinCommentsCharacters = 50;
    public const int MaxCommentsCharacters = 512;
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;
    public Guid UserId { get; set; }
    public Guid  AttendeeId { get; set; }
    public User User { get; set; } = null!;
    public RsvpResponse Response { get; set; } = RsvpResponse.Pending;
   public DateTime ResponseTime { get; set; }
   public DateTime UpdatedTime { get; set; }
   [MinLength(MinCommentsCharacters)]
   [MaxLength(MaxCommentsCharacters)]
   public string? Comment { get; set; } = null!;
   public bool IsOrganizer { get; set; }

}