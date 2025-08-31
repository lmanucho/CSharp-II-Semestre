Console.Write("Ingrese la calificación del estudiante: ");
int nota = Convert.ToInt32(Console.ReadLine());

if (nota >= 70)
{
    Console.WriteLine("Aprobado ");
}
else if (nota >= 50)
{
    Console.WriteLine("Recuperación ");
}
else
{
    Console.WriteLine("Reprobado ");
}

Console.ReadLine();
