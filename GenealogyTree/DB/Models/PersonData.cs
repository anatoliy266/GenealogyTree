using GenealogyTree.DTO;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GenealogyTree.DB.Models
{
    public enum Sex
    {
        Undefined,
        Male,
        Female,
    }

    [Table("PersonData", Schema = "dbo")]
    [Index(nameof(FatherId), Name = "IX_PersonRef_Father")]
    [Index(nameof(MotherId), Name = "IX_PersonRef_Mother")]
    public class PersonData
    {
        [Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Age { get; set; }
        public DateTimeOffset? Birthday { get; set; }
        public Sex Sex { get; set; }
        public int? FatherId { get; set; }
        [ForeignKey("FatherId")]
        public PersonData? Father { get; set; }
        public int? MotherId { get; set; }
        [ForeignKey("MotherId")]
        public PersonData? Mother { get; set; }

    }
}
