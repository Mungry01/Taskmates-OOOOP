using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMates.Data.Entities
{
    [Table("commentsdb")]
    public class CommentsDb
    {
        [Key]
        [Column("CommentsID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommentsID { get; set; }

        [Column("CommentsContent")]
        [MaxLength(500)]
        public string CommentsContent { get; set; } = string.Empty;

        [Column("CommentsAuthorName")]
        [MaxLength(100)]
        public string CommentsAuthorName { get; set; } = string.Empty;

        [Column("CommentsAuthorRole")]
        [MaxLength(50)]
        public string CommentsAuthorRole { get; set; } = string.Empty;

        [Column("CommentsCreatedDate")]
        public DateTime CommentsCreatedDate { get; set; }

        [Column("CommentsItemID")]
        [MaxLength(50)]
        public string CommentsItemID { get; set; } = string.Empty;

        [Column("CommentsItemType")]
        [MaxLength(50)]
        public string CommentsItemType { get; set; } = string.Empty;
    }
}

