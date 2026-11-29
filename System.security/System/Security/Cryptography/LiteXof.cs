using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal readonly struct LiteXof : ILiteHash, IDisposable
{
	private readonly SafeEvpMdCtxHandle _ctx;

	private readonly nint _algorithm;

	public int HashSizeInBytes
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal LiteXof(nint algorithm)
	{
		_algorithm = algorithm;
		_ctx = Interop.Crypto.EvpMdCtxCreate(algorithm);
		Interop.Crypto.CheckValidOpenSslHandle(_ctx);
	}

	private LiteXof(SafeEvpMdCtxHandle ctx, nint algorithm)
	{
		_ctx = ctx;
		_algorithm = algorithm;
	}

	public void Append(ReadOnlySpan<byte> data)
	{
		if (!data.IsEmpty)
		{
			Check(Interop.Crypto.EvpDigestUpdate(_ctx, data, data.Length));
		}
	}

	public void Reset()
	{
		Check(Interop.Crypto.EvpDigestReset(_ctx, _algorithm));
	}

	public int Finalize(Span<byte> destination)
	{
		Check(Interop.Crypto.EvpDigestFinalXOF(_ctx, destination));
		return destination.Length;
	}

	public void Current(Span<byte> destination)
	{
		Check(Interop.Crypto.EvpDigestCurrentXOF(_ctx, destination));
	}

	public LiteXof Clone()
	{
		SafeEvpMdCtxHandle safeEvpMdCtxHandle = Interop.Crypto.EvpMdCtxCopyEx(_ctx);
		Interop.Crypto.CheckValidOpenSslHandle(safeEvpMdCtxHandle);
		return new LiteXof(safeEvpMdCtxHandle, _algorithm);
	}

	public void Read(Span<byte> destination)
	{
		Check(Interop.Crypto.EvpDigestSqueeze(_ctx, destination));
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
