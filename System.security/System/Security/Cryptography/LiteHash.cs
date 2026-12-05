using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal readonly struct LiteHash : ILiteHash, IDisposable
{
	private readonly SafeBCryptHashHandle _hashHandle;

	private readonly int _hashSizeInBytes;

	public int HashSizeInBytes => _hashSizeInBytes;

	internal LiteHash(string algorithm)
	{
		Interop.BCrypt.BCryptOpenAlgorithmProviderFlags flags = Interop.BCrypt.BCryptOpenAlgorithmProviderFlags.None;
		Interop.BCrypt.NTSTATUS nTSTATUS = Interop.BCrypt.BCryptCreateHash(Interop.BCrypt.BCryptAlgorithmCache.GetCachedBCryptAlgorithmHandle(algorithm, flags, out _hashSizeInBytes), out var phHash, IntPtr.Zero, 0, ReadOnlySpan<byte>.Empty, 0, Interop.BCrypt.BCryptCreateHashFlags.None);
		if (nTSTATUS != Interop.BCrypt.NTSTATUS.STATUS_SUCCESS)
		{
			phHash.Dispose();
			throw Interop.BCrypt.CreateCryptographicException(nTSTATUS);
		}
		_hashHandle = phHash;
	}

	public void Append(ReadOnlySpan<byte> data)
	{
		if (!data.IsEmpty)
		{
			Interop.BCrypt.NTSTATUS nTSTATUS = Interop.BCrypt.BCryptHashData(_hashHandle, data, data.Length, 0);
			if (nTSTATUS != Interop.BCrypt.NTSTATUS.STATUS_SUCCESS)
			{
				throw Interop.BCrypt.CreateCryptographicException(nTSTATUS);
			}
		}
	}

	public int Finalize(Span<byte> destination)
	{
		Interop.BCrypt.NTSTATUS nTSTATUS = Interop.BCrypt.BCryptFinishHash(_hashHandle, destination, _hashSizeInBytes, 0);
		if (nTSTATUS != Interop.BCrypt.NTSTATUS.STATUS_SUCCESS)
		{
			throw Interop.BCrypt.CreateCryptographicException(nTSTATUS);
		}
		return _hashSizeInBytes;
	}

	public void Dispose()
	{
		_hashHandle.Dispose();
	}
}
