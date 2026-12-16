namespace ReaderProTools;

public static class SignatureVault
{
    public const string DigestAlgorithm = "SHA-256";

    public static bool HasValidThumbprint(string? thumbprint) =>
        !string.IsNullOrWhiteSpace(thumbprint) && thumbprint.Length is 40 or 64;
}
