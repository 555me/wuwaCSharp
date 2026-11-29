using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal readonly struct LiteKmac : ILiteHash, IDisposable
{
	public int HashSizeInBytes
	{
		get
		{
			throw new UnreachableException();
		}
	}

	public void Append(ReadOnlySpan<byte> data)
	{
		throw new UnreachableException();
	}

	public int Finalize(Span<byte> destination)
	{
		throw new UnreachableException();
	}

	public int Current(Span<byte> destination)
	{
		throw new UnreachableException();
	}

	public void Reset()
	{
		throw new UnreachableException();
	}

	public LiteKmac Clone()
	{
		throw new UnreachableException();
	}

	public void Dispose()
	{
		throw new UnreachableException();
	}
}
