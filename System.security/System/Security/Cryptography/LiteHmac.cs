using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal readonly struct LiteHmac : ILiteHash, IDisposable
{
	private readonly SafeHmacCtxHandle _ctx;

	private readonly int _hashSizeInBytes;

	public int HashSizeInBytes => _hashSizeInBytes;

	internal LiteHmac(nint algorithm, ReadOnlySpan<byte> key)
	{
		_hashSizeInBytes = Interop.Crypto.EvpMdSize(algorithm);
		if (_hashSizeInBytes <= 0 || _hashSizeInBytes > Interop.Crypto.EVP_MAX_MD_SIZE)
		{
			throw new CryptographicException();
		}
		_ctx = Interop.Crypto.HmacCreate(ref MemoryMarshal.GetReference(key), key.Length, algorithm);
		Interop.Crypto.CheckValidOpenSslHandle(_ctx);
	}

	private LiteHmac(SafeHmacCtxHandle ctx, int hashSizeInBytes)
	{
		_ctx = ctx;
		_hashSizeInBytes = hashSizeInBytes;
	}

	public void Append(ReadOnlySpan<byte> data)
	{
		if (!data.IsEmpty)
		{
			Check(Interop.Crypto.HmacUpdate(_ctx, data, data.Length));
		}
	}

	public int Current(Span<byte> destination)
	{
		int len = destination.Length;
		Check(Interop.Crypto.HmacCurrent(_ctx, ref MemoryMarshal.GetReference(destination), ref len));
		return _hashSizeInBytes;
	}

	public int Finalize(Span<byte> destination)
	{
		int len = destination.Length;
		Check(Interop.Crypto.HmacFinal(_ctx, ref MemoryMarshal.GetReference(destination), ref len));
		return _hashSizeInBytes;
	}

	public void Reset()
	{
		Check(Interop.Crypto.HmacReset(_ctx));
	}

	public LiteHmac Clone()
	{
		SafeHmacCtxHandle safeHmacCtxHandle = Interop.Crypto.HmacCopy(_ctx);
		Interop.Crypto.CheckValidOpenSslHandle(safeHmacCtxHandle);
		return new LiteHmac(safeHmacCtxHandle, _hashSizeInBytes);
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
