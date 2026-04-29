using System;
using System.Collections.Generic;
using System.Text;

namespace Section_B_Question_2
{
    namespace Section_B_Question_2;

public class CitizenProfile
{
    public string FullName { get; set; } = string.Empty;
    public string IDNumber { get; set; } = string.Empty; 
    public string CitizenshipStatus { get; set; } = string.Empty;
    public int Age { get; set; }
}

        public int CalculateAge()
        {
            DateTime currentDate = DateTime.Now;

            string idYear = IDNumber.Substring(0, 2);
            int yearTwoDigits = int.Parse(idYear);

            int currentYearTwoDigits = DateTime.Now.Year % 100;
            string century = (yearTwoDigits <= currentYearTwoDigits) ? "20" : "19";

            int fullYear = int.Parse(century + idYear);

            int currentYear = DateTime.Now.Year;

            int age = currentYear - fullYear;

            return age;
        }

        public string ValidateID()
        {
            bool isValid = false;

            IDNumber = IDNumber.Trim();

            if (IDNumber.Length != 13)
            {
                return "ID Number Must Be 13 Digits";
            }

            if (!IDNumber.All(char.IsDigit))
            {
                return "ID Number Must Only Be Numbers";
            }

            int age = CalculateAge();

            if (age < 0 || age > 140)
            {
                return "ID Age Is Invalid";
            }

            return $"ID Valid. Citizen is {CalculateAge()} years old.";
        }

        //public bool ValidateID()
        //{
        //    UpdateInputs();

        //    bool isValid = false;

        //    IDNumber = IDNumber.Trim();

        //    if (IDNumber.Length == 13 &&
        //        IDNumber.All(char.IsDigit) &&
        //        CalculateAge() >= 0 &&
        //        CalculateAge() <= 140)
        //    {
        //        isValid = true;
        //    }
        //    else
        //    {
        //        isValid = false;
        //    }

        //    return isValid;
        //}
    }
}

