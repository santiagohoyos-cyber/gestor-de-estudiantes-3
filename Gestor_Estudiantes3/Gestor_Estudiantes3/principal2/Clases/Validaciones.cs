using System.Text.RegularExpressions;

namespace principal2.Clases
{
    public static class Validaciones
    {
        public static bool EmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ;
        }
    }
}