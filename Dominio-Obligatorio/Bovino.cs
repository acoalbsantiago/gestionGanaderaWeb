

namespace Dominio_Obligatorio
{
    public class Bovino : Ganado
    {

        public TipoAlimento Alimento { get; set; }
        public static double PrecioKgPie { get; set; }

        public Bovino() : base()
        {

        }

        public Bovino(string codigo, string raza, double costoAdqui, double costoAlim, double pesoActual, bool esHibrido, Sexo sexo, TipoAlimento alimento) : base(codigo, raza, costoAdqui, costoAlim, pesoActual, esHibrido, sexo)
        {
            Alimento = alimento;
        }

        public static void SetPrecioKgPie(double precio)
        {
            PrecioKgPie = precio;
        }

        public override void Validar()
        {
            base.Validar();
        }

        public override double PotencialPrecioDeVenta()
        {
         
            double potencialPrecio = PesoActual; /* * PrecioKgPie;*/
            
            if (Alimento.ToString() == "Grano" && Sexo.ToString() == "Hembra")
            {
                potencialPrecio *= 1.4;
            }
            else if (Alimento.ToString() == "Grano")
            {
                potencialPrecio *= 1.3;
            }

            return Math.Round(potencialPrecio, 2);//redondeo el resultado
            
        }

        public static double GetPrecioKgPie()
        {
            return PrecioKgPie;
        }

        public override string getTipo()
        {
            return "bovino";
        }
    }
}
