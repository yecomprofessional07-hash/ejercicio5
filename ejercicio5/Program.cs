// See https://aka.ms/new-console-template for more information
using ejercicio5;

Console.WriteLine("Nombre: Erin Yareth Soza Euceda");
Console.WriteLine("Numero de cuenta: 20241900227");


List<Alumno> alumnos = new List<Alumno> 
{
    new Alumno("Juan", "Torres", new DateTime(2003, 6, 7), 65),
    new Alumno("Luis", "Lopez", new DateTime(2008, 7, 11), 70),
    new Alumno("Scott", "Philgrim", new DateTime(2010,8,13), 100),
    new Alumno("Senku", "Ishigami", new DateTime(2014,10,10),100),
    new Alumno("Alfredo", "ALmendres", new DateTime(2000,10,4),72),
    new Alumno("Marisol", "Soperano", new DateTime(2001, 8,16), 60),
    new Alumno("Mario", "Mezas", new DateTime(2012, 10,12), 50),
    new Alumno("Erin", "Soza", new DateTime(2005, 5,4),100)
};

Console.WriteLine("\n----------Filtrando por Apellidos---------------");
string Fil_Ape = "Philgrim";
List<Alumno> F_apellido = alumnos.Where(x => x.Apellido == Fil_Ape).ToList();
foreach (var alumno in F_apellido)
{
    Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Nació: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota} \n");
}

Console.WriteLine("\n----------Filtrando por Fechas------------");
DateTime fecha = new DateTime(2010, 8, 13);
List<Alumno> F_fecha = alumnos.Where(x => x.FechaNacimiento == fecha).ToList();
foreach (var alumno in F_fecha)
{
    Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Nació: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota} \n");
}

Console.WriteLine("\n----------Filtrando por Notas---------------");
int notas = 70;
List<Alumno> F_nota = alumnos.Where(x => x.Nota >= notas).ToList();
foreach (var alumno in F_nota)
{
    Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Nació: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota} \n");
}

int sumatorianota = 0;
foreach (var alumno in alumnos)
{
    sumatorianota = sumatorianota + alumno.Nota;
}
double prom_nota = sumatorianota / alumnos.Count;
Console.WriteLine($"Promedio por todas las notas es: {prom_nota}");