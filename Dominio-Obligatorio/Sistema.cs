using System.Collections.Generic;

namespace Dominio_Obligatorio
{
    public class Sistema
    {

        private static Sistema _instance;
        private List<Empleado> _empleados { get; } = new List<Empleado>();
        private List<Ganado> _animales { get; } = new List<Ganado>();
        private List<Vacuna> _vacunas { get; } = new List<Vacuna>();
        private List<Tarea> _tareas { get; } = new List<Tarea>();
        private List<Potrero> _potreros { get; } = new List<Potrero>();

        //PRECARGA DE DATOS

        private Sistema()
        {
            PrecargaDeDatos();
        }

        #region PREGARCA DATOS
        private void PrecargaDeDatos()
        {

            CargarBovinos();
            CargarOvinos();
            CargarVacunas();
            CargarTareasYPeones();
            CargarPotreros();
            CargarCapataces();
            CargarVacunaciones();
            CargarGanadoEnPotreros();
        }
        #endregion

        #region Cargar Capataces
        private void CargarCapataces()
        {
            Capataz capataz1 = new Capataz("capataz1@example.com", "contrasenia1", "Jorge", 5);
            Capataz capataz2 = new Capataz("capataz2@example.com", "contrasenia2", "María", 8);

            AltaEmpleado(capataz1);
            AltaEmpleado(capataz2);
        }
        #endregion

        #region Cargar Ovinos
        private void CargarOvinos()
        {

            Ovino ovino1 = new Ovino("A1B2C3D4", "Merina", 100.50, 50.75, 30.5, false, Sexo.Hembra, 5.25);
            Ovino ovino2 = new Ovino("E5F6G7H8", "Dorper", 120.75, 60.25, 35.0, true, Sexo.Macho, 6.75);
            Ovino ovino3 = new Ovino("I9J1K2L3", "Suffolk", 90.25, 45.50, 28.0, false, Sexo.Hembra, 4.80);
            Ovino ovino4 = new Ovino("M4N5O6P7", "Corriedale", 110.0, 55.0, 32.0, true, Sexo.Macho, 7.20);
            Ovino ovino5 = new Ovino("Q8R9S1T2", "Romney", 95.80, 47.90, 29.5, false, Sexo.Hembra, 5.50);
            Ovino ovino6 = new Ovino("U3V4W5X6", "Lincoln", 130.25, 65.10, 37.5, true, Sexo.Macho, 8.40);
            Ovino ovino7 = new Ovino("Y7Z8A1B2", "Cotswold", 85.40, 42.70, 26.0, false, Sexo.Hembra, 4.00);
            Ovino ovino8 = new Ovino("C3D4E5F6", "Polwarth", 115.90, 57.95, 33.0, true, Sexo.Macho, 6.00);
            Ovino ovino9 = new Ovino("G7H8I9J1", "Cheviot", 100.20, 50.10, 30.0, false, Sexo.Hembra, 5.10);
            Ovino ovino10 = new Ovino("K2L3M4N5", "Hampshire", 125.0, 62.50, 36.0, true, Sexo.Macho, 7.50);
            Ovino ovino11 = new Ovino("O6P7Q8R9", "Targhee", 90.75, 45.38, 27.5, false, Sexo.Hembra, 4.75);
            Ovino ovino12 = new Ovino("S1T2U3V4", "Shropshire", 135.80, 67.90, 39.0, true, Sexo.Macho, 8.80);
            Ovino ovino13 = new Ovino("W5X6Y7Z8", "Southdown", 80.60, 40.30, 24.5, false, Sexo.Hembra, 3.50);
            Ovino ovino14 = new Ovino("A1B2C3D4", "Jacob", 105.25, 52.63, 31.5, true, Sexo.Macho, 5.75);
            Ovino ovino15 = new Ovino("E5F6G7H8", "Rambouillet", 130.0, 65.0, 37.0, false, Sexo.Hembra, 6.50);
            Ovino ovino16 = new Ovino("I9J1K2L3", "Finn", 95.40, 47.70, 29.0, true, Sexo.Macho, 4.20);
            Ovino ovino17 = new Ovino("M4N5O6P7", "Navajo-Churro", 115.80, 57.90, 33.5, false, Sexo.Hembra, 5.90);
            Ovino ovino18 = new Ovino("Q8R9S1T2", "Columbia", 140.25, 70.13, 40.0, true, Sexo.Macho, 9.00);
            Ovino ovino19 = new Ovino("U3V4W5X6", "Tunis", 85.0, 42.50, 26.0, false, Sexo.Hembra, 3.75);
            Ovino ovino20 = new Ovino("Y7Z8A1B2", "California Red", 120.75, 60.38, 35.5, true, Sexo.Macho, 6.25);
            Ovino ovino21 = new Ovino("C3D4E5F6", "Cotswold", 110.60, 55.30, 32.0, false, Sexo.Hembra, 5.00);
            Ovino ovino22 = new Ovino("G7H8I9J1", "Lincoln", 125.80, 62.90, 36.5, true, Sexo.Macho, 7.10);
            Ovino ovino23 = new Ovino("K2L3M4N5", "Dorset Horn", 95.20, 47.60, 29.0, false, Sexo.Hembra, 4.25);
            Ovino ovino24 = new Ovino("O6P7Q8R9", "Leicester Longwool", 140.0, 70.0, 40.0, true, Sexo.Macho, 8.50);
            Ovino ovino25 = new Ovino("S1T2U3V4", "Polypay", 80.90, 40.45, 25.0, false, Sexo.Hembra, 3.25);
            Ovino ovino26 = new Ovino("W5X6Y7Z8", "Merino", 105.75, 52.88, 31.0, true, Sexo.Macho, 5.50);
            Ovino ovino27 = new Ovino("A1B2C3D4", "Rambouillet", 130.25, 65.13, 37.5, false, Sexo.Hembra, 6.75);
            Ovino ovino28 = new Ovino("E5F6G7H8", "Romney", 100.40, 50.20, 30.0, true, Sexo.Macho, 4.50);
            Ovino ovino29 = new Ovino("I9J1K2L3", "Suffolk", 115.60, 57.80, 33.5, false, Sexo.Hembra, 5.75);
            Ovino ovino30 = new Ovino("M4N5O6P7", "Targhee", 90.0, 45.0, 27.0, true, Sexo.Macho, 4.00);

            _animales.Add(ovino1);
            _animales.Add(ovino2);
            _animales.Add(ovino3);
            _animales.Add(ovino4);
            _animales.Add(ovino5);
            _animales.Add(ovino6);
            _animales.Add(ovino7);
            _animales.Add(ovino8);
            _animales.Add(ovino9);
            _animales.Add(ovino10);
            _animales.Add(ovino11);
            _animales.Add(ovino12);
            _animales.Add(ovino13);
            _animales.Add(ovino14);
            _animales.Add(ovino15);
            _animales.Add(ovino16);
            _animales.Add(ovino17);
            _animales.Add(ovino18);
            _animales.Add(ovino19);
            _animales.Add(ovino20);
            _animales.Add(ovino21);
            _animales.Add(ovino22);
            _animales.Add(ovino23);
            _animales.Add(ovino24);
            _animales.Add(ovino25);
            _animales.Add(ovino26);
            _animales.Add(ovino27);
            _animales.Add(ovino28);
            _animales.Add(ovino29);
            _animales.Add(ovino30);

        }
        #endregion

