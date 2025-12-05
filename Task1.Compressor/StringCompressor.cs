using System.Text;

namespace Task1.Compressor;

public class StringCompressor
{
    /// <summary>
    /// Сжимает строку, используя Run-Length Encoding
    /// Если символ встречается один раз, число не указывается
    /// </summary>
    /// <param name="input">Исходная строка</param>
    /// <returns>Сжатая строка</returns>
    public static string Compress(string input)
    {
        if (string.IsNullOrEmpty(input) && string.IsNullOrWhiteSpace(input))
        {
            return input;
        }

        var compressed = new StringBuilder();
        int n = input.Length;
        int i = 0;

        while (i < n)
        {
            char current = input[i];
            int count = 0;
            
            while (i < n && input[i] == current)
            {
                count++;
                i++;
            }
            
            compressed.Append(current);
            
            if (count > 1)
            {
                compressed.Append(count);
            }
        }

        return compressed.ToString();
    }
    
    /// <summary>
    /// Восстанавливает исходную строку по сжатой
    /// </summary>
    /// <param name="compressed">Сжатая строка</param>
    /// <returns>Исходная строка</returns>
    public static string Decompress(string compressed)
    {
        if (string.IsNullOrEmpty(compressed) && string.IsNullOrWhiteSpace(compressed))
        {
            return compressed;
        }

        var decompressed = new StringBuilder();
        
        for (int i = 0; i < compressed.Length; i++)
        {
            char currentSymbol = compressed[i];
            
            decompressed.Append(currentSymbol);
            
            int count = 0;
            int j = i + 1;
            
            while (j < compressed.Length && char.IsDigit(compressed[j]))
            {
                count = count * 10 + (compressed[j] - '0');
                j++;
            }
            
            if (count > 1) 
            {
                for (int k = 0; k < count - 1; k++)
                {
                    decompressed.Append(currentSymbol);
                }
                i = j - 1; 
            }
        }
        return decompressed.ToString();
    }
    
}