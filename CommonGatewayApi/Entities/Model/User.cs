using System.ComponentModel.DataAnnotations;

namespace CommonGatewayApi.Entities.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class UserDTO
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
