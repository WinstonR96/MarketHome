using System.Globalization;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;

namespace MarketHome.TransversalInfraestructure
{
    public static class Utils
    {
        public static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static string StringMonth()
        {
            DateTime fecha = DateTime.Now;
            CultureInfo culturaEspañol = new CultureInfo("es-ES");
            string mesLiteral = fecha.ToString("MMMM", culturaEspañol);
            return mesLiteral;
        }

        public static string StringYear()
        {
            DateTime fecha = DateTime.Now;
            CultureInfo culturaEspañol = new CultureInfo("es-ES");
            string year = fecha.Year.ToString();
            return year;
        }

        public static string getQuincena()
        {
            string quincena = "";
            DateTime fecha = DateTime.Now;
            if (fecha.Day <= 15)
            {
                quincena = "1";
            }
            else
            {
                quincena = "2";
            }
            return quincena;
        }
    }
}
