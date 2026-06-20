using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_Laricy.Models
{
    public class ComputerOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Base machine
        [Required]
        [Display(Name = "Base Machine")]
        public string BaseMachine { get; set; }

        // CPU
        [Required]
        public string CPU { get; set; }

        // RAM
        [Required]
        public int RAM { get; set; }

        // Options
        public bool WindowsPro { get; set; }
        public bool LEDLighting { get; set; }
        public bool LiquidCooling { get; set; }

        // Customer name
        [Required]
        public string CustomerName { get; set; }

        // Total cost
        public decimal TotalCost { get; set; }

        // Confirmed
        public bool IsConfirmed { get; set; }

        // Date
        public DateTime OrderDate { get; set; }

    }
}
