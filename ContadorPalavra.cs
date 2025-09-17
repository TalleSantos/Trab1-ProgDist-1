using System;
using System.Threading;
using System.Threading.Tasks;

public class ContadorPalavras
{

    public void ContarPalavras()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Palavra: {i}");
            Thread.Sleep(1000);
        }
    }

    public async Task ContarPalavrasAsync()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Palavra: {i}");
            await Task.Delay(1000);
        }
    }
}