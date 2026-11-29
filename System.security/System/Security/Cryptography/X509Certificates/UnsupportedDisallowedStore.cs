using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates;

internal sealed class UnsupportedDisallowedStore : IStorePal, IDisposable
{
	private readonly bool _readOnly;

	SafeHandle IStorePal.SafeHandle { get; }

	internal UnsupportedDisallowedStore(OpenFlags openFlags)
	{
		if ((openFlags & (OpenFlags.ReadWrite | OpenFlags.MaxAllowed)) == 0)
		{
			_readOnly = true;
		}
	}

	public void Dispose()
	{
	}

	public void CloneTo(X509Certificate2Collection collection)
	{
	}

	public void Add(ICertificatePal cert)
	{
		if (_readOnly)
		{
			throw new CryptographicException(SR.Cryptography_X509_StoreReadOnly);
		}
		throw new CryptographicException(SR.Cryptography_Unix_X509_NoDisallowedStore, new PlatformNotSupportedException(SR.Cryptography_Unix_X509_NoDisallowedStore));
	}

	public void Remove(ICertificatePal cert)
	{
	}
}
