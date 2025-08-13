using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Model
{
    public class Car
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Naziv automobila je obavezan.")]
        public String? Title { get; set; }
        public int Year { get; set; }
        [Required(ErrorMessage = "Cena automobila je obavezna.")]
        public decimal Price { get; set; }
    }
}
