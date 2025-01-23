namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    using System;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    public class PhoneNumber
    {
        private const string CountryCode = "+54"; // Código de país para Argentina
        private const string DefaultAreaCode = "291"; // Código por defecto: Bahía Blanca
        private const int LocalNumberLength = 7; // Longitud de número local
        private static readonly int MaxTotalLength = CountryCode.Length + DefaultAreaCode.Length + LocalNumberLength;

        public string Number { get; private set; }
        public string AreaCode { get; private set; }

        private static readonly Regex PhoneRegex = new Regex(
            $@"^{Regex.Escape(CountryCode)} \d{{3}} \d{{{LocalNumberLength}}}$",
            RegexOptions.Compiled);

        public PhoneNumber(string number, string areaCode)
        {
            AreaCode = areaCode;
            var formattedNumber = $"{CountryCode} {areaCode} {number}";
            if (!IsValid(formattedNumber))
            {
                throw new ArgumentException("Número de teléfono inválido. Debe tener el formato: +54 [código de área] 1234567");
            }
            Number = formattedNumber;
        }

        public static bool IsValid(string number)
        {
            return !string.IsNullOrEmpty(number) && number.Length <= MaxTotalLength && PhoneRegex.IsMatch(number);
        }

        public override string ToString()
        {
            return Number;
        }
    }

    public class LocationService
    {
        private const string GeoApiUrl = "https://ipapi.co/json/"; // Usar una API pública de geolocalización

        public static async Task<string> GetAreaCodeFromLocationAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var response = await client.GetStringAsync(GeoApiUrl);
                    var location = System.Text.Json.JsonSerializer.Deserialize<LocationResponse>(response);

                    // Validar si la ciudad es Bahía Blanca
                    if (location.City.Equals("Bahía Blanca", StringComparison.OrdinalIgnoreCase))
                    {
                        return "291"; // Código de área para Bahía Blanca
                    }

                    throw new Exception("La ubicación detectada no corresponde a Bahía Blanca.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error obteniendo la ubicación: {ex.Message}");
                    return null;
                }
            }
        }
    }

    public class LocationResponse
    {
        public string City { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }
    }

   
}

