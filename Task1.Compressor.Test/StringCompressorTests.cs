namespace Task1.Compressor.Test;
using NUnit.Framework;

[TestFixture]
public class StringCompressorTests
{
    [SetUp]
    public void Setup()
    {
    }

    [TestCase("aaabbcccdde", "a3b2c3d2e", "Пример из задания")] 
    [TestCase("abcde", "abcde", "Нет повторов")] 
    [TestCase("aaaaa", "a5", "Один повторяющийся символ")]
    [TestCase("", "", "Пустая строка")]
    [TestCase("aazzzbb", "a2z3b2", "Разные последовательности")]
    public void Compress_ShouldReturnCorrectlyCompressedString(string input, string expected, string description)
    {
        Assert.That(StringCompressor.Compress(input), Is.EqualTo(expected), description);

    }
    [TestCase("a3b2c3d2e", "aaabbcccdde", "Decompress: Пример из задания")] 
    [TestCase("abcde", "abcde", "Decompress: Нет счетчиков")]
    [TestCase("a", "a", "Decompress: Один символ")]
    public void Decompress_ShouldReturnOriginalString(string input, string expected, string description)
    {
        Assert.That(StringCompressor.Decompress(input), Is.EqualTo(expected),  description);
    }
    
    [Test]
    public void Decompress_Of_Compressed_ShouldReturnOriginal()
    {
        string original = "aabbaaccc";
        string compressed = StringCompressor.Compress(original);
        string decompressed = StringCompressor.Decompress(compressed);
        
        Assert.That(decompressed, Is.EqualTo(original), "Проверка, что Decompress(Compress(S)) == S");

    }
}