namespace DataGateOpenVpnManager.Models;

/// <summary>The client certificate (pki/issued/&lt;CN&gt;.crt) does not exist, so easy-rsa has nothing to revoke.</summary>
public sealed class CertificateNotFoundException(string commonName, string path)
    : FileNotFoundException($"Certificate file not found: {path}", path)
{
    public const string ErrorPrefix = "CERTIFICATE_NOT_FOUND";

    public string CommonName { get; } = commonName;
}
