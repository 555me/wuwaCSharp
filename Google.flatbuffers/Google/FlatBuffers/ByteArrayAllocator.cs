using System;

namespace Google.FlatBuffers;

public sealed class ByteArrayAllocator : ByteBufferAllocator
{
	private byte[] _buffer;

	public override Span<byte> Span => _buffer;

	public override ReadOnlySpan<byte> ReadOnlySpan => _buffer;

	public override Memory<byte> Memory => _buffer;

	public override ReadOnlyMemory<byte> ReadOnlyMemory => _buffer;

	public ByteArrayAllocator(byte[] buffer)
	{
		_buffer = buffer;
		InitBuffer();
	}

	public override void GrowFront(int newSize)
	{
		if ((Length & 0xC0000000u) != 0L)
		{
			throw new Exception("ByteBuffer: cannot grow buffer beyond 2 gigabytes.");
		}
		if (newSize < Length)
		{
			throw new Exception("ByteBuffer: cannot truncate buffer.");
		}
		byte[] array = new byte[newSize];
		Buffer.BlockCopy(_buffer, 0, array, newSize - Length, Length);
		_buffer = array;
		InitBuffer();
	}

	private void InitBuffer()
	{
		Length = _buffer.Length;
	}
}
