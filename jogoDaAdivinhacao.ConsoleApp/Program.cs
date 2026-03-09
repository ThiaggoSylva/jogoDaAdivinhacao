using System.Security.Cryptography;

Console.WriteLine("--------------------------");
Console.WriteLine("Jogo de Adivinhação");
Console.WriteLine("--------------------------");

int numeroAleatorio = RandomNumberGenerator.GetInt32(1, 21);

Console.Write("Digite um número entre 1 e 20 ");

string? Chute = Console.ReadLine();

Console.WriteLine("O Valor Digitado Foi: " + Chute);
Console.WriteLine("O Valor aleatório era: " + numeroAleatorio);
Console.ReadLine();