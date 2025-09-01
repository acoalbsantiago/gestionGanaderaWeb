
namespace Dominio_Obligatorio
{
    public class Tarea : IValidar, IComparable<Tarea>
    {

        public int Id { get; set; }
        public static int UltimoId { get; set; } = 0;
        public string Desc { get; set; }
        public DateTime FechaRealizacion { get; set; }
        public bool FueCompletada { get; set; }
        //FECHA PACTADA
        public DateTime FechaCierre { get; set; }
        public string Comentario { get; set; }

        public Tarea() { Id = ++UltimoId; }

        //tarea para completar
        public Tarea(string desc, DateTime fechaCierre)
        {
            Id = ++UltimoId;
            Desc = desc;
            FueCompletada = false;
            FechaCierre = fechaCierre;
        }
        //tarea completada con fecha de realizacion 
        public Tarea(string desc, DateTime fechaCierre, DateTime fechaRealizacion)
        {
            Id = ++UltimoId;
            Desc = desc;
            FueCompletada = true;
            FechaCierre = fechaCierre;
            FechaRealizacion = fechaRealizacion;
        }

        public void Validar()
        {
            if (String.IsNullOrEmpty(Desc))
            {
                throw new Exception("La tarea debe tener una descripción");
            }
        }

        public override string ToString()
        {
            return $"ID:{Id}, Desc:{Desc}, Realizada:{FueCompletada}";
        }

        public int CompareTo(Tarea? other)
        {
            if (other == null) { return 1; }
            return -FechaCierre.CompareTo(other.FechaRealizacion);
        }
    }
}
