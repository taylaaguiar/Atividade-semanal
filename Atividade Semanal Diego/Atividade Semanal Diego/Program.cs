// See https://aka.ms/new-console-template for more information

Console.Write("Digite um número inteiro positivo: ");
int numero = int.Parse(Console.ReadLine());
bool Primo = true;

if (numero <= 1)
{
    Primo = false;
}
else
{
    for (int i = 2; i <= Math.Sqrt(numero); i++)
    {
        if (numero % i == 0)
        {
            Primo = false;
            break;
        }
    }
}

if (Primo)
    Console.WriteLine($"{numero} é um número primo.");
else
    Console.WriteLine($"{numero} não é um número primo.");
