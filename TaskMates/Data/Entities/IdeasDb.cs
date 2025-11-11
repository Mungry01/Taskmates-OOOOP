using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMates.Data.Entities
{
    [Table("ideasdb")]
    public class IdeasDb
    {
        [Key]
        [Column("IdeasID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdeasID { get; set; }

        [Column("IdeasTitle")]
        [MaxLength(100)]
        public string IdeasTitle { get; set; } = string.Empty;

        [Column("IdeasDescription")]
        [MaxLength(100)]
        public string IdeasDescription { get; set; } = string.Empty;

        [Column("IdeasCourse")]
        [MaxLength(50)]
        public string IdeasCourse { get; set; } = string.Empty;

        [Column("IdeasAuthor")]
        [MaxLength(100)]
        public string IdeasAuthor { get; set; } = string.Empty;

        [Column("IdeasCreatedDate")]
        public DateTime IdeasCreatedDate { get; set; }

        [Column("IdeasLikes")]
        public int IdeasLikes { get; set; }

        [Column("IdeasVolunteers")]
        public int IdeasVolunteers { get; set; }

        [Column("IdeaEndorsedBy")]
        [MaxLength(100)]
        public string IdeaEndorsedBy { get; set; } = string.Empty;

        [Column("IdeasIsEndorsed")]
        public bool IdeasIsEndorsed { get; set; }

        [Column("IdeasCommentID")]
        public int IdeasCommentID { get; set; }

        [Column("IdeasLikedby")]
        [MaxLength(50)]
        public string IdeasLikedby { get; set; } = string.Empty;

        [Column("IdeasVolunteeredBy")]
        [MaxLength(50)]
        public string IdeasVolunteeredBy { get; set; } = string.Empty;

        [Column("IdeasImages")]
        [MaxLength(50)]
        public string IdeasImages { get; set; } = string.Empty;
    }
}

