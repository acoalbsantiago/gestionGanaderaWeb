namespace Dominio_Obligatorio
{
    public class Potrero : IValidar, IComparable<Potrero>
    {

        public int Id { get; set; }
        public static int UltimoId { get; set; } = 0;
        public string Desc { get; set; }
        public double Hectareas { get; set; }

        public int CapAnimales { get; set; }
        private List<Ganado> _animales { get; } = new List<Ganado>();

        public Potrero() { Id = ++UltimoId; }


        public Potrero(string desc, double hectareas, int capAnimales)
        {
            Id = ++UltimoId;
            Desc = desc;
            Hectareas = hectareas;
            CapAnimales = capAnimales;
        }

        public void AgragarGanado(Ganado ganado)
        {
            int count = 0;
            foreach (Ganado g in _animales)
            {
                if (g.Id == ganado.Id || _animales.Count == CapAnimales)
                {
                    count++;
                }
            }
            if (count == 0)
            {
                _animales.Add(ganado);
                ganado.EstaEnPotrero = true;
            }
            else
            {
                throw new Exception("Animal existente o se supero la cantidad maxima");
            }

        }

        public List<Ganado> GetAnimales()
        {
            return _animales;
        }

        public void Validar()
        {
            if (String.IsNullOrEmpty(Desc))
            {
                throw new Exception("El potrero debe tener una descripción");
            }
        }

        public override string ToString()
        {
            return $"ID:{Id}, Desc:{Desc}";
        }

        public int CompareTo(Potrero? other)
        {

            if (other == null)
            {
                return 1; // Si el otro objeto es nulo, este objeto es mayor
            }

            // Comparar por CapAnimales en orden ascendente
            if (CapAnimales < other.CapAnimales)
            {
                return -1; // Este objeto es menor
            }
            else if (CapAnimales > other.CapAnimales)
            {
                return 1; // Este objeto es mayor
            }
            else
            {
                // Si CapAnimales es igual, comparar por cantidad de animales en orden descendente
                if (other._animales.Count < _animales.Count)
                {
                    return -1; // Este objeto es mayor (orden descendente)
                }
                else if (other._animales.Count > _animales.Count)
                {
                    return 1; // Este objeto es menor (orden descendente)
                }
                else
                {
                    return 0; // Son iguales en ambos criterios
                }
            }


        }
    }
}
