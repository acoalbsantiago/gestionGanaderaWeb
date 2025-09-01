

using Dominio_Obligatorio;

namespace UI_Obligatorio
{
    public class Program
    {
        static void Main(string[] args)
        {
            Sistema sis = Sistema.GetSistema();


            //vacunar ganado: (busca vacuna por nombre y patogeno y ganado por codigo) - test
            #region vacunarGanado
            //try
            //{

            //    //sis.AltaVacuna(v1);
            //    sis.VacunarGanado("ABC12345", "Mycobacterium avium subespecie paratuberculosis", "Vacuna contra la Paratuberculosis");

            //    foreach (Ganado g in sis.GetAnimales())
            //    {
            //        foreach (AnimalVacuna av in g._vacunaciones)
            //        {
            //            Console.WriteLine(av.TipoVacuna.Nombre);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}
            #endregion

 
            //Menu de usuario
            #region Menu
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("Precione una tecla para ir al menú...");
                Console.ReadKey();
                try
                {

                    Console.Clear();
                    int select = MenuPrincipal();



                    switch (select)
                    {
                        case 1:
                            if (sis.GetGanado().Count > 1)
                            {
                                foreach (Ganado animal in sis.GetGanado())
                                {
                                    Console.WriteLine(animal.ToString());
                                }
                            }
                            else
                            {
                                Console.WriteLine("No hay animales en el sistema");
                            }
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 2:
                            MenuDos();
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case 3:

                            MenuTres();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 4:
                            AltaBovino();
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        case 0:

                            salir = true;
                            Console.WriteLine("Precione una tecla para salir");
                            Console.ReadKey();
                            break;
                        default:
                            Console.WriteLine("Seleccioe una opcion entre 0 y 4");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                }


            }
            #endregion

            #region MenuDos
            void MenuDos()
            {
                try
                {
                    Console.WriteLine("Ingrese cantidad de hectareas");
                    double hectareas = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese cantidad minima de animales");
                    double cantidad = Double.Parse(Console.ReadLine());

                    int count = 0;

                    foreach (Potrero p in sis.GetPotreros())
                    {
                        if (p.Hectareas > hectareas && p.CapAnimales > cantidad)
                        {
                            Console.WriteLine($"ID: {p.Id}, Descripcion: {p.Desc}, Hectareas: {p.Hectareas}, Cap Maxima: {p.CapAnimales}");
                            count++;
                        }

                    }

                    if (count == 0)
                    {
                        Console.WriteLine("No hay potreros que cumplan con la condición");

                    }

                }

                catch (Exception e)
                {
                    throw new Exception("Se esperaba un numero");
                }


            }
            #endregion

            #region Menu Principal
            int MenuPrincipal()
            {
                Console.WriteLine("Eliga una opcion:");
                Console.WriteLine("1--Listado Animales");
                Console.WriteLine("2--Info Potrero");
                Console.WriteLine("3--Establecer Precio De Lana");
                Console.WriteLine("4--Alta Bovino");
                Console.WriteLine("0--Salir");
                int select = 0;
                try
                {
                    select = Int32.Parse(Console.ReadLine());
                    return select;
                }
                catch (Exception e)
                {

                    throw new Exception("ingrese un valor entre 0 y 4");
                }
            }
            #endregion

            #region Alta Bovino
            void AltaBovino()
            {
                try
                {
                    Console.WriteLine("Ingrese codigo, 8 caractares alfanumerico");
                    string codigo = Console.ReadLine();
                    Console.WriteLine("Ingrese raza");
                    string raza = Console.ReadLine();
                    Console.WriteLine("Ingrese costo adquisicion");
                    double costoAdqui = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese costo alimentacion");
                    double costoAlim = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese peso actual");
                    double pesoActual = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Es hibrido?: S o N");
                    string esHibrido = Console.ReadLine();
                    bool hibrido = false;
                    if (esHibrido == "S")
                    {
                        hibrido = true;
                    }
                    else if (esHibrido == "N")
                    {
                        hibrido = false;
                    }
                    else
                    {
                        throw new Exception("Eliga una opcion correcta  S o N");
                    }


                    Console.WriteLine("ingrese el sexo opciones: Macho o Hembra");
                    string sexo = Console.ReadLine();
                    Sexo s;

                    if (sexo == "Macho")
                    {
                        s = Sexo.Macho;
                    }
                    else if (sexo == "Hembra")
                    {
                        s = Sexo.Hembra;

                    }
                    else
                    {
                        throw new Exception("Eliga una opcion correcta de sexo, macho o hembra");
                    }
                    Console.WriteLine("Ingrese Alimentacion: Grano o Pastura");
                    string alimentacion = Console.ReadLine();
                    TipoAlimento a;
                    if (alimentacion == "Grano")
                    {
                        a = TipoAlimento.Grano;
                    }
                    else if (alimentacion == "Pastura")
                    {
                        a = TipoAlimento.Pastura;

                    }
                    else
                    {
                        throw new Exception("Eliga una opcion correcta: Pastura o Grano");
                    }
                    if (codigo.Length == 8 && raza.Length > 1)
                    {
                        Bovino b = new Bovino(codigo, raza, costoAdqui, costoAlim, pesoActual, hibrido, s, a);
                        Console.WriteLine("Ingresando datos en el sistema...");
                        try
                        {
                            sis.AltaGanado(b);
                        }
                        catch (Exception e)
                        {

                            Console.WriteLine(e.Message);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Se ingresaron datos incorrectos, precione una tecla...");

                    }


                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    throw new Exception("Datos incorrectos, intente de nuevo...");

                }

            }
            #endregion

            #region Menu Tres
            void MenuTres()
            {
                try
                {
                    Console.WriteLine("Ingrese valor de lana por KG");
                    double valor = Double.Parse(Console.ReadLine());
                    sis.ModificarKgLana(valor);
                    double precioActual = sis.GetPrecioKgLana();
                    Console.WriteLine("Precio de kg de lana es de " + precioActual);
                }
                catch (Exception e)
                {

                    throw new Exception("Datos incorrectos");
                }

            }
            #endregion



            Console.ReadKey();
        }
    }
}
