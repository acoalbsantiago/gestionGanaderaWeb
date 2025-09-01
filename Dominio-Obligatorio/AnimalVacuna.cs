

namespace Dominio_Obligatorio
{
    public class AnimalVacuna : IValidar
    {
        public int Id { get; set; }
        public static int UltimoId { get; set; } = 0;

        public Vacuna NombreVauna { get; set; }
        public DateTime Fecha { get; set; }
    
        public DateTime Vencimiento { get; set; }
    
        public AnimalVacuna() { Id = ++UltimoId; }

        public AnimalVacuna(Vacuna tipoVacuna)
        {
            NombreVauna = tipoVacuna;
            Fecha = DateTime.Now;
            Vencimiento = DateTime.Now.AddYears(1);
        }

        public void Validar()
        {
            if (NombreVauna == null)
            {
                throw new Exception("La vacuna no puede ser null");
            }
        }
    }
}
