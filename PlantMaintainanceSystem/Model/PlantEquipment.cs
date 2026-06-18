using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestApplication.Model
{
    [Table("PLANT_EQUIPMENT")]
    public class PlantEquipment
    {
        public PlantEquipment()
        {
            Issues = new HashSet<Issue>();
        }

        [Key]
        [Required]
        [StringLength(100)]
        [Column("EQUIPMENT_ID")]
        public string EquipmentID { get; set; }

        [Required]
        [StringLength(255)]
        [Column("EQUIPMENT_NAME")]
        public string EquipmentName { get; set; }

        [Column("SECTION_ID")]
        public int SectionID { get; set; }

        [ForeignKey("SectionID")]
        public PlantSection PlantSection { get; set; }

        public ICollection<Issue> Issues { get; set; }
    }
}
