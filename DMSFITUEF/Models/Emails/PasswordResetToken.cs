using System.ComponentModel.DataAnnotations;

namespace DMSFITUEF.Models.Emails
{
    public class PasswordResetToken
    {
        [Key]
        public int Id { get; set; }

        public string Email { get; set; }

        public string Token { get; set; }

        public DateTime ExpiredAt { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
