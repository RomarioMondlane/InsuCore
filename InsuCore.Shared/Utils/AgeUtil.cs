namespace InsuCore.Shared.Utils
{
    public class AgeUtil
    {
        public static int CalculateActuarialAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            // Adjust if birthday hasn't occurred yet this year
            if (birthDate.Date > today.AddYears(-age))
                age--;

            // Add 1 if more than 6 months passed since last birthday
            var lastBirthday = birthDate.AddYears(age);
            if ((today - lastBirthday).TotalDays >= 182.5) // ~6 months
                age += 1;

            return age;
        }
        public static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            // Subtract 1 if birthday hasn't occurred yet this year
            if (birthDate.Date > today.AddYears(-age))
                age--;

            return age;
        }
    }
}
