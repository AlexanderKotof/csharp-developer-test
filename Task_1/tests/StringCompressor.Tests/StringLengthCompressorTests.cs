namespace CSharpDeveloperTest.Task_1.StringCompressor.Tests;

public class StringLengthCompressorTests
{
    private readonly IStringCompressor _compressor = new StringLengthCompressor();

    [Theory]
    [InlineData("aaabbcccdde", "a3b2c3d2e")]
    [InlineData("a", "a")]
    [InlineData("abcde", "abcde")]
    [InlineData("aaaaaaaaaa", "a10")]
    [InlineData("aabb", "a2b2")]
    public void Compress_ValidInput_ReturnsCorrectString(string input, string expected)
    {
        string result = _compressor.Compress(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("a3b2c3d2e", "aaabbcccdde")]
    [InlineData("a", "a")]
    [InlineData("a10", "aaaaaaaaaa")]
    [InlineData("a2b2", "aabb")]
    public void Decompress_ValidInput_ReturnsCorrectString(string input, string expected)
    {
        string result = _compressor.Decompress(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("aaabbcccdde")]
    [InlineData("a")]
    [InlineData("abcde")]
    public void CompressAndDecompress_RoundTrip_ReturnsOriginalString(string original)
    {
        string compressed = _compressor.Compress(original);
        string decompressed = _compressor.Decompress(compressed);
        Assert.Equal(original, decompressed);
    }

    [Fact]
    public void Compress_InvalidInput_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() => _compressor.Compress(null!));
        Assert.Throws<ArgumentException>(() => _compressor.Compress(""));
        Assert.Throws<ArgumentException>(() => _compressor.Compress("aaA")); // Uppercase
        Assert.Throws<ArgumentException>(() => _compressor.Compress("привет")); // Cyrillic
        Assert.Throws<ArgumentException>(() => _compressor.Compress("a1b2")); // Digits in input
    }

    [Fact]
    public void Decompress_InvalidInput_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() => _compressor.Decompress(null!));
        Assert.Throws<ArgumentException>(() => _compressor.Decompress(""));
        Assert.Throws<ArgumentException>(() => _compressor.Decompress("3a")); // Starts with digit
        Assert.Throws<ArgumentException>(() => _compressor.Decompress("привет")); // Cyrillic
        Assert.Throws<ArgumentException>(() => _compressor.Decompress("a-3")); // Invalid char
    }
}
