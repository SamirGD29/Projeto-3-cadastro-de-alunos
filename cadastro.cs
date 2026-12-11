
using System;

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
