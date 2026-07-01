using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        SistemaDeTarefas();

        Console.WriteLine("\nPressione ENTER para iniciar o cadastro de alunos...");
        Console.ReadLine();

        CadastroDeAlunos();
    }

    static void SistemaDeTarefas()
    {
        List<string> tarefas = new List<string>();

        Console.WriteLine("=== SISTEMA DE TAREFAS ===\n");

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Digite a {i}ª tarefa: ");
            string tarefa = Console.ReadLine() ?? "";

            tarefas.Add(tarefa);
        }

        Console.WriteLine("\n=== SUAS TAREFAS ===");

        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {tarefas[i]}");
        }

        Console.WriteLine($"\nTotal de tarefas cadastradas: {tarefas.Count}");

        Console.Write("\nDigite o número da tarefa que deseja remover: ");

        bool numeroValido =
            int.TryParse(Console.ReadLine(), out int numeroTarefa);

        if (numeroValido &&
            numeroTarefa >= 1 &&
            numeroTarefa <= tarefas.Count)
        {
            string tarefaRemovida = tarefas[numeroTarefa - 1];

            tarefas.RemoveAt(numeroTarefa - 1);

            Console.WriteLine(
                $"\nA tarefa \"{tarefaRemovida}\" foi removida."
            );
        }
        else
        {
            Console.WriteLine("\nNúmero de tarefa inválido.");
        }

        Console.WriteLine("\n=== LISTA ATUALIZADA ===");

        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {tarefas[i]}");
        }

        Console.WriteLine(
            $"\nTotal de tarefas restantes: {tarefas.Count}"
        );
    }

    static void CadastroDeAlunos()
    {
        List<string> alunos = new List<string>();

        Console.WriteLine("\n=== CADASTRO DE ALUNOS ===\n");

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Digite o nome do {i}º aluno: ");
            string nome = Console.ReadLine() ?? "";

            alunos.Add(nome);
        }

        Console.WriteLine("\n=== ALUNOS CADASTRADOS ===");

        for (int i = 0; i < alunos.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {alunos[i]}");
        }

        Console.WriteLine(
            $"\nTotal de alunos cadastrados: {alunos.Count}"
        );

        Console.Write(
            "\nDigite o número do aluno que deseja alterar: "
        );

        bool numeroAlteracaoValido =
            int.TryParse(Console.ReadLine(), out int numeroAlteracao);

        if (numeroAlteracaoValido &&
            numeroAlteracao >= 1 &&
            numeroAlteracao <= alunos.Count)
        {
            Console.Write("Digite o novo nome do aluno: ");
            string novoNome = Console.ReadLine() ?? "";

            alunos[numeroAlteracao - 1] = novoNome;

            Console.WriteLine("\nNome alterado com sucesso.");
        }
        else
        {
            Console.WriteLine("\nNúmero de aluno inválido.");
        }

        Console.WriteLine("\n=== LISTA APÓS A ALTERAÇÃO ===");

        for (int i = 0; i < alunos.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {alunos[i]}");
        }

        Console.Write(
            "\nDigite o número do aluno que deseja remover: "
        );

        bool numeroRemocaoValido =
            int.TryParse(Console.ReadLine(), out int numeroRemocao);

        if (numeroRemocaoValido &&
            numeroRemocao >= 1 &&
            numeroRemocao <= alunos.Count)
        {
            string alunoRemovido = alunos[numeroRemocao - 1];

            alunos.RemoveAt(numeroRemocao - 1);

            Console.WriteLine(
                $"\nO aluno \"{alunoRemovido}\" foi removido."
            );
        }
        else
        {
            Console.WriteLine("\nNúmero de aluno inválido.");
        }

        Console.WriteLine("\n=== LISTA FINAL ATUALIZADA ===");

        for (int i = 0; i < alunos.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {alunos[i]}");
        }

        Console.WriteLine($"\nTotal final de alunos: {alunos.Count}");
    }
}