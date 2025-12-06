using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.ComponentModel.DataAnnotations;

namespace PolicyApi.Entity.Models
{
    public class UserPolicyPurchase
    {
        [Key]
        public  int PolicyPurchaseID { get; set; }
        public  int UserID { get; set; }
        public  int PolicyID { get; set; }
        public  DateTime PurchaseDate { get; set; }
        public  decimal PremiumAmount { get; set; }
        public  string Status { get; set; } = "Active";
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UpdateBy { get; set; } = "";



    }
}
