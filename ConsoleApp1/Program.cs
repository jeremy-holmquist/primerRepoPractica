class Program
{

 public static void Main()
    {
        int numero;
        int numero2;
        Console.WriteLine("hola mundo");
        Console.WriteLine("escriba un numero");
        numero = int.Parse(Console.ReadLine());
        Console.WriteLine("escribe otro numero");
        numero2 = int.Parse(Console.ReadLine());
        int resultado = numero + numero2;
        Console.WriteLine($"la suma de sus numeros es:{resultado}");



    }   



}
