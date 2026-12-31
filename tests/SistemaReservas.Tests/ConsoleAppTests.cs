using System.Diagnostics;
using SistemaReservas.UI;

namespace SistemaReservas.Tests;

/// <summary>Roda o programa de verdade, digitando pela entrada padrão.</summary>
public class ConsoleAppTests
{
    [Fact]
    public void NewEmployeeCanLogInAfterSwitchingUser()
    {
        string output = Run(
            "admin", "admin123",
            "5", "2", "maria", "Maria Souza", "segredo1", "1", "0", // cadastra a professora
            "6", // troca de usuário
            "maria", "segredo1",
            "1", "1", // reserva a primeira sala
            "4", // minhas reservas
            "0");

        Assert.Contains("Bem-vindo(a), Maria Souza!", output);
        Assert.Contains("Suas reservas ativas:", output);
        Assert.Contains("Até logo!", output);
    }

    private static string Run(params string[] lines)
    {
        var start = new ProcessStartInfo("dotnet", $"\"{typeof(ConsoleApp).Assembly.Location}\"")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8
        };

        using Process process = Process.Start(start)!;
        foreach (string line in lines)
        {
            process.StandardInput.WriteLine(line);
        }

        process.StandardInput.Close();
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        return output;
    }
}
