using Azure;
using PolicyApi.Entity.Models;
using System.Text.Json;

namespace PolicyApi.Helper
{
    public static class TransformJsonData
    {
       
    public static QuestionInput  ProcessData(List<QuestionResponseDto> responses)
        {

            var userInput = new QuestionInput();
            foreach (var q in responses)
            {
                switch (q.Tag.ToLowerInvariant())
                {
                    case "name":
                        userInput.Name = q.Answer?.ToString() ?? string.Empty;
                        break;
                    case "age":
                        userInput.Age = Convert.ToInt32(q.Answer.ToString());
                        break;

                    case "Sex":
                        userInput.Gender = q.Answer?.ToString() ?? string.Empty;
                        break;
                    case "smoker":
                        userInput.Smoker = Convert.ToBoolean(q.Answer.ToString());
                        break;
                    case "dependents":
                        userInput.Numberofdependents = Convert.ToInt32(q.Answer.ToString());
                        break;
                    case "pre_existing_conditions":
                        if (q.Answer != null)
                        {
                            userInput.Preexistingcondition = Convert.ToBoolean(q.Answer.ToString());
                        }
                        else
                        {
                            userInput.Preexistingcondition = false;
                        }
                        break;
                    case "conditions_list":
                        userInput.ConditionsList = q.Answer?.ToString() ?? string.Empty;

                        break;
                    case "coverage_type":
                        userInput.Coveragetype = q.Answer?.ToString() ?? string.Empty;
                        break;
                    case "policy_type":
                        userInput.Familyorindividual = q.Answer?.ToString() ?? string.Empty;
                        break;


                }
            }
            
            double premium= 0;
            string insuranceType = "";

            if (userInput.Preexistingcondition == false && userInput.Smoker == false && userInput.Age < 35)
            {
                premium = 5000;
                insuranceType="Basic Health Insurance";
            }
            else if (userInput.Preexistingcondition == false && userInput.Smoker == false && userInput.Age >= 35 && userInput.Age < 50)
            {
                premium = 8000;
                insuranceType="Standard Health Insurance";
            }
            else if (userInput.Preexistingcondition == false && userInput.Smoker == true && userInput.Age < 35)
            {
                premium = 10000;
                insuranceType="Premium Health Insurance";
            }
            else if (userInput.Preexistingcondition == false && userInput.Smoker == true && userInput.Age >= 35 && userInput.Age < 50)
            {
                premium = 15000;
                insuranceType="Comprehensive Health Insurance";
            }
            else if (userInput.Preexistingcondition == true && userInput.Smoker == false && userInput.Age < 35)
            {
                premium = 12000;
                insuranceType="Enhanced Health Insurance";
            }
            else if (userInput.Preexistingcondition == true && userInput.Smoker == false && userInput.Age >= 35 && userInput.Age < 50)
            {
                premium = 18000;
                insuranceType="Advanced Health Insurance";
            }
            else if (userInput.Preexistingcondition == true && userInput.Smoker == true && userInput.Age < 35)
            {
                premium = 20000;
                insuranceType="Ultimate Health Insurance";
            }
            else if (userInput.Preexistingcondition == true && userInput.Smoker == true && userInput.Age >= 35 && userInput.Age < 50)
            {
                premium = 25000;
                insuranceType="Elite Health Insurance";
            }

            userInput.EstimatedPremium = premium;
            userInput.InsuranceTypeSuggested = insuranceType;

            return userInput;
        }
       
    }
}
