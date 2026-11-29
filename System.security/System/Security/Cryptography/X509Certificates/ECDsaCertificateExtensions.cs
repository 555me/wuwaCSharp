using Internal.Cryptography;

namespace System.Security.Cryptography.X509Certificates;

public static class ECDsaCertificateExtensions
{
	public static ECDsa? GetECDsaPublicKey(this X509Certificate2 certificate)
	{
		return certificate.GetPublicKey<ECDsa>(HasECDsaKeyUsage);
	}

	public static ECDsa? GetECDsaPrivateKey(this X509Certificate2 certificate)
	{
		return certificate.GetPrivateKey<ECDsa>(HasECDsaKeyUsage);
	}

	public static X509Certificate2 CopyWithPrivateKey(this X509Certificate2 certificate, ECDsa privateKey)
	{
		ArgumentNullException.ThrowIfNull(certificate, "certificate");
		ArgumentNullException.ThrowIfNull(privateKey, "privateKey");
		if (certificate.HasPrivateKey)
		{
			throw new InvalidOperationException(SR.Cryptography_Cert_AlreadyHasPrivateKey);
		}
		using (ECDsa eCDsa = certificate.GetECDsaPublicKey())
		{
			if (eCDsa == null)
			{
				throw new ArgumentException(SR.Cryptography_PrivateKey_WrongAlgorithm);
			}
			if (!Helpers.AreSamePublicECParameters(eCDsa.ExportParameters(includePrivateParameters: false), privateKey.ExportParameters(includePrivateParameters: false)))
			{
				throw new ArgumentException(SR.Cryptography_PrivateKey_DoesNotMatch, "privateKey");
			}
		}
		return new X509Certificate2(certificate.Pal.CopyWithPrivateKey(privateKey));
	}

	private static bool HasECDsaKeyUsage(X509Certificate2 certificate)
	{
		foreach (X509Extension extension in certificate.Extensions)
		{
			if (extension.Oid.Value == "2.5.29.15")
			{
				X509KeyUsageExtension x509KeyUsageExtension = (X509KeyUsageExtension)extension;
				if ((x509KeyUsageExtension.KeyUsages & X509KeyUsageFlags.KeyAgreement) == 0)
				{
					return true;
				}
				return (x509KeyUsageExtension.KeyUsages & (X509KeyUsageFlags.CrlSign | X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.NonRepudiation | X509KeyUsageFlags.DigitalSignature)) != 0;
			}
		}
		return true;
	}
}