        #region Cargar Bovinos
        private void CargarBovinos()
        {
            Bovino bovino1 = new Bovino("ABCD1234", "Holstein", 500.0, 100.0, 300.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino2 = new Bovino("EFGH5678", "Angus", 600.0, 120.0, 350.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino3 = new Bovino("IJKL9012", "Hereford", 550.0, 110.0, 320.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino4 = new Bovino("MNOP3456", "Limousin", 520.0, 105.0, 310.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino5 = new Bovino("QRST7890", "Simmental", 480.0, 95.0, 290.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino6 = new Bovino("UVWX2345", "Charolais", 530.0, 106.0, 315.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino7 = new Bovino("YZAB6789", "Brahman", 470.0, 94.0, 285.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino8 = new Bovino("CDEF0123", "Texas Longhorn", 540.0, 108.0, 320.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino9 = new Bovino("GHIJ4567", "Gelbvieh", 560.0, 112.0, 325.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino10 = new Bovino("KLMN8901", "Beefmaster", 490.0, 98.0, 295.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino11 = new Bovino("OPQR2345", "Belgian Blue", 570.0, 114.0, 330.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino12 = new Bovino("STUV6789", "Santa Gertrudis", 510.0, 102.0, 305.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino13 = new Bovino("WXYZ0123", "Chianina", 490.0, 98.0, 295.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino14 = new Bovino("ABCD4567", "Red Angus", 540.0, 108.0, 320.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino15 = new Bovino("EFGH8901", "British White", 470.0, 94.0, 285.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino16 = new Bovino("IJKL2345", "Bonsmara", 530.0, 106.0, 315.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino17 = new Bovino("MNOP6789", "Maine-Anjou", 500.0, 100.0, 300.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino18 = new Bovino("QRST0123", "Tarentaise", 550.0, 110.0, 320.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino19 = new Bovino("UVWX4567", "Devon", 480.0, 95.0, 290.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino20 = new Bovino("YZAB8901", "Pinzgauer", 520.0, 105.0, 310.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino21 = new Bovino("CDEF2345", "Wagyu", 560.0, 112.0, 325.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino22 = new Bovino("GHIJ6789", "Blonde d'Aquitaine", 530.0, 106.0, 315.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino23 = new Bovino("KLMN0123", "Shorthorn", 490.0, 98.0, 295.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino24 = new Bovino("OPQR4567", "Normande", 540.0, 108.0, 320.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino25 = new Bovino("STUV8901", "Murray Grey", 470.0, 94.0, 285.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino26 = new Bovino("WXYZ2345", "Galloway", 530.0, 106.0, 315.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino27 = new Bovino("ABCD6789", "Aberdeen Angus", 500.0, 100.0, 300.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino28 = new Bovino("EFGH0123", "Brangus", 550.0, 110.0, 320.0, true, Sexo.Macho, TipoAlimento.Pastura);
            Bovino bovino29 = new Bovino("IJKL4567", "Bazadaise", 480.0, 95.0, 290.0, false, Sexo.Hembra, TipoAlimento.Grano);
            Bovino bovino30 = new Bovino("MNOP8901", "Aubrac", 520.0, 105.0, 310.0, true, Sexo.Macho, TipoAlimento.Pastura);


            _animales.Add(bovino1);
            _animales.Add(bovino2);
            _animales.Add(bovino3);
            _animales.Add(bovino4);
            _animales.Add(bovino5);
            _animales.Add(bovino6);
            _animales.Add(bovino7);
            _animales.Add(bovino8);
            _animales.Add(bovino9);
            _animales.Add(bovino10);
            _animales.Add(bovino11);
            _animales.Add(bovino12);
            _animales.Add(bovino13);
            _animales.Add(bovino14);
            _animales.Add(bovino15);
            _animales.Add(bovino16);
            _animales.Add(bovino17);
            _animales.Add(bovino18);
            _animales.Add(bovino19);
            _animales.Add(bovino20);
            _animales.Add(bovino21);
            _animales.Add(bovino22);
            _animales.Add(bovino23);
            _animales.Add(bovino24);
            _animales.Add(bovino25);
            _animales.Add(bovino26);
            _animales.Add(bovino27);
            _animales.Add(bovino28);
            _animales.Add(bovino29);
            _animales.Add(bovino30);


        }
        #endregion

        #region Cargar Potrero
        private void CargarPotreros()
        {
            Potrero potrero1 = new Potrero("La Esperanza", 15.2, 6);//se modifico de 40 a 6 para probar
            Potrero potrero2 = new Potrero("El Roble", 12.8, 35);
            Potrero potrero3 = new Potrero("Santa Rosa", 20.1, 60);
            Potrero potrero4 = new Potrero("La Fortuna", 18.5, 55);
            Potrero potrero5 = new Potrero("San Miguel", 22.3, 70);
            Potrero potrero6 = new Potrero("La Tranquilidad", 14.7, 45);
            Potrero potrero7 = new Potrero("El Encanto", 17.6, 50);
            Potrero potrero8 = new Potrero("La Aurora", 19.9, 65);
            Potrero potrero9 = new Potrero("El Paraíso", 21.4, 75);
            Potrero potrero10 = new Potrero("San José", 16.3, 48);

            AltaPotrero(potrero1);
            AltaPotrero(potrero2);
            AltaPotrero(potrero3);
            AltaPotrero(potrero4);
            AltaPotrero(potrero5);
            AltaPotrero(potrero6);
            AltaPotrero(potrero7);
            AltaPotrero(potrero8);
            AltaPotrero(potrero9);
            AltaPotrero(potrero10);
        }
        #endregion

        #region Cargar Peones y Tareas
        private void CargarTareasYPeones()
        {
            Tarea tarea1 = new Tarea("Revisar la cerca del perímetro", new DateTime(2024, 4, 28), new DateTime(2024, 4, 20));
            Tarea tarea2 = new Tarea("Fertilizar el campo", new DateTime(2024, 4, 29));
            Tarea tarea3 = new Tarea("Sembrar nuevas plantas", new DateTime(2024, 4, 30));
            Tarea tarea4 = new Tarea("Controlar las malezas", new DateTime(2024, 5, 1));
            Tarea tarea5 = new Tarea("Recolectar la cosecha", new DateTime(2024, 5, 2));
            Tarea tarea6 = new Tarea("Podar los árboles", new DateTime(2024, 5, 3));
            Tarea tarea7 = new Tarea("Regar los cultivos", new DateTime(2024, 5, 4), new DateTime(2024, 5, 1));
            Tarea tarea8 = new Tarea("Arar el suelo", new DateTime(2024, 5, 5));
            Tarea tarea9 = new Tarea("Revisar las herramientas", new DateTime(2024, 5, 6));
            Tarea tarea10 = new Tarea("Reparar el tractor", new DateTime(2024, 5, 7));
            Tarea tarea11 = new Tarea("Eliminar plagas", new DateTime(2024, 5, 8));
            Tarea tarea12 = new Tarea("Cosechar frutas", new DateTime(2024, 5, 9));
            Tarea tarea13 = new Tarea("Podar los setos", new DateTime(2024, 5, 10));
            Tarea tarea14 = new Tarea("Sembrar semillas", new DateTime(2024, 5, 11));
            Tarea tarea15 = new Tarea("Preparar el suelo para siembra", new DateTime(2024, 5, 12));
            Tarea tarea16 = new Tarea("Cuidar los animales", new DateTime(2024, 5, 13));
            Tarea tarea17 = new Tarea("Inspeccionar el ganado", new DateTime(2024, 5, 14), new DateTime(2024, 5, 13));
            Tarea tarea18 = new Tarea("Preparar el almacén", new DateTime(2024, 5, 15));
            Tarea tarea19 = new Tarea("Ordenar el equipo", new DateTime(2024, 5, 16));
            Tarea tarea20 = new Tarea("Realizar mantenimiento a maquinaria", new DateTime(2024, 5, 17));
            Tarea tarea21 = new Tarea("Preparar el terreno", new DateTime(2024, 5, 18));
            Tarea tarea22 = new Tarea("Controlar la humedad del suelo", new DateTime(2024, 5, 19), new DateTime(2024, 5, 10));
            Tarea tarea23 = new Tarea("Revisar el sistema de riego", new DateTime(2024, 5, 20));
            Tarea tarea24 = new Tarea("Sembrar hortalizas", new DateTime(2024, 5, 21));
            Tarea tarea25 = new Tarea("Limpiar los establos", new DateTime(2024, 5, 22));
            Tarea tarea26 = new Tarea("Revisar las cercas", new DateTime(2024, 5, 23));
            Tarea tarea27 = new Tarea("Desparasitar animales", new DateTime(2024, 5, 24));
            Tarea tarea28 = new Tarea("Fumigar cultivos", new DateTime(2024, 5, 25), new DateTime(2024, 5, 20));
            Tarea tarea29 = new Tarea("Trasplantar plantas", new DateTime(2024, 5, 26));
            Tarea tarea30 = new Tarea("Mantener la limpieza del campo", new DateTime(2024, 5, 27));
            Tarea tarea31 = new Tarea("Cuidar el huerto", new DateTime(2024, 5, 28));
            Tarea tarea32 = new Tarea("Controlar la temperatura del invernadero", new DateTime(2024, 5, 29));
            Tarea tarea33 = new Tarea("Sembrar árboles", new DateTime(2024, 5, 30));
            Tarea tarea34 = new Tarea("Podar las vides", new DateTime(2024, 5, 31));
            Tarea tarea35 = new Tarea("Revisar las bombas de agua", new DateTime(2024, 6, 1), new DateTime(2024, 5, 28));
            Tarea tarea36 = new Tarea("Cosechar cultivos", new DateTime(2024, 6, 2));
            Tarea tarea37 = new Tarea("Sembrar forraje", new DateTime(2024, 6, 3));
            Tarea tarea38 = new Tarea("Ajustar el sistema de riego", new DateTime(2024, 6, 4));
            Tarea tarea39 = new Tarea("Limpiar los canales de riego", new DateTime(2024, 6, 5));
            Tarea tarea40 = new Tarea("Revisar el estado de las herramientas", new DateTime(2024, 6, 6));
            Tarea tarea41 = new Tarea("Reparar las vallas", new DateTime(2024, 6, 7));
            Tarea tarea42 = new Tarea("Preparar el terreno para cultivos nuevos", new DateTime(2024, 6, 8), new DateTime(2024, 6, 8));
            Tarea tarea43 = new Tarea("Cuidar las abejas", new DateTime(2024, 6, 9));
            Tarea tarea44 = new Tarea("Controlar la temperatura del suelo", new DateTime(2024, 6, 10));
            Tarea tarea45 = new Tarea("Sembrar frutales", new DateTime(2024, 6, 11));
            Tarea tarea46 = new Tarea("Realizar cortafuegos", new DateTime(2024, 6, 12));
            Tarea tarea47 = new Tarea("Revisar las condiciones de almacenamiento", new DateTime(2024, 6, 13));
            Tarea tarea48 = new Tarea("Preparar el equipo de siembra", new DateTime(2024, 6, 14));
            Tarea tarea49 = new Tarea("Cuidar los caballos", new DateTime(2024, 6, 15));
            Tarea tarea50 = new Tarea("Controlar la humedad del ambiente", new DateTime(2024, 6, 16));
            Tarea tarea51 = new Tarea("Sembrar plantas ornamentales", new DateTime(2024, 6, 17));
            Tarea tarea52 = new Tarea("Desmalezar áreas de pastoreo", new DateTime(2024, 6, 18));
            Tarea tarea53 = new Tarea("Fertilizar árboles frutales", new DateTime(2024, 6, 19), new DateTime(2024, 6, 3));
            Tarea tarea54 = new Tarea("Revisar los sistemas de drenaje", new DateTime(2024, 6, 20));
            Tarea tarea55 = new Tarea("Sembrar hierbas medicinales", new DateTime(2024, 6, 21));
            Tarea tarea56 = new Tarea("Realizar mantenimiento a cercas eléctricas", new DateTime(2024, 6, 22));
            Tarea tarea57 = new Tarea("Podar árboles frutales", new DateTime(2024, 6, 23));
            Tarea tarea58 = new Tarea("Controlar la iluminación de invernaderos", new DateTime(2024, 6, 24));
            Tarea tarea59 = new Tarea("Sembrar cultivos de invierno", new DateTime(2024, 6, 25));
            Tarea tarea60 = new Tarea("Cosechar verduras", new DateTime(2024, 6, 26));
            Tarea tarea61 = new Tarea("Sembrar plantas aromáticas", new DateTime(2024, 6, 27));
            Tarea tarea62 = new Tarea("Revisar equipos de riego por goteo", new DateTime(2024, 6, 28));
            Tarea tarea63 = new Tarea("Cuidar aves de corral", new DateTime(2024, 6, 29));
            Tarea tarea64 = new Tarea("Fertilizar plantas ornamentales", new DateTime(2024, 6, 30), new DateTime(2024, 6, 28));
            Tarea tarea65 = new Tarea("Reparar estructuras de establos", new DateTime(2024, 7, 1));
            Tarea tarea66 = new Tarea("Desinfectar áreas de trabajo", new DateTime(2024, 7, 2));
            Tarea tarea67 = new Tarea("Sembrar árboles autóctonos", new DateTime(2024, 7, 3));
            Tarea tarea68 = new Tarea("Limpiar depósitos de agua", new DateTime(2024, 7, 4));
            Tarea tarea69 = new Tarea("Revisar sistemas de riego por aspersión", new DateTime(2024, 7, 5));
            Tarea tarea70 = new Tarea("Sembrar cultivos de primavera", new DateTime(2024, 7, 6));
            Tarea tarea71 = new Tarea("Cosechar maíz", new DateTime(2024, 7, 7));
            Tarea tarea72 = new Tarea("Sembrar árboles frutales", new DateTime(2024, 7, 8));
            Tarea tarea73 = new Tarea("Realizar mantenimiento a equipos de ordeño", new DateTime(2024, 7, 9));
            Tarea tarea74 = new Tarea("Controlar la presión de agua", new DateTime(2024, 7, 10), new DateTime(2024, 7, 9));
            Tarea tarea75 = new Tarea("Podar setos", new DateTime(2024, 7, 11));
            Tarea tarea76 = new Tarea("Sembrar legumbres", new DateTime(2024, 7, 12));
            Tarea tarea77 = new Tarea("Revisar la calidad del suelo", new DateTime(2024, 7, 13));
            Tarea tarea78 = new Tarea("Limpiar desagües", new DateTime(2024, 7, 14));
            Tarea tarea79 = new Tarea("Sembrar plantas trepadoras", new DateTime(2024, 7, 15));
            Tarea tarea80 = new Tarea("Cosechar frutos secos", new DateTime(2024, 7, 16));
            Tarea tarea81 = new Tarea("Sembrar pasto", new DateTime(2024, 7, 17));
            Tarea tarea82 = new Tarea("Cuidar colmenas", new DateTime(2024, 7, 18));
            Tarea tarea83 = new Tarea("Controlar plagas de insectos", new DateTime(2024, 7, 19), new DateTime(2024, 7, 2));
            Tarea tarea84 = new Tarea("Sembrar flores", new DateTime(2024, 7, 20));
            Tarea tarea85 = new Tarea("Fertilizar cultivos", new DateTime(2024, 7, 21));
            Tarea tarea86 = new Tarea("Revisar sistemas de riego por goteo", new DateTime(2024, 7, 22));
            Tarea tarea87 = new Tarea("Controlar temperatura en invernaderos", new DateTime(2024, 7, 23));
            Tarea tarea88 = new Tarea("Sembrar cereales", new DateTime(2024, 7, 24));
            Tarea tarea89 = new Tarea("Cosechar frutas cítricas", new DateTime(2024, 7, 25));
            Tarea tarea90 = new Tarea("Sembrar plantas de sombra", new DateTime(2024, 7, 26));
            Tarea tarea91 = new Tarea("Cuidar ovejas", new DateTime(2024, 7, 27));
            Tarea tarea92 = new Tarea("Controlar humedad en el suelo", new DateTime(2024, 7, 28));
            Tarea tarea93 = new Tarea("Sembrar plantas acuáticas", new DateTime(2024, 7, 29));
            Tarea tarea94 = new Tarea("Fumigar árboles", new DateTime(2024, 7, 30));
            Tarea tarea95 = new Tarea("Revisar compuertas de riego", new DateTime(2024, 8, 1), new DateTime(2024, 7, 28));
            Tarea tarea96 = new Tarea("Podar frutales", new DateTime(2024, 8, 2));
            Tarea tarea97 = new Tarea("Sembrar hortalizas de raíz", new DateTime(2024, 8, 3));
            Tarea tarea98 = new Tarea("Controlar sistema de riego automatizado", new DateTime(2024, 8, 4));
            Tarea tarea99 = new Tarea("Sembrar arbustos", new DateTime(2024, 8, 5));
            Tarea tarea100 = new Tarea("Cosechar bayas", new DateTime(2024, 8, 6));
            Tarea tarea101 = new Tarea("Sembrar hierbas culinarias", new DateTime(2024, 8, 7));
            Tarea tarea102 = new Tarea("Revisar tanques de almacenamiento de agua", new DateTime(2024, 8, 8));
            Tarea tarea103 = new Tarea("Cuidar cabras", new DateTime(2024, 8, 9), new DateTime(2024, 8, 8));
            Tarea tarea104 = new Tarea("Fertilizar huertos", new DateTime(2024, 8, 10));
            Tarea tarea105 = new Tarea("Reparar sistemas de drenaje", new DateTime(2024, 8, 11));
            Tarea tarea106 = new Tarea("Sembrar plantas de ornato", new DateTime(2024, 8, 12));
            Tarea tarea107 = new Tarea("Limpiar filtros de riego", new DateTime(2024, 8, 13));
            Tarea tarea108 = new Tarea("Sembrar vid", new DateTime(2024, 8, 14));
            Tarea tarea109 = new Tarea("Cosechar olivos", new DateTime(2024, 8, 15));
            Tarea tarea110 = new Tarea("Sembrar árboles frutales exóticos", new DateTime(2024, 8, 16));
            Tarea tarea111 = new Tarea("Cuidar patos", new DateTime(2024, 8, 17), new DateTime(2024, 8, 15));
            Tarea tarea112 = new Tarea("Controlar niveles de oxígeno en estanques", new DateTime(2024, 8, 18));
            Tarea tarea113 = new Tarea("Sembrar árboles de sombra", new DateTime(2024, 8, 19));
            Tarea tarea114 = new Tarea("Fertilizar pastizales", new DateTime(2024, 8, 20));
            Tarea tarea115 = new Tarea("Revisar válvulas de riego", new DateTime(2024, 8, 21));
            Tarea tarea116 = new Tarea("Podar arbustos", new DateTime(2024, 8, 22));
            Tarea tarea117 = new Tarea("Sembrar legumbres", new DateTime(2024, 8, 23));
            Tarea tarea118 = new Tarea("Controlar pH del suelo", new DateTime(2024, 8, 24));
            Tarea tarea119 = new Tarea("Sembrar plantas medicinales", new DateTime(2024, 8, 25), new DateTime(2024, 8, 20));
            Tarea tarea120 = new Tarea("Cosechar alubias", new DateTime(2024, 8, 26));
            Tarea tarea121 = new Tarea("Sembrar árboles de flor", new DateTime(2024, 8, 27));
            Tarea tarea122 = new Tarea("Cuidar caballos", new DateTime(2024, 8, 28));
            Tarea tarea123 = new Tarea("Controlar insectos plaga", new DateTime(2024, 8, 29));
            Tarea tarea124 = new Tarea("Sembrar plantas trepadoras", new DateTime(2024, 8, 30));
            Tarea tarea125 = new Tarea("Fertilizar viñas", new DateTime(2024, 9, 1));
            Tarea tarea126 = new Tarea("Revisar compuertas de riego", new DateTime(2024, 9, 2));
            Tarea tarea127 = new Tarea("Podar olivos", new DateTime(2024, 9, 3));
            Tarea tarea128 = new Tarea("Sembrar raíces tuberosas", new DateTime(2024, 9, 4), new DateTime(2024, 9, 2));
            Tarea tarea129 = new Tarea("Controlar nivel de humedad en el aire", new DateTime(2024, 9, 5));
            Tarea tarea130 = new Tarea("Sembrar plantas suculentas", new DateTime(2024, 9, 6));
            Tarea tarea131 = new Tarea("Cosechar frutos tropicales", new DateTime(2024, 9, 7));
            Tarea tarea132 = new Tarea("Sembrar árboles de madera noble", new DateTime(2024, 9, 8));
            Tarea tarea133 = new Tarea("Cuidar gansos", new DateTime(2024, 9, 9));
            Tarea tarea134 = new Tarea("Controlar plagas de roedores", new DateTime(2024, 9, 10));
            Tarea tarea135 = new Tarea("Sembrar plantas de interior", new DateTime(2024, 9, 11));
            Tarea tarea136 = new Tarea("Fertilizar palmeras", new DateTime(2024, 9, 12), new DateTime(2024, 9, 11));
            Tarea tarea137 = new Tarea("Revisar sistemas de riego por aspersión", new DateTime(2024, 9, 13), new DateTime(2024, 9, 11));
            Tarea tarea138 = new Tarea("Podar frutales tropicales", new DateTime(2024, 9, 14));
            Tarea tarea139 = new Tarea("Sembrar cereales de invierno", new DateTime(2024, 9, 15));
            Tarea tarea140 = new Tarea("Cosechar uvas", new DateTime(2024, 9, 16));
            Tarea tarea141 = new Tarea("Sembrar plantas de mariposas", new DateTime(2024, 9, 17));
            Tarea tarea142 = new Tarea("Cuidar patos", new DateTime(2024, 9, 18));
            Tarea tarea143 = new Tarea("Controlar nivel de nutrientes en el suelo", new DateTime(2024, 9, 19));
            Tarea tarea144 = new Tarea("Sembrar plantas aromáticas", new DateTime(2024, 9, 20));
            Tarea tarea145 = new Tarea("Fumigar viveros", new DateTime(2024, 9, 21));
            Tarea tarea146 = new Tarea("Revisar filtros de sistemas de riego", new DateTime(2024, 9, 22), new DateTime(2024, 9, 21));
            Tarea tarea147 = new Tarea("Podar arbustos ornamentales", new DateTime(2024, 9, 23));
            Tarea tarea148 = new Tarea("Sembrar pasto para forraje", new DateTime(2024, 9, 24));
            Tarea tarea149 = new Tarea("Cosechar granos", new DateTime(2024, 9, 25));
            Tarea tarea150 = new Tarea("Sembrar árboles frutales autóctonos", new DateTime(2024, 9, 26));


            AltaTarea(tarea1);
            AltaTarea(tarea2);
            AltaTarea(tarea3);
            AltaTarea(tarea4);
            AltaTarea(tarea5);
            AltaTarea(tarea6);
            AltaTarea(tarea7);
            AltaTarea(tarea8);
            AltaTarea(tarea9);
            AltaTarea(tarea10);
            AltaTarea(tarea11);
            AltaTarea(tarea12);
            AltaTarea(tarea13);
            AltaTarea(tarea14);
            AltaTarea(tarea15);
            AltaTarea(tarea16);
            AltaTarea(tarea17);
            AltaTarea(tarea18);
            AltaTarea(tarea19);
            AltaTarea(tarea20);
            AltaTarea(tarea21);
            AltaTarea(tarea22);
            AltaTarea(tarea23);
            AltaTarea(tarea24);
            AltaTarea(tarea25);
            AltaTarea(tarea26);
            AltaTarea(tarea27);
            AltaTarea(tarea28);
            AltaTarea(tarea29);
            AltaTarea(tarea30);
            AltaTarea(tarea31);
            AltaTarea(tarea32);
            AltaTarea(tarea33);
            AltaTarea(tarea34);
            AltaTarea(tarea35);
            AltaTarea(tarea36);
            AltaTarea(tarea37);
            AltaTarea(tarea38);
            AltaTarea(tarea39);
            AltaTarea(tarea40);
            AltaTarea(tarea41);
            AltaTarea(tarea42);
            AltaTarea(tarea43);
            AltaTarea(tarea44);
            AltaTarea(tarea45);
            AltaTarea(tarea46);
            AltaTarea(tarea47);
            AltaTarea(tarea48);
            AltaTarea(tarea49);
            AltaTarea(tarea50);
            AltaTarea(tarea51);
            AltaTarea(tarea52);
            AltaTarea(tarea53);
            AltaTarea(tarea54);
            AltaTarea(tarea55);
            AltaTarea(tarea56);
            AltaTarea(tarea57);
            AltaTarea(tarea58);
            AltaTarea(tarea59);
            AltaTarea(tarea60);
            AltaTarea(tarea61);
            AltaTarea(tarea62);
            AltaTarea(tarea63);
            AltaTarea(tarea64);
            AltaTarea(tarea65);
            AltaTarea(tarea66);
            AltaTarea(tarea67);
            AltaTarea(tarea68);
            AltaTarea(tarea69);
            AltaTarea(tarea70);
            AltaTarea(tarea71);
            AltaTarea(tarea72);
            AltaTarea(tarea73);
            AltaTarea(tarea74);
            AltaTarea(tarea75);
            AltaTarea(tarea76);
            AltaTarea(tarea77);
            AltaTarea(tarea78);
            AltaTarea(tarea79);
            AltaTarea(tarea80);
            AltaTarea(tarea81);
            AltaTarea(tarea82);
            AltaTarea(tarea83);
            AltaTarea(tarea84);
            AltaTarea(tarea85);
            AltaTarea(tarea86);
            AltaTarea(tarea87);
            AltaTarea(tarea88);
            AltaTarea(tarea89);
            AltaTarea(tarea90);
            AltaTarea(tarea91);
            AltaTarea(tarea92);
            AltaTarea(tarea93);
            AltaTarea(tarea94);
            AltaTarea(tarea95);
            AltaTarea(tarea96);
            AltaTarea(tarea97);
            AltaTarea(tarea98);
            AltaTarea(tarea99);
            AltaTarea(tarea100);
            AltaTarea(tarea101);
            AltaTarea(tarea102);
            AltaTarea(tarea103);
            AltaTarea(tarea104);
            AltaTarea(tarea105);
            AltaTarea(tarea106);
            AltaTarea(tarea107);
            AltaTarea(tarea108);
            AltaTarea(tarea109);
            AltaTarea(tarea110);
            AltaTarea(tarea111);
            AltaTarea(tarea112);
            AltaTarea(tarea113);
            AltaTarea(tarea114);
            AltaTarea(tarea115);
            AltaTarea(tarea116);
            AltaTarea(tarea117);
            AltaTarea(tarea118);
            AltaTarea(tarea119);
            AltaTarea(tarea120);
            AltaTarea(tarea121);
            AltaTarea(tarea122);
            AltaTarea(tarea123);
            AltaTarea(tarea124);
            AltaTarea(tarea125);
            AltaTarea(tarea126);
            AltaTarea(tarea127);
            AltaTarea(tarea128);
            AltaTarea(tarea129);
            AltaTarea(tarea130);
            AltaTarea(tarea131);
            AltaTarea(tarea132);
            AltaTarea(tarea133);
            AltaTarea(tarea134);
            AltaTarea(tarea135);
            AltaTarea(tarea136);
            AltaTarea(tarea137);
            AltaTarea(tarea138);
            AltaTarea(tarea139);
            AltaTarea(tarea140);
            AltaTarea(tarea141);
            AltaTarea(tarea142);
            AltaTarea(tarea143);
            AltaTarea(tarea144);
            AltaTarea(tarea145);
            AltaTarea(tarea146);
            AltaTarea(tarea147);
            AltaTarea(tarea148);
            AltaTarea(tarea149);
            AltaTarea(tarea150);


            Peon peon1 = new(true, "residente1@example.com", "contrasenia1", "Juan");
            Peon peon2 = new(false, "residente2@example.com", "contrasenia2", "María");
            Peon peon3 = new(true, "residente3@example.com", "contrasenia3", "Pedro");
            Peon peon4 = new(false, "residente4@example.com", "contrasenia4", "Ana");
            Peon peon5 = new(true, "residente5@example.com", "contrasenia5", "Luis");
            Peon peon6 = new(false, "residente6@example.com", "contrasenia6", "Laura");
            Peon peon7 = new(true, "residente7@example.com", "contrasenia7", "Diego");
            Peon peon8 = new(false, "residente8@example.com", "contrasenia8", "Lucía");
            Peon peon9 = new(true, "residente9@example.com", "contrasenia9", "Sofía");
            Peon peon10 = new(false, "residente10@example.com", "contrasenia10", "Carlos");

            _empleados.Add(peon1);
            _empleados.Add(peon2);
            _empleados.Add(peon3);
            _empleados.Add(peon4);
            _empleados.Add(peon5);
            _empleados.Add(peon6);
            _empleados.Add(peon7);
            _empleados.Add(peon8);
            _empleados.Add(peon8);
            _empleados.Add(peon10);


            peon1.AgregarTarea(tarea1);
            peon1.AgregarTarea(tarea2);
            peon1.AgregarTarea(tarea3);
            peon1.AgregarTarea(tarea4);
            peon1.AgregarTarea(tarea5);
            peon1.AgregarTarea(tarea6);
            peon1.AgregarTarea(tarea7);
            peon1.AgregarTarea(tarea8);
            peon1.AgregarTarea(tarea9);
            peon1.AgregarTarea(tarea10);
            peon1.AgregarTarea(tarea11);
            peon1.AgregarTarea(tarea12);
            peon1.AgregarTarea(tarea13);
            peon1.AgregarTarea(tarea14);
            peon1.AgregarTarea(tarea15);

            peon2.AgregarTarea(tarea16);
            peon2.AgregarTarea(tarea17);
            peon2.AgregarTarea(tarea18);
            peon2.AgregarTarea(tarea19);
            peon2.AgregarTarea(tarea20);
            peon2.AgregarTarea(tarea21);
            peon2.AgregarTarea(tarea22);
            peon2.AgregarTarea(tarea23);
            peon2.AgregarTarea(tarea24);
            peon2.AgregarTarea(tarea25);
            peon2.AgregarTarea(tarea26);
            peon2.AgregarTarea(tarea27);
            peon2.AgregarTarea(tarea28);
            peon2.AgregarTarea(tarea29);
            peon2.AgregarTarea(tarea30);

            peon3.AgregarTarea(tarea31);
            peon3.AgregarTarea(tarea32);
            peon3.AgregarTarea(tarea33);
            peon3.AgregarTarea(tarea34);
            peon3.AgregarTarea(tarea35);
            peon3.AgregarTarea(tarea36);
            peon3.AgregarTarea(tarea37);
            peon3.AgregarTarea(tarea38);
            peon3.AgregarTarea(tarea39);
            peon3.AgregarTarea(tarea40);
            peon3.AgregarTarea(tarea41);
            peon3.AgregarTarea(tarea42);
            peon3.AgregarTarea(tarea43);
            peon3.AgregarTarea(tarea44);
            peon3.AgregarTarea(tarea45);

            peon4.AgregarTarea(tarea46);
            peon4.AgregarTarea(tarea47);
            peon4.AgregarTarea(tarea48);
            peon4.AgregarTarea(tarea49);
            peon4.AgregarTarea(tarea50);
            peon4.AgregarTarea(tarea51);
            peon4.AgregarTarea(tarea52);
            peon4.AgregarTarea(tarea53);
            peon4.AgregarTarea(tarea54);
            peon4.AgregarTarea(tarea55);
            peon4.AgregarTarea(tarea56);
            peon4.AgregarTarea(tarea57);
            peon4.AgregarTarea(tarea58);
            peon4.AgregarTarea(tarea59);
            peon4.AgregarTarea(tarea60);

            peon5.AgregarTarea(tarea61);
            peon5.AgregarTarea(tarea62);
            peon5.AgregarTarea(tarea63);
            peon5.AgregarTarea(tarea64);
            peon5.AgregarTarea(tarea65);
            peon5.AgregarTarea(tarea66);
            peon5.AgregarTarea(tarea67);
            peon5.AgregarTarea(tarea68);
            peon5.AgregarTarea(tarea69);
            peon5.AgregarTarea(tarea70);
            peon5.AgregarTarea(tarea71);
            peon5.AgregarTarea(tarea72);
            peon5.AgregarTarea(tarea73);
            peon5.AgregarTarea(tarea74);
            peon5.AgregarTarea(tarea75);

            peon6.AgregarTarea(tarea76);
            peon6.AgregarTarea(tarea77);
            peon6.AgregarTarea(tarea78);
            peon6.AgregarTarea(tarea79);
            peon6.AgregarTarea(tarea80);
            peon6.AgregarTarea(tarea81);
            peon6.AgregarTarea(tarea82);
            peon6.AgregarTarea(tarea83);
            peon6.AgregarTarea(tarea84);
            peon6.AgregarTarea(tarea85);
            peon6.AgregarTarea(tarea86);
            peon6.AgregarTarea(tarea87);
            peon6.AgregarTarea(tarea88);
            peon6.AgregarTarea(tarea89);
            peon6.AgregarTarea(tarea90);

            peon7.AgregarTarea(tarea91);
            peon7.AgregarTarea(tarea92);
            peon7.AgregarTarea(tarea93);
            peon7.AgregarTarea(tarea94);
            peon7.AgregarTarea(tarea95);
            peon7.AgregarTarea(tarea96);
            peon7.AgregarTarea(tarea97);
            peon7.AgregarTarea(tarea98);
            peon7.AgregarTarea(tarea99);
            peon7.AgregarTarea(tarea100);
            peon7.AgregarTarea(tarea101);
            peon7.AgregarTarea(tarea102);
            peon7.AgregarTarea(tarea103);
            peon7.AgregarTarea(tarea104);
            peon7.AgregarTarea(tarea105);

            peon8.AgregarTarea(tarea106);
            peon8.AgregarTarea(tarea107);
            peon8.AgregarTarea(tarea108);
            peon8.AgregarTarea(tarea109);
            peon8.AgregarTarea(tarea110);
            peon8.AgregarTarea(tarea111);
            peon8.AgregarTarea(tarea112);
            peon8.AgregarTarea(tarea113);
            peon8.AgregarTarea(tarea114);
            peon8.AgregarTarea(tarea115);
            peon8.AgregarTarea(tarea116);
            peon8.AgregarTarea(tarea117);
            peon8.AgregarTarea(tarea118);
            peon8.AgregarTarea(tarea119);
            peon8.AgregarTarea(tarea120);

            peon9.AgregarTarea(tarea121);
            peon9.AgregarTarea(tarea122);
            peon9.AgregarTarea(tarea123);
            peon9.AgregarTarea(tarea124);
            peon9.AgregarTarea(tarea125);
            peon9.AgregarTarea(tarea126);
            peon9.AgregarTarea(tarea127);
            peon9.AgregarTarea(tarea128);
            peon9.AgregarTarea(tarea129);
            peon9.AgregarTarea(tarea130);
            peon9.AgregarTarea(tarea131);
            peon9.AgregarTarea(tarea132);
            peon9.AgregarTarea(tarea133);
            peon9.AgregarTarea(tarea134);
            peon9.AgregarTarea(tarea135);

            peon10.AgregarTarea(tarea136);
            peon10.AgregarTarea(tarea137);
            peon10.AgregarTarea(tarea138);
            peon10.AgregarTarea(tarea139);
            peon10.AgregarTarea(tarea140);
            peon10.AgregarTarea(tarea141);
            peon10.AgregarTarea(tarea142);
            peon10.AgregarTarea(tarea143);
            peon10.AgregarTarea(tarea144);
            peon10.AgregarTarea(tarea145);
            peon10.AgregarTarea(tarea146);
            peon10.AgregarTarea(tarea147);
            peon10.AgregarTarea(tarea148);
            peon10.AgregarTarea(tarea149);
            peon10.AgregarTarea(tarea150);

        }
        #endregion

        #region Cargar Vacunas
        private void CargarVacunas()
        {
            Vacuna vacuna1 = new Vacuna("Vacuna contra la Fiebre Aftosa", "Vacuna para prevenir la fiebre aftosa en el ganado bovino.", "Virus de la Fiebre Aftosa");
            Vacuna vacuna2 = new Vacuna("Vacuna contra la Carbunco", "Vacuna para prevenir el carbunco en ovinos y bovinos.", "Bacillus anthracis");
            Vacuna vacuna3 = new Vacuna("Vacuna contra la Clostridiosis", "Vacuna para prevenir la clostridiosis en ovinos y bovinos.", "Clostridium perfringens");
            Vacuna vacuna4 = new Vacuna("Vacuna contra la Paratuberculosis", "Vacuna para prevenir la paratuberculosis en bovinos.", "Mycobacterium avium subespecie paratuberculosis");
            Vacuna vacuna5 = new Vacuna("Vacuna contra la Enterotoxemia", "Vacuna para prevenir la enterotoxemia en ovinos y bovinos.", "Clostridium perfringens tipo C y D");
            Vacuna vacuna6 = new Vacuna("Vacuna contra la Anaplasmosis", "Vacuna para prevenir la anaplasmosis en bovinos.", "Anaplasma marginale");
            Vacuna vacuna7 = new Vacuna("Vacuna contra la Brucelosis", "Vacuna para prevenir la brucelosis en ovinos y bovinos.", "Brucella abortus");
            Vacuna vacuna8 = new Vacuna("Vacuna contra la Enfermedad de la lengua azul", "Vacuna para prevenir la enfermedad de la lengua azul en ovinos.", "Virus de la lengua azul");
            Vacuna vacuna9 = new Vacuna("Vacuna contra la Peste de los pequeños rumiantes", "Vacuna para prevenir la peste de los pequeños rumiantes en ovinos.", "Virus de la peste de los pequeños rumiantes");
            Vacuna vacuna10 = new Vacuna("Vacuna contra la Mastitis", "Vacuna para prevenir la mastitis en vacas lecheras.", "Varios patógenos bacterianos como Staphylococcus aureus y Streptococcus agalactiae");

            AltaVacuna(vacuna1);
            AltaVacuna(vacuna2);
            AltaVacuna(vacuna3);
            AltaVacuna(vacuna4);
            AltaVacuna(vacuna5);
            AltaVacuna(vacuna6);
            AltaVacuna(vacuna7);
            AltaVacuna(vacuna8);
            AltaVacuna(vacuna9);
            AltaVacuna(vacuna10);

        }
        #endregion

        #region Cargar Ganado En Potrero
        private void CargarGanadoEnPotreros()
        {
            try
            {
                _potreros[0].AgragarGanado(_animales[0]);
                _potreros[0].AgragarGanado(_animales[1]);
                _potreros[0].AgragarGanado(_animales[2]);
                _potreros[0].AgragarGanado(_animales[3]);
                _potreros[0].AgragarGanado(_animales[4]);
                _potreros[0].AgragarGanado(_animales[5]);

                _potreros[1].AgragarGanado(_animales[6]);
                _potreros[1].AgragarGanado(_animales[7]);
                _potreros[1].AgragarGanado(_animales[8]);
                _potreros[1].AgragarGanado(_animales[9]);
                _potreros[1].AgragarGanado(_animales[10]);
                _potreros[1].AgragarGanado(_animales[11]);

                _potreros[2].AgragarGanado(_animales[12]);
                _potreros[2].AgragarGanado(_animales[13]);
                _potreros[2].AgragarGanado(_animales[14]);
                _potreros[2].AgragarGanado(_animales[15]);
                _potreros[2].AgragarGanado(_animales[16]);
                _potreros[2].AgragarGanado(_animales[17]);

                _potreros[3].AgragarGanado(_animales[18]);
                _potreros[3].AgragarGanado(_animales[19]);
                _potreros[3].AgragarGanado(_animales[20]);
                _potreros[3].AgragarGanado(_animales[21]);
                _potreros[3].AgragarGanado(_animales[22]);
                _potreros[3].AgragarGanado(_animales[23]);

                _potreros[4].AgragarGanado(_animales[24]);
                _potreros[4].AgragarGanado(_animales[25]);
                _potreros[4].AgragarGanado(_animales[26]);
                _potreros[4].AgragarGanado(_animales[27]);
                _potreros[4].AgragarGanado(_animales[28]);
                _potreros[4].AgragarGanado(_animales[29]);

                _potreros[5].AgragarGanado(_animales[30]);
                _potreros[5].AgragarGanado(_animales[31]);
                _potreros[5].AgragarGanado(_animales[32]);
                _potreros[5].AgragarGanado(_animales[33]);
                _potreros[5].AgragarGanado(_animales[34]);
                _potreros[5].AgragarGanado(_animales[35]);

                _potreros[6].AgragarGanado(_animales[36]);
                _potreros[6].AgragarGanado(_animales[37]);
                _potreros[6].AgragarGanado(_animales[38]);
                _potreros[6].AgragarGanado(_animales[39]);
                _potreros[6].AgragarGanado(_animales[40]);
                _potreros[6].AgragarGanado(_animales[41]);

                _potreros[7].AgragarGanado(_animales[42]);
                _potreros[7].AgragarGanado(_animales[43]);
                _potreros[7].AgragarGanado(_animales[44]);
                _potreros[7].AgragarGanado(_animales[45]);
                _potreros[7].AgragarGanado(_animales[46]);
                _potreros[7].AgragarGanado(_animales[47]);

                _potreros[8].AgragarGanado(_animales[48]);
                _potreros[8].AgragarGanado(_animales[49]);
                _potreros[8].AgragarGanado(_animales[50]);
                _potreros[8].AgragarGanado(_animales[51]);
                _potreros[8].AgragarGanado(_animales[52]);
                _potreros[8].AgragarGanado(_animales[53]);

                _potreros[9].AgragarGanado(_animales[54]);
                _potreros[9].AgragarGanado(_animales[55]);
                _potreros[9].AgragarGanado(_animales[56]);
                _potreros[9].AgragarGanado(_animales[57]);
                _potreros[9].AgragarGanado(_animales[58]);
                _potreros[9].AgragarGanado(_animales[59]);

            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }

        }
        #endregion

        #region Cargar Vacunaciones
        private void CargarVacunaciones()
        {
            try
            {
                _animales[0].AgregarVacunacion(_vacunas[0]);
                _animales[1].AgregarVacunacion(_vacunas[1]);
                _animales[2].AgregarVacunacion(_vacunas[2]);
                _animales[3].AgregarVacunacion(_vacunas[3]);
                _animales[4].AgregarVacunacion(_vacunas[4]);
                _animales[5].AgregarVacunacion(_vacunas[5]);
                _animales[6].AgregarVacunacion(_vacunas[6]);
                _animales[7].AgregarVacunacion(_vacunas[7]);
                _animales[8].AgregarVacunacion(_vacunas[8]);
                _animales[9].AgregarVacunacion(_vacunas[9]);
                _animales[10].AgregarVacunacion(_vacunas[0]);
                _animales[11].AgregarVacunacion(_vacunas[1]);
                _animales[12].AgregarVacunacion(_vacunas[2]);
                _animales[13].AgregarVacunacion(_vacunas[3]);
                _animales[14].AgregarVacunacion(_vacunas[4]);
                _animales[15].AgregarVacunacion(_vacunas[5]);
                _animales[16].AgregarVacunacion(_vacunas[6]);
                _animales[17].AgregarVacunacion(_vacunas[7]);
                _animales[18].AgregarVacunacion(_vacunas[8]);
                _animales[19].AgregarVacunacion(_vacunas[9]);
                _animales[20].AgregarVacunacion(_vacunas[0]);
                _animales[21].AgregarVacunacion(_vacunas[1]);
                _animales[22].AgregarVacunacion(_vacunas[2]);
                _animales[23].AgregarVacunacion(_vacunas[3]);
                _animales[24].AgregarVacunacion(_vacunas[4]);
                _animales[25].AgregarVacunacion(_vacunas[5]);
                _animales[26].AgregarVacunacion(_vacunas[6]);
                _animales[27].AgregarVacunacion(_vacunas[7]);
                _animales[28].AgregarVacunacion(_vacunas[8]);
                _animales[29].AgregarVacunacion(_vacunas[9]);
                _animales[30].AgregarVacunacion(_vacunas[0]);
                _animales[31].AgregarVacunacion(_vacunas[1]);
                _animales[32].AgregarVacunacion(_vacunas[2]);
                _animales[33].AgregarVacunacion(_vacunas[3]);
                _animales[34].AgregarVacunacion(_vacunas[4]);
                _animales[35].AgregarVacunacion(_vacunas[5]);
                _animales[36].AgregarVacunacion(_vacunas[6]);
                _animales[37].AgregarVacunacion(_vacunas[7]);
                _animales[38].AgregarVacunacion(_vacunas[8]);
                _animales[39].AgregarVacunacion(_vacunas[9]);
                _animales[40].AgregarVacunacion(_vacunas[0]);
                _animales[41].AgregarVacunacion(_vacunas[1]);
                _animales[42].AgregarVacunacion(_vacunas[2]);
                _animales[43].AgregarVacunacion(_vacunas[3]);
                _animales[44].AgregarVacunacion(_vacunas[4]);
                _animales[45].AgregarVacunacion(_vacunas[5]);
                _animales[46].AgregarVacunacion(_vacunas[6]);
                _animales[47].AgregarVacunacion(_vacunas[7]);
                _animales[48].AgregarVacunacion(_vacunas[8]);
                _animales[49].AgregarVacunacion(_vacunas[9]);
                _animales[50].AgregarVacunacion(_vacunas[0]);
                _animales[51].AgregarVacunacion(_vacunas[1]);
                _animales[52].AgregarVacunacion(_vacunas[2]);
                _animales[53].AgregarVacunacion(_vacunas[3]);
                _animales[54].AgregarVacunacion(_vacunas[4]);
                _animales[55].AgregarVacunacion(_vacunas[5]);
                _animales[56].AgregarVacunacion(_vacunas[6]);
                _animales[57].AgregarVacunacion(_vacunas[7]);
                _animales[58].AgregarVacunacion(_vacunas[8]);
                _animales[59].AgregarVacunacion(_vacunas[9]);

            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }

        }
        #endregion


        //ALTAS

        public void AltaEmpleado(Empleado emp)
        {
            try
            {
                emp.Validar();
                _empleados.Add(emp);
            }
            catch (Exception e)
            {

                throw e;
            }

        }

        public void AltaPeon(Peon p)
        {
            
            try
            {
                foreach (Empleado emp in _empleados)
                {
                    if(emp.Email == p.Email)
                    {
                        throw new Exception("mail ya registrado");
                    }
                }
                
                p.Validar();
                _empleados.Add(p);
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        public void AltaGanado(Ganado g)
        {

            try
            {
                g.Validar();
              
                if (!(_animales.Contains(g)))
                {
                    _animales.Add(g);

                }
                else
                {
                    throw new Exception("El animal ya existe en el sistema");

                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
                throw e;
            }
        }

        public void AltaVacuna(Vacuna v)
        {

            try
            {
                v.Validar();
                if (!(_vacunas.Contains(v)))
                {
                    _vacunas.Add(v);

                }
                else
                {
                    throw new Exception("La vacuna ya existe en el sistema");

                }
            }
            catch (Exception e)
            {

                throw e;
            }

        }

        public void AltaTarea(Tarea t)
        {
            try
            {
                t.Validar();
                _tareas.Add(t);
            }
            catch (Exception e)
            {

                throw e;
            }

        }

        public void AltaPotrero(Potrero p)
        {
            try
            {
                p.Validar();
                _potreros.Add(p);
            }
            catch (Exception e)
            {

                throw e;
            }

        }

        //GETS

        public List<Ganado> GetGanado()
        {
            return _animales;
        }

        public List<Potrero> GetPotreros()
        {
            return _potreros;
        }

        public List<Potrero> GetPotrerosOrdenados()
        {
            List<Potrero> listaAux = _potreros;
            listaAux.Sort();
            return listaAux;
        }

        public List<Empleado> GetEmpleados()
        {
            return _empleados;
        }

        public List<Tarea> GetTareas()
        {
            return _tareas;
        }

        public List<Vacuna> GetVacunas()
        {
            return _vacunas;
        }
               
        public double GetPrecioKgLana()
        {
            return Ovino.GetPrecioKgLana();
        }
        public double GetPrecioKgPieOvino()
        {
            return Ovino.GetPrecioKgPie();
        }
        public double GetPrecioKgPieBovino()
        {
            return Bovino.GetPrecioKgPie();
        }
        #region GET SISTEMA
        public static Sistema GetSistema()
        {
            if (_instance == null)
            {
                _instance = new Sistema();
            }
            return _instance;
        }
        #endregion
        
        
        //MODIFICAR


        public void ModificarKgLana(double precio)
        {
            Ovino.SetPrecioKgLana(precio);
        }
        public void ModificarKgPieBovino(double precio)
        {
            Bovino.SetPrecioKgPie(precio);
        }
        public void ModificarKgPieOvino(double precio)
        {
            Ovino.SetPrecioKgPie(precio);
        }

        //Tambien pueden recibir el objeto directamente
        #region Vacunar Ganado
        public void VacunarGanado(string codigoGanado, string nombreVacuna)
        {
            Ganado animal = null;
            Vacuna vacuna = null;
            TimeSpan edadGanado;


            foreach (Vacuna vac in _vacunas)
            {
                if (vac.Nombre == nombreVacuna)
                {
                    vacuna = vac;
                }
            }

            foreach (Ganado g in _animales)
            {
                if (g.GetCodigo() == codigoGanado)
                {
                    animal = g;
                    edadGanado = g.FechaNac.Subtract(DateTime.Now);
                    if (edadGanado.TotalDays > 90)
                    {
                        g.AgregarVacunacion(vacuna);
                    }
                    else
                    {
                        throw new Exception("El animal no cumple con la edad minima");
                    }

                }
            }
            if (animal == null || vacuna == null)
            {
                throw new Exception("No existe ganado o vacuna con ese código");
            }
        }
        #endregion

        #region Agregar Ganado En Potrero
        public void AgregarGanadoAlPotrero(string codigoGanado, string descPotrero)
        {
            Ganado gan = null;
            Potrero pot = null;

            foreach (Potrero p in _potreros)
            {
                if (p.Desc == descPotrero)
                {
                    pot = p;
                }
            }

            foreach (Ganado g in _animales)
            {
                if (g.Codigo == codigoGanado)
                {
                    gan = g;
                }
            }

            if (gan != null && pot != null)
            {
                try
                {
                    pot.AgragarGanado(gan);
                }
                catch (Exception e)
                {

                    throw e;
                }

            }
            else
            {
                throw new Exception("Potrero o animal no encontrado");
            }
        }
        #endregion


        public Empleado Login(string user, string pass)
        {
            foreach(Empleado em in _empleados)
            {
                if (em.Contrasenia.Equals(pass) && em.Email.Equals(user))
                {
                    return em;
                }
            }
            return null;
        }
        
    
        public List<Tarea> FiltroTareasControladorPeon(int? peonId)
        {
             
            //buscoPeonPorid
            foreach(Peon peon in listaPeones())
            {
                if(peon.Id == peonId && peon.getTipo()=="peon")
                {
                   return peon.FiltrarTareasSinCompletarPorFechaPactada();
                }
            }
            return null;
           
        }
   
        public List<Peon> listaPeones()
        {
            List<Peon> listaPeones = new List<Peon> ();
            
            foreach(Empleado emp in _empleados) 
            {
                if (emp.getTipo() == "peon")
                {
                    listaPeones.Add((Peon)emp);
                }
            }
            
            return listaPeones;
        }
    
        public Peon BuscarPeonPorId(int? id)
        {
            foreach (Peon peon in listaPeones())
            {
                if (peon.Id == id)
                {
                    return peon;
                }
            }
            return null;
        }

        public List<Ganado> GanadoLibre()
        {
            List<Ganado> ganadoLibre = new List<Ganado>();  

            foreach(Ganado ganado in _animales)
            {
                if (!ganado.EstaEnPotrero)
                {
                    ganadoLibre.Add(ganado);
                }
            }
            return ganadoLibre;
        }
    
        public Potrero PotreroPorId(int potreroId)
        {
            Potrero potrero = null;

            foreach(Potrero p in _potreros)
            {
                if(p.Id == potreroId)
                {
                    potrero= p;
                }
            }

            return potrero;

        }
    
        public Ganado GanadoPorId(int ganadoId)
        {
            Ganado ganado = null;

            foreach (Ganado g in _animales)
            {
                if (g.Id == ganadoId)
                {
                    ganado = g;
                }
            }

            return ganado;
        }
    
    
        public List<Ganado> GanadoPorPesoYTipo(double peso, string tipo)
        {
            List<Ganado> ganadoFiltrado = new List<Ganado>();
            
            foreach(Ganado g in _animales)
            {
                if(g.PesoActual > peso && g.getTipo() == tipo)
                {
                    ganadoFiltrado.Add(g);
                }
            }
             
            return ganadoFiltrado;
        }
    
    
    }
}