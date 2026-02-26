namespace Hamming;


public static class Processing
{
    public static byte[] StringToBinary(string input)
    {
        byte[] bytes = new byte[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            bytes[i] = (byte)input[i]; 
        }
        return bytes;
    }
    
    //Codificación hamming 12,8
    public static string HammingEncoding(byte byteData)
    {
        //12 bits
        int[] h = new int[12];
        
        //Donde sí se puede escribir (3, 5, 6, 7, 9, 10, 11)
        int[] dataPositions = { 2, 4, 5, 6, 8, 9, 10, 11 };
        
        //1, 2, 4, 8 N^2
        //recorremos los 8 bits
        for (int i = 0; i < 8; i++)
        {
            //el operador >> corre el byte i, supongamos empieza e el indice 0
            /*               
                data >> 0   = 10110010
                                     ^    
                            & 00000001
                -------------
                01010101
                0
                
                
                bit = 0
                data >> 0   = 10110010
                                     ^
                data >> 1   = 01011001
                                     ^
                data >> 2   = 00101100
                                     ^
                data >> 3   = 00010110
             */
            int bit = (byteData >> i) & 1;
            //ya aquí, el entero lo guardamos en el arreglo h que declaramos al inicio
            
            h[dataPositions[i]] = bit;
        }
        
        //ahora toca sacar p1, p2, p3 y p4
        /*
         *
         *
         X_X_X_X_X_X_X_X_
         _XX__xx__xx__xx__
         ___xxxx____xxxx____
         _______XXXXXXXX
         *
         * 
         */
        //p1
        //Calculamos la paridad para la posición 1 (indices: 2, 4, 6, 8, 10)
        h[0] = h[2] ^ h[4] ^ h[6] ^ h[8] ^ h[10];
        
        //p2
        //Calculamos la paridad para la posición 2 (indices: 2, 5, 6, 9, 10)
        h[1] = h[2] ^ h[5] ^ h[6] ^ h[9] ^ h[10];
        
        //p4
        //Calculamos la paridad para la posición 4 (indices: 4, 5, 6, 11)
        h[3] = h[4] ^ h[5] ^ h[6] ^ h[11];
        
        //p8
        //Calculamos la paridad para la posición 8 (indices: 8, 9, 10, 11)
        h[7] = h[8] ^ h[9] ^ h[10] ^ h[11];
        
        //Variable para guardar el resultado
        string result = "";
        
        //Recorremos el arreglo h para formar la cadena
        for (int i = 0; i < h.Length; i++)
        {
            result += h[i];
        }
        
        return result;
    }
    

    public static void ImprimirError(string error) 
    {
        Console.WriteLine($"Error: {error}");
        Console.ResetColor();
    }
}