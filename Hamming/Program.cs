using Hamming;

// Solicita al usuario que introduzca un texto.
Console.WriteLine("Introduce un texto: ");
string inputText = Console.ReadLine() ?? "";

// Convierte el texto de entrada a un arreglo de bytes.
byte[] rawBytes = Processing.StringToBinary(inputText);

Console.WriteLine("\nIniciando codificación y posterior decodificación...");

// Itera sobre cada byte del texto para codificarlo y luego decodificarlo.
foreach (byte b in rawBytes)
{
    // Convierte el byte original a su representación binaria de 8 bits.
    string binaryOriginal = Convert.ToString(b, 2).PadLeft(8, '0');
    
    // Codifica el byte usando el código Hamming.
    string hammingCode = Processing.HammingEncoding(b);
    
    // Muestra el caracter original, su binario y el código Hamming resultante.
    Console.WriteLine($"\n----------------------------------------------------");
    Console.WriteLine($"Codificando caracter: '{(char)b}' (Binario: {binaryOriginal})");
    Console.WriteLine($"Código Hamming generado: {hammingCode}");
    
    // Pide al usuario que reintroduzca el código para simular una transmisión.
    Console.WriteLine("Introduce el código Hamming de 12 bits recibido (puedes introducir un error):");
    string receivedCode = Console.ReadLine() ?? "";

    // Valida que la entrada no esté vacía.
    if (string.IsNullOrEmpty(receivedCode))
    {
        Processing.ImprimirError("La entrada no puede estar vacía.");
        continue;
    }

    // Llama al método de decodificación y corrección.
    string result = Processing.HammingDecodeAndCorrect(receivedCode);
    
    // Muestra el resultado final.
    Console.WriteLine(result);
    Console.WriteLine($"----------------------------------------------------");
}

Console.WriteLine("\nProceso terminado.");
