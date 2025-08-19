using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.DriverVM
{
    public class EditDriverVM
    {
        public int Id { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string VehicleNumber { get; set; }

        public bool IsAvailable { get; set; }


    }
}
