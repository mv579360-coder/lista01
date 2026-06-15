Console.WriteLine("digite o  valor para o limite inferior:");
int inf = int.Parse(Console.ReadLine());


Console.WriteLine("digite o  valor para o limite superior:");
int valor = int.Parse(Console.ReadLine());
int acm = 0;

    
        acm = valor + inf;
        inf++;
    
    Console.WriteLine($"valor acumulado: {acm}");

