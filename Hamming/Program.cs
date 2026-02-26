using Hamming;

Console.WriteLine("Introduce un texto: ");
string inputText = Console.ReadLine() ?? "";

byte[] rawBytes = Processing.StringToBinary(inputText);

Console.WriteLine("\nIniciando codificación...");

//Recorremos cada byte del arreglo de bytes
foreach (byte b in rawBytes)
{
    //Obtenemos el código hamming para el byte actual
    string hammingCode = Processing.HammingEncoding(b);
    
    //Convertimos el byte a binario para mostrarlo
    string binaryOriginal = Convert.ToString(b, 2).PadLeft(8, '0');
    
    //Imprimimos el resultado: Original -> Codificado
    Console.WriteLine($"Original: {binaryOriginal} ('{(char)b}') -> Hamming: {hammingCode}");
}

Console.WriteLine("\nProceso terminado.");