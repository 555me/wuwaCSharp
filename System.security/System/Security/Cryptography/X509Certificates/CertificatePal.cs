using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography.X509Certificates;

internal static class CertificatePal
{
	internal static ICertificatePal FromHandle(nint handle)
	{
		return AndroidCertificatePal.FromHandle(handle);
	}

	internal static ICertificatePal FromOtherCert(X509Certificate copyFrom)
	{
		return AndroidCertificatePal.FromOtherCert(copyFrom);
	}

	internal static ICertificatePal FromBlob(ReadOnlySpan<byte> rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
	{
		return AndroidCertificatePal.FromBlob(rawData, password, keyStorageFlags);
	}

	internal static ICertificatePal FromFile(string fileName, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags)
	{
		return AndroidCertificatePal.FromFile(fileName, password, keyStorageFlags);
	}
}
