using System;
using System.Collections.Generic;

Stack<string> history = new Stack<string>();
Queue<string> queue = new Queue<string>();

var Comandos = new Dictionary<int, Action>
{
    { 1, Escrever },
    { 2, Desfazer },
    { 3, SendToPrintQueue },
    { 4, PrintNext }
};

int option;

while (true)
{
    Console.Write
    (
        "\n1 - Escrever Texto\n" +
        "2 - Desfazer\n" +
        "3 - Enviar para a impressão\n" +
        "4 - Imprimir próximo\n" +
        "Escolha: "
     );

    if (!int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 4)
    {
        continue;
    }

    Comandos[option].Invoke();
}

void Escrever()
{
    Console.Write("Digite a ação feita: ");
    string? action = Console.ReadLine();
    history.Push(action);
    Console.WriteLine("Ação registrada.");
}

void Desfazer()
{
    if (history.Count > 0)
    {
        string desfeita = history.Pop();
        Console.WriteLine($"Desfeito: {desfeita}");
    }
    else Console.WriteLine("Nada para desfazer.");
}

void SendToPrintQueue()
{
    Console.WriteLine("Nome do documento: ");
    string doc = Console.ReadLine();
    queue.Enqueue(doc);
    Console.WriteLine("Documento na fila.");
}

void PrintNext()
{
    if (queue.Count > 0)
    {
        string imp = queue.Dequeue();
        Console.WriteLine($"Imprimeindo: {imp}");

    }
    else Console.WriteLine("Fila vazia.");
}