namespace Hamming;

public static class Processing
{
    // Convierte una cadena de texto a un arreglo de bytes.
    public static byte[] StringToBinary(string input)
    {
        byte[] bytes = new byte[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            bytes[i] = (byte)input[i];
        }
        return bytes;
    }

    // Codifica un byte de datos usando el código Hamming (12,8).
    public static string HammingEncoding(byte byteData)
    {
        int[] h = new int[12];
        int[] dataPositions = { 2, 4, 5, 6, 8, 9, 10, 11 };

        // Coloca los 8 bits de datos en sus posiciones correspondientes en el arreglo de 12 bits.
        for (int i = 0; i < 8; i++)
        {
            h[dataPositions[i]] = (byteData >> i) & 1;
        }

        // Calcula los bits de paridad.
        h[0] = h[2] ^ h[4] ^ h[6] ^ h[8] ^ h[10]; // p1
        h[1] = h[2] ^ h[5] ^ h[6] ^ h[9] ^ h[10]; // p2
        h[3] = h[4] ^ h[5] ^ h[6] ^ h[11];      // p4
        h[7] = h[8] ^ h[9] ^ h[10] ^ h[11];     // p8

        // Construye la cadena de resultado.
        string result = "";
        for (int i = 0; i < h.Length; i++)
        {
            result += h[i];
        }
        return result;
    }

    // Decodifica, detecta y corrige un error en una cadena Hamming de 12 bits.
    public static string HammingDecodeAndCorrect(string hammingCode)
    {
        if (hammingCode.Length != 12)
        {
            ImprimirError("La cadena de entrada debe tener 12 bits.");
            return "Error";
        }

        int[] h = new int[12];
        for (int i = 0; i < 12; i++)
        {
            h[i] = hammingCode[i] - '0';
        }

        // Recalcula los bits de paridad para la comprobación.
        int p1 = h[0] ^ h[2] ^ h[4] ^ h[6] ^ h[8] ^ h[10];
        int p2 = h[1] ^ h[2] ^ h[5] ^ h[6] ^ h[9] ^ h[10];
        int p4 = h[3] ^ h[4] ^ h[5] ^ h[6] ^ h[11];
        int p8 = h[7] ^ h[8] ^ h[9] ^ h[10] ^ h[11];

        // Calcula la posición del error.
        int errorPosition = p1 * 1 + p2 * 2 + p4 * 4 + p8 * 8;

        if (errorPosition != 0)
        {
            Console.WriteLine($"\nSe detectó un error en la posición: {errorPosition}");
            // Corrige el bit erróneo (0 a 1 o 1 a 0).
            h[errorPosition - 1] = 1 - h[errorPosition - 1];
            
            string correctedCode = "";
            for (int i = 0; i < h.Length; i++)
            {
                correctedCode += h[i];
            }
            Console.WriteLine($"Código corregido: {correctedCode}");
        }
        else
        {
            Console.WriteLine("\nNo se detectaron errores.");
        }

        // Extrae los 8 bits de datos originales.
        int[] dataPositions = { 2, 4, 5, 6, 8, 9, 10, 11 };
        byte originalByte = 0;
        for (int i = 0; i < 8; i++)
        {
            if (h[dataPositions[i]] == 1)
            {
                originalByte |= (byte)(1 << i);
            }
        }

        return $"El caracter original es: '{(char)originalByte}'";
    }

    // Imprime un mensaje de error en la consola.
    public static void ImprimirError(string error)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {error}");
        Console.ResetColor();
    }
}
