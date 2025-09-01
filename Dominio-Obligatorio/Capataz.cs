namespace Dominio_Obligatorio
{
    public class Capataz : Empleado
    {
        public int PeonesACargo { get; set; }

        public Capataz() : base(){}

        public Capataz(string email, string contrasenia, string nombre, int peonesACargo) : base(email, contrasenia, nombre)
        {
            PeonesACargo = peonesACargo;
        }

        public override void Validar()
        {
            base.Validar();
        }

        public override string getTipo()
        {
            return "capataz";
        }
    }
}
