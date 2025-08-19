using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.RestaurantViewModel
{
    public class CreateRestaurantVM
    {

        [Required]
        [Display(Name = "Restaurant Name")]
        public string Name { get; set; }
    }
}
