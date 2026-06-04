int valor;
do
{
    Console.Write("Digite um valor positivo: ");
    valor = int.Parse(Console.ReadLine());
} while (valor <= 0);

int intervaloInicio;
int intervaloFim;
do
{
    Console.Write("Digite um valor positivo para o início do intervalo: ");
    intervaloInicio = int.Parse(Console.ReadLine());
} while (intervaloInicio <= 0);
do
{
    Console.Clear();
    Console.Write("Digite o valor positivo para o fim do intervalo, sendo que deve ser maior o início do intervalo: ");
    intervaloFim = int.Parse(Console.ReadLine());
} while (intervaloFim <= 0 || intervaloFim <= intervaloInicio);
for (int i = intervaloFim; i >= intervaloInicio; i--)
{
    int varTabuada = valor * i;
    Console.WriteLine($"{i}: {varTabuada}");
}
Console.ReadLine();