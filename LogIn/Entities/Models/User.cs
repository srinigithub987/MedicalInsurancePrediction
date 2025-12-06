using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using NuGet.Protocol.Plugins;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LogIn.Entities.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool IsActive { get; set; }
        public UserDetails? UserDetails { get; set; }
        public Address? Address { get; set; }

    }



    public class Credentials
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class UserDetails
    {
        [Key]
        public int Id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int age { get; set; }
        public string email { get; set; }
        public bool isSmoker { get; set; }
        public int noofDependents { get; set; }
        public bool hasPreexistingConditions { get; set; }
        public string PreExistingConditions { get; set; }
        public string roles { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
    public class Address
    {
        [Key]
        public int Id { get; set; }
        public string street { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zipcode { get; set; }
        public string country { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }

}
