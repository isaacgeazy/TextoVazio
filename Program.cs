/* Verificar se um texto está vazio ou não */
Console.Clear();
Console.BackgroundColor = ConsoleColor.White;
Console.ForegroundColor = ConsoleColor.Red;

string texto, modificador;

Console.WriteLine("-- VERIFICADOR DE TEXTO VAZIO --");
Console.ResetColor();
Console.WriteLine();
Console.Write("Digite algo ou não: ");
texto = Console.ReadLine();
modificador = Convert.ToString(texto);

if(String.IsNullOrEmpty(modificador) == false)
{
    Console.Clear();
    Console.WriteLine("Você digitou algo!");
}
else
{
    Console.Clear();
    Console.WriteLine("Você não digitou... ");
}