using Nadlan.Core.Models;

namespace ProjectNoaNadlan.Core.Models
{
    public class Broker
    {
        public int Id { get; set; }                // מזהה ייחודי למתווך
        public string Name { get; set; }           // שם המתווך
        public string PhoneNumber { get; set; }    // מספר טלפון של המתווך
        public string Email { get; set; }          // כתובת אימייל של המתווך
        public int ExperienceYears { get; set; }   // שנות ניסיון במקצוע
        public List<Asset> Assets { get; set; } // רשימת נכסים שהמתווך רשום מולם

        public User user { get; set; }
    }
}
