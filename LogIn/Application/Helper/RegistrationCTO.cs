using System.ComponentModel.DataAnnotations;

namespace LogIn.Application.Helper
{
    public class RegistrationCTO
    {

        //User Details
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int age { get; set; }
        public bool isSmoker { get; set; }
        public bool hasPreExistingConditions { get; set; }
        public string preExistingConditionList { get; set; }

        //User Credentials
        public string Username { get; set; }
        public string Password { get; set; }

        // Address
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public string roles { get; set; }

    }
}
