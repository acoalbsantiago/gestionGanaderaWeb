namespace Dominio_Obligatorio
{
    public abstract class Ganado : IValidar
    {
        public int Id { get; set; }
        public static int UltimoId { get; set; } = 0;
        public string Codigo { get; set; }
        public Sexo Sexo { get; set; }
        public string Raza { get; set; }
        public DateTime FechaNac { get; set; }
        public double CostoAdqui { get; set; }
        public double CostoAlim { get; set; }
        public double PesoActual { get; set; }
        public bool EsHibrido { get; set; }
        public bool EstaEnPotrero { get; set; } //por defecto es false asi que no lo inicializo en el constructor
        public List<AnimalVacuna> _vacunaciones { get; } = new List<AnimalVacuna>(); 


        public Ganado() 
        { 
            Id = ++UltimoId;
            FechaNac = DateTime.Now;
        }


        public Ganado(string codigo, string raza, double costoAdqui, double costoAlim, double pesoActual, bool esHibrido, Sexo sexo)
        {
            Id = ++UltimoId;
            Codigo = codigo;
            Raza = raza;
            FechaNac = DateTime.Now;
            CostoAdqui = costoAdqui;
            CostoAlim = costoAlim;
            PesoActual = pesoActual;
            EsHibrido = esHibrido;
            Sexo = sexo;
        }

        public virtual void Validar()
        {
            try
            {
                ValidarCodigo();
                ValidarRaza();   
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private void ValidarRaza()
        {
            if (String.IsNullOrEmpty(Raza))
            {
                throw new Exception("La raza no puede estar vacia");
            }
        }

        private void ValidarCodigo()
        {
            if ((Codigo.Length < 8 || Codigo.Length > 8) || String.IsNullOrEmpty(Codigo))
            {
                throw new Exception("El codigo debe tener 8 caracteres y no puede estar vacio");
            }
        }

        public string GetCodigo()
        {
            return Codigo;
        }

        public List<AnimalVacuna> getVacunaciones()
        {
            return _vacunaciones;
        }

        public void AgregarVacunacion(Vacuna v)
        {
            int count = 0;
            foreach (AnimalVacuna animalVac in _vacunaciones)
            {
               
                if (animalVac.NombreVauna.Nombre == v.Nombre && animalVac.Vencimiento>DateTime.Now)
                {
                    count++;
                    
                }
            }
            if(count > 0)
            {
                throw new Exception("EL animal ya cuenta con la vacuna y no ha vencido");
            }
            else
            {
                try
                {
                    AnimalVacuna av = new AnimalVacuna(v);
                    av.Validar();
                    _vacunaciones.Add(av);
                }
                catch (Exception e)
                {

                    throw e;
                }
                
            }
        }

        public abstract double PotencialPrecioDeVenta();

        public double CostoCrianza()
        {
            double costo = CostoAdqui+CostoAlim;
            int costoVacunas = _vacunaciones.Count*200;
            return costo+costoVacunas;
        }


        public override bool Equals(object? obj)
        {
            return obj is Ganado ganado &&
                   Codigo == ganado.Codigo;
        }

        public override string? ToString()
        {
            return $"ID:{Id}, Cod:{Codigo}, Raza:{Raza}, PesoActual:{PesoActual}KG, Sexo:{Sexo.ToString()}";
        }

        public abstract string getTipo();
    }
}

