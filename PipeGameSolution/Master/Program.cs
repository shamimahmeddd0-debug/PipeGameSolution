using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        int agentCount = 2;

        if (args.Length > 0)
        {
            int.TryParse(args[0], out agentCount);
        }

        int targetNumber = new Random().Next(1, 1001);

        Console.WriteLine($"Target Number = {targetNumber}");

        List<Task> tasks = new List<Task>();

        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 1; i <= agentCount; i++)
        {
            int agentId = i;

            tasks.Add(HandleAgent(agentId, targetNumber));
        }

        await Task.WhenAll(tasks);

        stopwatch.Stop();

        Console.WriteLine($"Finished in {stopwatch.ElapsedMilliseconds} ms");
    }

    static async Task HandleAgent(int agentId, int target)
    {
        string pipeName = $"GamePipe{agentId}";

        using var server =
            new NamedPipeServerStream(
                "GamePipe",
                PipeDirection.InOut,
                NamedPipeServerStream.MaxAllowedServerInstances,
                PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous);

        string agentPath =
           @"..\..\..\..\Agent\bin\Debug\net10.0\Agent.exe";

        Process process = new Process();

        process.StartInfo.FileName = agentPath;
        process.StartInfo.Arguments = $"Agent{agentId}";
        process.StartInfo.UseShellExecute = false;

        process.Start();

        // OPTIONAL CPU CORE ASSIGNMENT
        try
        {
            process.ProcessorAffinity = (IntPtr)(1 << (agentId - 1));
        }
        catch
        {
            Console.WriteLine("Could not assign CPU core.");
        }

        Console.WriteLine($"Waiting for Agent {agentId}...");

        await server.WaitForConnectionAsync();

        using var reader = new StreamReader(server);
        using var writer = new StreamWriter(server)
        {
            AutoFlush = true
        };

        // Send random number
        await writer.WriteLineAsync(target.ToString());

        // Wait for result
        string result = await reader.ReadLineAsync();

        Console.WriteLine(result);

        Console.WriteLine($"Winner: Agent{agentId}");
    }
}
