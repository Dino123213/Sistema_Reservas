namespace SistemaReservas.Server.src.Dominio.ÒbjetosDeValor
{
   
        public class Permiso
        {
            // Propiedades
            public string Codigo { get; private set; } // Código único del permiso
            public string Descripcion { get; private set; } // Descripción del permiso

            // Constructor
            public Permiso(string codigo, string descripcion)
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new ArgumentException("El código del permiso no puede estar vacío.", nameof(codigo));

                if (string.IsNullOrWhiteSpace(descripcion))
                    throw new ArgumentException("La descripción del permiso no puede estar vacía.", nameof(descripcion));

                Codigo = codigo;
                Descripcion = descripcion;
            }

            // Método para validar el permiso
            public bool EsValido()
            {
                // Regla básica de validación: el código y la descripción deben estar presentes
                return !string.IsNullOrWhiteSpace(Codigo) && !string.IsNullOrWhiteSpace(Descripcion);
            }

            // Sobreescritura de ToString para representación legible
            public override string ToString()
            {
                return $"Permiso [Código: {Codigo}, Descripción: {Descripcion}]";
            }

            // Comparación de permisos (opcional)
            public override bool Equals(object obj)
            {
                if (obj is Permiso permiso)
                {
                    return Codigo.Equals(permiso.Codigo, StringComparison.OrdinalIgnoreCase);
                }
                return false;
            }

            public override int GetHashCode()
            {
                return Codigo.GetHashCode(StringComparison.OrdinalIgnoreCase);
            }
        }
    }

