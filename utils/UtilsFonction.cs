using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Utils
{
    public static class UtilsFonction
    {
        private const int PHONE_NUMBER_LENGTH = 9;
        private static readonly List<string> VALID_PREFIXES = new List<string> { "77", "78", "76", "75", "72", "70" };

        public static void DisplayDataInTable<T>(List<T> dataList, DataGridView dataGridView, List<string> columnsToOmit = null)
        {
            if (dataList == null || dataList.Count == 0)
                return;

            if (columnsToOmit == null)
            {
                columnsToOmit = new List<string>();
            }

            var itemType = typeof(T);
            var fields = itemType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                 .Where(p => !columnsToOmit.Contains(p.Name))
                                 .ToList();

            dataGridView.Columns.Clear();
            dataGridView.Rows.Clear();

            foreach (var field in fields)
            {
                dataGridView.Columns.Add(field.Name, CamelCaseToText(field.Name));
            }

            foreach (var item in dataList)
            {
                var row = new List<object>();
                foreach (var field in fields)
                {
                    var value = field.GetValue(item);
                    if (value is DateTime dateValue)
                        row.Add(dateValue.ToString("dd/MM/yyyy"));
                    else
                        row.Add(value);
                }
                dataGridView.Rows.Add(row.ToArray());
            }
        }

        public static string CamelCaseToText(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";

            var result = input[0].ToString().ToUpper();
            for (int i = 1; i < input.Length; i++)
            {
                char c = input[i];
                if (char.IsUpper(c))
                    result += " " + char.ToLower(c);
                else
                    result += c;
            }
            return result;
        }

        private static string RemoveAllNonDigitCharacters(string text)
        {
            return Regex.Replace(text, @"\D", "");
        }

        public static string NormalizePhoneNumber(string phoneNumber)
        {
            return RemoveAllNonDigitCharacters(phoneNumber);
        }

        public static string FormatNumber(string text)
        {
            string cleanText = RemoveAllNonDigitCharacters(text);

            if (cleanText.Length >= 9)
            {
                return $"{cleanText.Substring(0, 2)} {cleanText.Substring(2, 3)} {cleanText.Substring(5, 2)} {cleanText.Substring(7, 2)}";
            }

            return cleanText;
        }

        public static string FormatInternationalPhoneNumber(string input)
        {
            string digits = RemoveAllNonDigitCharacters(input);

            // Supprime les éventuels "221" du début
            if (digits.StartsWith("221"))
                digits = digits.Substring(3);

            if (digits.Length != PHONE_NUMBER_LENGTH || !VALID_PREFIXES.Contains(digits.Substring(0, 2)))
                throw new ArgumentException("Numéro invalide pour le Sénégal.");

            return $"+221 {digits.Substring(0, 2)} {digits.Substring(2, 3)} {digits.Substring(5, 2)} {digits.Substring(7, 2)}";
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            string clean = RemoveAllNonDigitCharacters(phoneNumber);

            if (clean.StartsWith("221"))
                clean = clean.Substring(3);

            if (clean.Length != PHONE_NUMBER_LENGTH)
                return false;

            string prefix = clean.Substring(0, 2);
            return VALID_PREFIXES.Contains(prefix);
        }

        public static bool IsValidEmail(string email)
        {
            string pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        public static string FormatNom(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom) || nom.Any(char.IsDigit))
                throw new ArgumentException("Le nom ne doit pas contenir de chiffres.");

            return nom.Trim().ToUpper();
        }

        public static string FormatPrenom(string prenom)
        {
            if (string.IsNullOrWhiteSpace(prenom) || prenom.Any(char.IsDigit))
                throw new ArgumentException("Le prénom ne doit pas contenir de chiffres.");

            prenom = prenom.Trim().ToLower();
            return char.ToUpper(prenom[0]) + prenom.Substring(1);
        }

        public static string FormatNomSafe(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom) || nom.Any(char.IsDigit))
                return "";

            return nom.Trim().ToUpper();
        }

        public static string FormatPrenomSafe(string prenom)
        {
            if (string.IsNullOrWhiteSpace(prenom) || prenom.Any(char.IsDigit))
                return "";

            prenom = prenom.Trim().ToLower();
            return char.ToUpper(prenom[0]) + prenom.Substring(1);
        }
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string pattern = @"^[a-zA-ZÀ-ÿ\s'-]+$";
            return Regex.IsMatch(name.Trim(), pattern);
        }
    }
}
