

namespace Dominio_Obligatorio
{
    public class Peon : Empleado
    {
    
        public bool Residente {  get; set; }
        private List<Tarea> _tareasPeon { get; } = new List<Tarea>();

        public Peon():base(){ }

        public Peon(bool residente,string email, string contrasenia, string nombre) :base(email, contrasenia, nombre) 
        { 
            Residente = residente;
        }

       public void AgregarTarea(Tarea t)
        {
            try
            {
                t.Validar();
                _tareasPeon.Add(t);
            }
            catch (Exception e)
            {

                throw e;
            }
            
        }

        public void CerrarTarea(Tarea t, string coment)
        {
            
                
                if(_tareasPeon.Contains(t))
                {
                    t.Comentario = coment;
                    t.FechaRealizacion = DateTime.Now;
                    t.FueCompletada = true;
                    return;
                }
                else
                {
                    throw new Exception("Tarea no encontrada");
                }
            
        }
    
        public List<Tarea> GetTareas()
        {
            return _tareasPeon;
        }

        public override void Validar()
        {
            base.Validar();
        }

        public override string getTipo()
        {
            return "peon";
        }
    
        public List<Tarea> FiltrarTareasSinCompletarPorFechaPactada()
        {
            List<Tarea> tareasFiltradas = new List<Tarea>();

            foreach (Tarea tarea in _tareasPeon)
            {
                if (!tarea.FueCompletada)
                {
                    tareasFiltradas.Add(tarea);
                }
            }

            tareasFiltradas.Sort();
            return tareasFiltradas;
        }
    }
}
