using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Core.DTO
{
    public class PropertyOwnerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }           // שם בעל הנכס
        public string PhoneNumber { get; set; }    // מספר טלפון של בעל הנכס
        public string Email { get; set; }
    }
}
