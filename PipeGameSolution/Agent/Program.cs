using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string agentName = args.Length > 0 ? args[0] : "Unknown";

        using var pipe =
            new NamedPipeClientStream(
                ".",
                "GamePipe",
                PipeDirection.InOut);

        Console.WriteLine($"Agent {agentName} connecting...");

        await pipe.ConnectAsync();

        using var reader = new StreamReader(pipe);
        using var writer = new StreamWriter(pipe)
        {
            AutoFlush = true
        };

        // Receive random number from Master
        string numberText = await reader.ReadLineAsync();

        int target = int.Parse(numberText);

        Console.WriteLine($"Agent {agentName} received number.");

        Random random = new Random();

        int attempts = 0;

        while (true)
        {
            attempts++;

            int guess = random.Next(1, 1001);

            if (guess == target)
            {
                string message =
                    $"Agent {agentName} guessed the number {target} in {attempts} attempts.";

                await writer.WriteLineAsync(message);

                Console.WriteLine(message);

                break;
            }
        }
    }
}
