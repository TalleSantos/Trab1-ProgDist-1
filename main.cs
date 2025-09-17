using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    public async static Task Main(string[] args)
    {
        ContadorNumeros contadorNumero = new ContadorNumeros();
        ContadorPalavras contadorPalavra = new ContadorPalavras();

        Console.WriteLine("Contagem Sincrona iniciada");
        contadorNumero.ContarNumeros();
        contadorPalavra.ContarPalavras();

        Console.WriteLine("Contagem Assincrona iniciada");

        var cntNumeroAsync = contadorNumero.ContarNumerosAsync();
        var cntPalavraAsync = contadorPalavra.ContarPalavrasAsync();

        await Task.WhenAll(cntNumeroAsync, cntPalavraAsync);
        Console.WriteLine("Contagem Assincrona finalizada");
    }
}