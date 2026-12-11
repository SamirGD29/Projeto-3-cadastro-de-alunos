using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var alunos = new List<Aluno>();

        int opcao;

        do
        {
            Console.WriteLine("\n=== CADASTRO DE ALUNOS ===");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1:
                    Console.Write("Nome do aluno: ");
                    string nome = Console.ReadLine() ?? "";

                    Console.Write("Nota 1: ");
                    double nota1 = LerNota();

                    Console.Write("Nota 2: ");
                    double nota2 = LerNota();

                    Console.Write("Nota 3: ");
                    double nota3 = LerNota();

                    Aluno novoAluno = new Aluno
                    {
                        Nome = nome,
                        Nota1 = nota1,
                        Nota2 = nota2,
                        Nota3 = nota3
                    };

                    alunos.Add(novoAluno);

                    Console.WriteLine("Aluno cadastrado com sucesso!");
                    break;

                case 2:
                    if (alunos.Count == 0)
                    {
                        Console.WriteLine("Nenhum aluno cadastrado.");
                    }
                    else
                    {
                        foreach (Aluno aluno in alunos)
                        {
                            Console.WriteLine(
                                $"{aluno.Nome} | Média: {aluno.Media():F1} | {aluno.Situacao()}"
                            );
                        }
                    }
                    break;

                case 0:
                    Console.WriteLine("Encerrando programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }

    static double LerNota()
    {
        double nota;

        while (!double.TryParse(Console.ReadLine(), out nota))
        {
            Console.Write("Digite uma nota válida: ");
        }

        return nota;
    }
}

class Aluno
{
    public string Nome { get; set; }
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }
    public double Nota3 { get; set; }

    public double Media()
    {
        return (Nota1 + Nota2 + Nota3) / 3;
    }

    public string Situacao()
    {
        double media = Media();

        if (media >= 7)
        {
            return "Aprovado";
        }
        else if (media >= 5)
        {
            return "Recuperação";
        }
        else
        {
            return "Reprovado";
        }
    }
}
