using System;

namespace Google.FlatBuffers;

public abstract class ByteBufferAllocator
{
	public abstract Span<byte> Span { get; }

	public abstract ReadOnlySpan<byte> ReadOnlySpan { get; }

	public abstract Memory<byte> Memory { get; }

	public abstract ReadOnlyMemory<byte> ReadOnlyMemory { get; }

	public int Length { get; protected set; }

	public abstract void GrowFront(int newSize);
}
