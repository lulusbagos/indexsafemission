public static class StreamExtensions
{
    public static byte[] ReadFully(this Stream input)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        using (var memoryStream = new MemoryStream())
        {
            input.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }
    }
}
