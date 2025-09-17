using System;
using System.Threading;
using System.Threading.Tasks;

public class ContadorNumeros
{
    // Variável para garantir que a pausa aconteça só uma vez.
    private bool pausaFeita = false;

    // Método síncrono original, não precisa de alteração.
    public void ContarNumeros()
    {
        for (int i = 0; i < 30; i++)
        {
            Console.WriteLine($"Numero: {i}");
            Thread.Sleep(1000);
        }
    }

    // Método assíncrono com a lógica da atividade.
    public async Task ContarNumerosAsync()
    {
        for (int i = 0; i < 30; i++)
        {
            // Verifica se o contador atingiu 5 e se a pausa ainda não foi feita.
            if (i == 5 && !pausaFeita)
            {
                // Chama e espera o processo intermediário terminar.
                await ProcessoIntermediario();

                // Atualiza a variável de controle para não pausar novamente.
                pausaFeita = true;
            }

            Console.WriteLine($"Numero: {i}");
            await Task.Delay(1000);
        }
    }

    // Processo que simula uma tarefa externa de 8 segundos.
    public async Task ProcessoIntermediario()
    {
        Console.WriteLine("\n--- PAUSA: Iniciando processo intermediário... ---");

        // Aguarda 8000ms (8 segundos) sem bloquear o programa.
        await Task.Delay(8000);

        Console.WriteLine("--- PROCESSO INTERMEDIÁRIO FINALIZADO ---\n");
    }
}