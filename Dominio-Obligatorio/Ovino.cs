namespace Dominio_Obligatorio
{
    public class Ovino : Ganado, IValidar
    {

        public double PesoLana { get; set; }
        public static double PrecioKgLana { get; set; }
        public static double PrecioKgPie { get; set; }

        

        public Ovino() : base()
        {
        }

        public Ovino(string codigo, string raza, double costoAdqui, double costoAlim, double pesoActual, bool esHibrido, Sexo sexo, double pesoLana) : base(codigo, raza, costoAdqui, costoAlim, pesoActual, esHibrido, sexo)
        {
            PesoLana = pesoLana;
        }
        public override void Validar()
        {
            base.Validar();
        }
        public static void SetPrecioKgLana(double precio)
        {
            PrecioKgLana = precio;
        }
        public static void SetPrecioKgPie(double precio)
        {
            PrecioKgPie = precio;
        }
        public static double GetPrecioKgLana()
        {
            return PrecioKgLana;
        }
        public static double GetPrecioKgPie()
        {
            return PrecioKgPie;
        }
        public override double PotencialPrecioDeVenta()
        {
            //Calcular precio de venta de Ovino
            return 0;
        }

        public override string getTipo()
        {
            return "ovino";
        }
    }
}
