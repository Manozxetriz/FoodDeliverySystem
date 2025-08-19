using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GlobalEntityLayer.ViewModels.AccountViewModel
{
    public class CreateRestaurantUserVM
    {

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please select a restaurant.")]
        [Display(Name = "Restaurant")]
        public int? RestaurantId { get; set; }  // ✅ Must be nullable

        public List<SelectListItem> Restaurants { get; set; } = new List<SelectListItem>();
    }
}
