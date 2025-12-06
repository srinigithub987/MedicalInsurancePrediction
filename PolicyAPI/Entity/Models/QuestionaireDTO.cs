using Microsoft.ML.Data;
using NuGet.Protocol.Plugins;

namespace PolicyApi.Entity.Models
{
    
    public class QuestionResponseDto 
    {
        public int UserId { get; set; }          // Added column
        public int SrNo { get; set; }
        public string Question { get; set; }
        public string Type { get; set; }
        public object Answer { get; set; }       // Can hold string, number, bool, or array
        public string Tag { get; set; }
        public List<string>? Options { get; set; } // Nullable because not all questions have options
    }

    public class QuestionInput 
    {
        public string Name { get; set; }
        public int UserId { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int Numberofdependents { get; set; }
        public bool Smoker { get; set; }
        public bool Preexistingcondition { get; set;}
        public string ConditionsList { get; set; }
        public string Coveragetype { get; set; }
        public float Sumassured { get; set; }
        public string Familyorindividual { get; set; }
        public float Annualbudget { get; set; }
        public string InsuranceTypeSuggested { get; set; }
        public double EstimatedPremium { get; set; }
    }

    public class  PreExistingCondition
    {
        public string Condition { get; set; }
    }



  
}
