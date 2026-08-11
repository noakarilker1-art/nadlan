using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nadlan.Core.DTO
{
    public class BrokerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }           // שם המתווך
        public string PhoneNumber { get; set; }    // מספר טלפון של המתווך
        public string Email { get; set; }
    }
}
