
namespace Dominio_Obligatorio
{
    public abstract class Empleado : IValidar
    {
        public int Id { get; set; }
        public static int UltimoId { get; set; } = 0;

        public string Email { get; set; }
        public string Contrasenia { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaIngreso { get; set; }


        public Empleado()
        {
            Id = ++UltimoId;
            FechaIngreso = DateTime.Now;
        }

        public Empleado(string email, string contrasenia, string nombre)
        {
            Id = ++UltimoId;
            Email = email;
            Contrasenia = contrasenia;
            Nombre = nombre;
            FechaIngreso = DateTime.Now;
        }

        public virtual void Validar()
        {
            ValidarNombre();
            ValidarEmail();
            ValidarContra();
        }

        private void ValidarContra()
        {
            if (String.IsNullOrEmpty(Contrasenia))
            {
                throw new Exception("La contraseña es requerida");
            }
        }

        private void ValidarEmail()
        {
            if (String.IsNullOrEmpty(Email))
            {
                throw new Exception("El mail es requerido");
            }
        }

        private void ValidarNombre()
        {
            if (String.IsNullOrEmpty(Nombre))
            {
                throw new Exception("El nombre es requerido");
            }
        }

        public abstract string getTipo();

        public override string ToString()
        {
            return $"ID:{Id}, Nombre:{Nombre}, Email:{Email}";
        }
    }
}
