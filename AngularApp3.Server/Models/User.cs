using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AngularApp3.Server.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Login { get; set; }
        public string Password { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }

        public string Email { get; set; }
        public int Type { get; set; }
        public List<Message> SentMessages { get; }= new List<Message>();
        public List<Message> ReceivedMessages { get; }= new List<Message>();

        public Student Student { get; set; }
        public Teacher Teacher { get; set; }
    }
}
