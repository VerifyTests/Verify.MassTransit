static class ConverterHelpers
{
    public static void WriteHeaders(this VerifyJsonWriter writer, object context, Headers headers)
    {
        // MT-Activity-* headers carry tracing state (trace ids and baggage) that differs per run
        var filtered = headers
            .GetAll()
            .Where(_ => !_.Key.StartsWith("MT-Activity-", StringComparison.Ordinal))
            .ToList();
        if (filtered.Count > 0)
        {
            writer.WriteMember(context, filtered, "Headers");
        }
    }

    public static string? Suffix(this Uri? uri)
    {
        if (uri == null)
        {
            return null;
        }

        var path = uri.AbsolutePath;
        path = path.Replace("urn:message:", "");
        path = path.TrimStart('/');
        return path;
    }
}
