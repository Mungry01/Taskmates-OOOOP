using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMates.Data.Entities
{
    [Table("eventsdb")]
    public class EventsDb
    {
        [Key]
        [Column("EventsID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EventsID { get; set; }

        [Column("EventsTitle")]
        [MaxLength(100)]
        public string EventsTitle { get; set; } = string.Empty;

        [Column("EventsDescription")]
        [MaxLength(100)]
        public string EventsDescription { get; set; } = string.Empty;

        [Column("EventsAuthor")]
        [MaxLength(100)]
        public string EventsAuthor { get; set; } = string.Empty;

        [Column("EventsCreatedDate")]
        public DateTime EventsCreatedDate { get; set; }

        [Column("EventsProposedDate")]
        public DateTime? EventsProposedDate { get; set; }

        [Column("EventsParticipants")]
        public int EventsParticipants { get; set; }

        [Column("EventsLikes")]
        public int EventsLikes { get; set; }

        [Column("EventsStatus")]
        public int EventsStatus { get; set; }

        [Column("EventsEndorsedBy")]
        [MaxLength(100)]
        public string EventsEndorsedBy { get; set; } = string.Empty;

        [Column("EventsIsEndorsed")]
        public bool EventsIsEndorsed { get; set; }

        [Column("EventsCommentIDs")]
        public int EventsCommentIDs { get; set; }

        [Column("EventsLikedBy")]
        [MaxLength(100)]
        public string EventsLikedBy { get; set; } = string.Empty;

        [Column("EventsIsFacultyChosen")]
        public bool EventsIsFacultyChosen { get; set; }
    }
}

