namespace Dominio_Obligatorio
{
    public class Vacuna : IValidar
    {

        public int Id { get; set; }
        public static int UltimoId { get; set; } = 0;
        public string Nombre { get; set; }
        public string Desc { get; set; }
        public string Patogeno { get; set; }

        public Vacuna() { Id = ++UltimoId; }

        public Vacuna(string nombre, string desc, string patogeno)
        {
            Id = ++UltimoId;
            Nombre = nombre;
            Desc = desc;
            Patogeno = patogeno;
        }



        private void ValidarPatogeno()
        {
            if (String.IsNullOrEmpty(Patogeno))
            {
                throw new Exception("El Patogeno no puede estar vacio");
            }
        }

        private void ValidarDesc()
        {
            if (String.IsNullOrEmpty(Desc))
            {
                throw new Exception("La descripcion no puede estar vacia");
            }
        }

        private void ValidarNombre()
        {
            if (String.IsNullOrEmpty(Nombre))
            {
                throw new Exception("El nombre no puede estar vacio");
            }
        }

        public override bool Equals(object? obj)
        {
            return obj is Vacuna vacuna &&
                   Nombre == vacuna.Nombre &&
                   Patogeno == vacuna.Patogeno;
        }

        
        public void Validar()
        {
            try
            {
                ValidarNombre();
                ValidarDesc();
                ValidarPatogeno();
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public override string ToString()
        {
            return $"ID:{Id}, Nombre:{Nombre}, Desc:{Desc}, Patogeno:{Patogeno}";
        }
    }
}
