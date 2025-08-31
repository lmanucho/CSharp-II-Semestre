Console.Write("Ingrese la calificación del estudiante: ");
int nota2 = Convert.ToInt32(Console.ReadLine());

switch (nota2)
{
    case int n when n >= 70:
        Console.WriteLine("Aprobado ✅");
        break;
    case int n when n >= 50 && n <= 69:
        Console.WriteLine("Recuperación ⚠️");
        break;
    case int n when n < 50:
        Console.WriteLine("Reprobado ❌");
        break;
    default:
        Console.WriteLine("Nota inválida");
        break;
}

Console.ReadLine();

