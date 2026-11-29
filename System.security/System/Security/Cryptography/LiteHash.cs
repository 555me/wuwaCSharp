using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal readonly struct LiteHash : ILiteHash, IDisposable
{
	private readonly SafeEvpMdCtxHandle _ctx;

	private readonly nint _algorithm;

	private readonly int _hashSizeInBytes;

	public int HashSizeInBytes => _hashSizeInBytes;

	internal LiteHash(nint algorithm)
	{
		_algorithm = algorithm;
		_hashSizeInBytes = Interop.Crypto.EvpMdSize(algorithm);
		if (_hashSizeInBytes <= 0 || _hashSizeInBytes > Interop.Crypto.EVP_MAX_MD_SIZE)
		{
			throw new CryptographicException();
		}
		_ctx = Interop.Crypto.EvpMdCtxCreate(algorithm);
		Interop.Crypto.CheckValidOpenSslHandle(_ctx);
	}

	private LiteHash(SafeEvpMdCtxHandle ctx, nint algorithm, int hashSizeInBytes)
	{
		_ctx = ctx;
		_algorithm = algorithm;
		_hashSizeInBytes = hashSizeInBytes;
	}

	public void Append(ReadOnlySpan<byte> data)
	{
		if (!data.IsEmpty)
		{
			Check(Interop.Crypto.EvpDigestUpdate(_ctx, data, data.Length));
		}
	}

	public int Finalize(Span<byte> destination)
	{
		uint s = (uint)destination.Length;
		Check(Interop.Crypto.EvpDigestFinalEx(_ctx, ref MemoryMarshal.GetReference(destination), ref s));
		return _hashSizeInBytes;
	}

	public void Reset()
	{
		Check(Interop.Crypto.EvpDigestReset(_ctx, _algorithm));
	}

	public int Current(Span<byte> destination)
	{
		uint s = (uint)destination.Length;
		Check(Interop.Crypto.EvpDigestCurrent(_ctx, ref MemoryMarshal.GetReference(destination), ref s));
		return _hashSizeInBytes;
	}

	public LiteHash Clone()
	{
		SafeEvpMdCtxHandle safeEvpMdCtxHandle = Interop.Crypto.EvpMdCtxCopyEx(_ctx);
		Interop.Crypto.CheckValidOpenSslHandle(safeEvpMdCtxHandle);
		return new LiteHash(safeEvpMdCtxHandle, _algorithm, _hashSizeInBytes);
	}

	public void Dispose()
	{
		_ctx.Dispose();
	}

	private static void Check(int result)
	{
		if (result != 1)
		{
			throw Interop.Crypto.CreateOpenSslCryptographicException();
		}
	}
}
