using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.RestaurantViewModel
{
    public class EditRestaurantVM
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Restaurant Name")]
        public string Name { get; set; }

        public string? UserId { get; set; }
    }
}
