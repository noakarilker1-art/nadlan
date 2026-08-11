using Nadlan.Core.Models;

namespace ProjectNoaNadlan.Core.Models
{
    public class PropertyOwner
    {
        public int Id { get; set; }                // מזהה ייחודי לבעל הנכס
        public string Name { get; set; }           // שם בעל הנכס
        public string PhoneNumber { get; set; }    // מספר טלפון של בעל הנכס
        public string Email { get; set; }          // כתובת אימייל של בעל הנכס
        public List<Asset> Assets { get; set; } // רשימת נכסים שבבעלות בעל הנכס
        public User user { get; set; }
    }
}