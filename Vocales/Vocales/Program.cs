

class Vocales {

    public int Contador(string frase) {
        
        int contador=0;
        string vocales = "aeiou";
        foreach (char i in frase)
        {
            if(vocales.Contains(i)) {
                contador++;
            }
        }
        return contador;
    }

    public void Solicitud() {
        Console.WriteLine("Ingrese una frase");
        string entrada = Console.ReadLine();

        if (string.IsNullOrEmpty(entrada))
        {

            Console.WriteLine("ingrese una frase valida");
            Solicitud();
        }
        else
        {
            string frase = entrada.ToLower();
            Vocales vocales = new Vocales();
            int contador = vocales.Contador(frase);
            Console.WriteLine($"La frase \"{entrada}\" tiene {contador} vocales");
        }


    }

    static void Main(string[] args)
    {
        Vocales vocales = new Vocales();
        vocales.Solicitud();

        Console.ReadKey();
    }
}
