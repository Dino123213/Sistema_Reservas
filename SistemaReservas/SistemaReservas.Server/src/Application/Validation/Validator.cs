namespace SistemaReservas.Server.src.Application.Helpers
{
    public class Validator
    {
        public static void EnsureEnumIsValid<T>(int value)
        {
            if (!Enum.IsDefined(typeof(T), value))
            {
                throw new ArgumentException($"El valor {value} no es un valor válido del tipo de enumeración {typeof(T).Name}.", nameof(value));
            }
        }



        public static void EnsureEnumIsValidAndNotNull<T>(T value, string paramName) where T : struct, Enum
        {
            // Verificar que el tipo T es una enumeración
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException($"El tipo {typeof(T).Name} no es un tipo de enumeración.", nameof(T));
            }

            // Verificar que el valor no sea nulo o inválido
            if (!Enum.IsDefined(typeof(T), value))
            {
                throw new ArgumentException($"El valor '{value}' no es válido para la enumeración {typeof(T).Name}.", paramName);
            }
        }


        public static void EnsureGuidIsValid(Guid value, string field)
        {
            if (Guid.Empty.Equals(value))
            {
                throw new ArgumentException($"El {field} no puede estar vacio", nameof(value));
            }
        }

        public static void EnsureStringIsValid(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("La cadena no puede ser nula o vacía", nameof(value));
            }
        }

        public static void NotNullObject(object value, string field)
        {
            if (value == null)
            {
                throw new ArgumentException($"El {field} no puede ser nulo", nameof(value));
            }
        }

        public static void EnsureDictionaryIsValid(Dictionary<string, object> dictionary)
        {
            if (dictionary == null || dictionary.Count == 0)
            {
                throw new ArgumentException("El diccionario no puede ser nulo o vacío", nameof(dictionary));
            }
        }

        public static void EnsureIsPositiveInteger(int value, string field)
        {
            if (value < 0)
            {
                throw new ArgumentException($"El {field} no puede ser menor o igual a cero", nameof(value));
            }
        }
    }
}
