using System.Data;
using System.Runtime.InteropServices.ComTypes;

Console.Write("digite as horas trabalhadas no mês");
double HT = 
    Convert.ToDouble(Console.ReadLine());

Console.Write("digite o valor das horas trabalhadas");
double VH =
    Convert.ToDouble(Console.ReadLine());

Console.Write("digite o percentual de desconto");
double PD =
    Convert.ToDouble(Console.ReadLine());

double SB = HT + VH;
double TD = (PD / 100) * SB;
double SL = SB - TD;


Console.WriteLine($"Horas trabalhadas: {HT}");
Console.WriteLine($"Salario Bruto: R$ {SB:F2}");
Console.WriteLine($"Desconto: R$ {TD:F2}");
Console.WriteLine($"Salario Liquido: R$ {SL:F2}");
