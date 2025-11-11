using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMates.Data.Entities
{
    [Table("profiledb")]
    public class ProfileDb
    {
        [Key]
        [Column("ProfileID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProfileID { get; set; }

        [Column("ProfileUsername")]
        [MaxLength(100)]
        public string ProfileUsername { get; set; } = string.Empty;

        [Column("ProfilePassword")]
        [MaxLength(100)]
        public string ProfilePassword { get; set; } = string.Empty;

        [Column("ProfileName")]
        [MaxLength(100)]
        public string ProfileName { get; set; } = string.Empty;

        [Column("ProfileEmail")]
        [MaxLength(100)]
        public string ProfileEmail { get; set; } = string.Empty;

        [Column("ProfileRole")]
        [MaxLength(100)]
        public string ProfileRole { get; set; } = string.Empty;

        [Column("ProfilePosition")]
        [MaxLength(100)]
        public string ProfilePosition { get; set; } = string.Empty;

        [Column("ProfileDateJoined")]
        public DateTime ProfileDateJoined { get; set; }

        [Column("ProfileSubmittedIdeaIDs")]
        [MaxLength(100)]
        public string ProfileSubmittedIdeaIDs { get; set; } = string.Empty;

        [Column("ProfileSubmittedEventIDs")]
        [MaxLength(100)]
        public string ProfileSubmittedEventIDs { get; set; } = string.Empty;

        [Column("ProfileVolunteerHistory")]
        [MaxLength(100)]
        public string ProfileVolunteerHistory { get; set; } = string.Empty;

        [Column("ProfileEndorsedIdeaIDs")]
        [MaxLength(100)]
        public string ProfileEndorsedIdeaIDs { get; set; } = string.Empty;

        [Column("ProfileEndorsedEventIDs")]
        [MaxLength(100)]
        public string ProfileEndorsedEventIDs { get; set; } = string.Empty;

        [Column("ProfileTotalEventsManaged")]
        public int ProfileTotalEventsManaged { get; set; }

        [Column("ProfileTotalIdeasManaged")]
        public int ProfileTotalIdeasManaged { get; set; }
    }
}

