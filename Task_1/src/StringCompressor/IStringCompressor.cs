namespace CSharpDeveloperTest.Task_1.StringCompressor;

public interface IStringCompressor
{
    string Compress(string input);
    string Decompress(string input);
}