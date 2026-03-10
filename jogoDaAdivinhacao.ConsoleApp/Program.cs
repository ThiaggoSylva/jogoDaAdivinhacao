using System.Security.Cryptography;

while (true == true)
{
Console.Clear();

Console.WriteLine("--------------------------");
Console.WriteLine("Jogo de Adivinhação");
Console.WriteLine("--------------------------");

int numeroAleatorio = RandomNumberGenerator.GetInt32(1, 21);

Console.Write("Digite um número entre 1 e 20 ");

string? Chute = Console.ReadLine();

int numeroDigitado = Convert.ToInt32(Chute);

if(numeroDigitado == numeroAleatorio)
{
Console.WriteLine("--------------------------");
Console.WriteLine("Parabéns Você Acertou!!! ");
Console.WriteLine("--------------------------");
}
else if (numeroDigitado > numeroAleatorio)
{
Console.WriteLine("--------------------------");
Console.WriteLine("O número digitado foi maior que o número secreto ");
Console.WriteLine("--------------------------");
}
else
{
Console.WriteLine("--------------------------");
Console.WriteLine("O número digitado foi menor que o numero secreto ");
Console.WriteLine("--------------------------");
}

Console.WriteLine("Deseja Continuar? (S/N)");
string? opcaoContinuar = Console.ReadLine();

if(opcaoContinuar!.ToUpper() != "S")
    {
        break;
    }
Console.ReadLine();

}