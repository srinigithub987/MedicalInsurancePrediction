using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using NuGet.Protocol.Plugins;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PolicyApi.Entity.Models
{
    public class Questionnaire 
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public string QuestionSchemaJson { get; set; }
        public DateTime CreatedDate { get; set; }
        public PolicySuggession PolicySuggession { get; set; }
    
    }

    public class QuestionnaireMaster
    {
         [Key]
        public int Id { get; set; }
        public int DisplayOrder { get; set; }
        public string Question { get; set; }
        public string Type { get; set; } // text, number, select, boolean, multi_select
        public string? Options { get; set; } // JSON array as text
        public string Tag { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class PolicyMaster
    {
        [Key]
        public Guid PolicyId { get; set; }
        public string? PolicyCode { get; set; }
        public string PolicyName { get; set; }
        public string? PolicySummary { get; set; }
        public string? CoverageType { get; set; }         // Basic/Premium
        public decimal? SumAssured { get; set; }
        public decimal? AnnualPremium { get; set; }
        public string? PolicyType { get; set; }           // Family / Individual
        public string? Riders { get; set; }              // JSON["Critical Illness", "Accidental Death"]
        public string? PreExistingConditions { get; set; }
        public string? BlobUrl { get; set; }
        public bool Verified { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    
    public class PolicySuggession
    {
        [Key]
        public int Id { get; set; }
        public int QuesId { get; set; } 
        public string? Name { get; set; } 
        public int Age { get; set; }
        public bool Smoker { get; set; }
        public int Dependents { get; set; }
        public bool PreExistingConditions { get; set; }
        public string PreConditions { get; set; }
        public int CovPoints { get; set; }
        public string? CoverageType { get; set; }
        public string? InsuranceTypeSuggested { get; set; }
        public double? EstimatedPremium { get; set; }
        public Questionnaire? Questionaire { get; set; }
    }
}
