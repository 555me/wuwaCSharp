using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Google.FlatBuffers;

public class ByteBuffer
{
	private ByteBufferAllocator _buffer;

	private int _pos;

	public int Position
	{
		get
		{
			return _pos;
		}
		set
		{
			_pos = value;
		}
	}

	public int Length => _buffer.Length;

	public ByteBuffer(ByteBufferAllocator allocator, int position)
	{
		_buffer = allocator;
		_pos = position;
	}

	public ByteBuffer(int size)
		: this(new byte[size])
	{
	}

	public ByteBuffer(byte[] buffer)
		: this(buffer, 0)
	{
	}

	public ByteBuffer(byte[] buffer, int pos)
	{
		_buffer = new ByteArrayAllocator(buffer);
		_pos = pos;
	}

	public void Reset()
	{
		_pos = 0;
	}

	public ByteBuffer Duplicate()
	{
		return new ByteBuffer(_buffer, Position);
	}

	public void GrowFront(int newSize)
	{
		_buffer.GrowFront(newSize);
	}

	public byte[] ToArray(int pos, int len)
	{
		return ToArray<byte>(pos, len);
	}

	public static int SizeOf<T>()
	{
		return Unsafe.SizeOf<T>();
	}

	public static bool IsSupportedType<T>()
	{
		return !RuntimeHelpers.IsReferenceOrContainsReferences<T>();
	}

	public static int ArraySize<T>(T[] x)
	{
		return SizeOf<T>() * x.Length;
	}

	public static int ArraySize<T>(ArraySegment<T> x)
	{
		return SizeOf<T>() * x.Count;
	}

	public static int ArraySize<T>(Span<T> x)
	{
		return SizeOf<T>() * x.Length;
	}

	public T[] ToArray<T>(int pos, int len) where T : struct
	{
		return MemoryMarshal.Cast<byte, T>(_buffer.ReadOnlySpan.Slice(pos)).Slice(0, len).ToArray();
	}

	public byte[] ToSizedArray()
	{
		return ToArray<byte>(Position, Length - Position);
	}

	public byte[] ToFullArray()
	{
		return ToArray<byte>(0, Length);
	}

	public ReadOnlySpan<byte> ToSizedReadOnlySpan()
	{
		return _buffer.ReadOnlySpan.Slice(Position, Length - Position);
	}

	public ReadOnlyMemory<byte> ToReadOnlyMemory(int pos, int len)
	{
		return _buffer.ReadOnlyMemory.Slice(pos, len);
	}

	public Memory<byte> ToMemory(int pos, int len)
	{
		return _buffer.Memory.Slice(pos, len);
	}

	public Span<byte> ToSpan(int pos, int len)
	{
		return _buffer.Span.Slice(pos, len);
	}

	public ReadOnlySpan<byte> ToReadOnlySpan(int pos, int len)
	{
		return _buffer.ReadOnlySpan.Slice(pos, len);
	}

	public static ushort ReverseBytes(ushort input)
	{
		return (ushort)(((input & 0xFF) << 8) | ((input & 0xFF00) >>> 8));
	}

	public static uint ReverseBytes(uint input)
	{
		return ((input & 0xFF) << 24) | ((input & 0xFF00) << 8) | ((input & 0xFF0000) >> 8) | ((input & 0xFF000000u) >> 24);
	}

	public static ulong ReverseBytes(ulong input)
	{
		return ((input & 0xFF) << 56) | ((input & 0xFF00) << 40) | ((input & 0xFF0000) << 24) | ((input & 0xFF000000u) << 8) | ((input & 0xFF00000000L) >> 8) | ((input & 0xFF0000000000L) >> 24) | ((input & 0xFF000000000000L) >> 40) | ((input & 0xFF00000000000000uL) >> 56);
	}

	protected void WriteLittleEndian(int offset, int count, ulong data)
	{
		Span<byte> span = _buffer.Span.Slice(offset, count);
		if (BitConverter.IsLittleEndian)
		{
			for (int i = 0; i < count; i++)
			{
				span[i] = (byte)(data >> i * 8);
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				span[count - 1 - j] = (byte)(data >> j * 8);
			}
		}
	}

	protected ulong ReadLittleEndian(int offset, int count)
	{
		ReadOnlySpan<byte> readOnlySpan = _buffer.ReadOnlySpan.Slice(offset, count);
		ulong num = 0uL;
		if (BitConverter.IsLittleEndian)
		{
			for (int i = 0; i < count; i++)
			{
				num |= (ulong)readOnlySpan[i] << i * 8;
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				num |= (ulong)readOnlySpan[count - 1 - j] << j * 8;
			}
		}
		return num;
	}

	[Conditional("DEBUG")]
	private void AssertOffsetAndLength(int offset, int length)
	{
	}

	public void PutSbyte(int offset, sbyte value)
	{
		_buffer.Span[offset] = (byte)value;
	}

	public void PutByte(int offset, byte value)
	{
		_buffer.Span[offset] = value;
	}

	public void PutByte(int offset, byte value, int count)
	{
		_buffer.Span.Slice(offset, count).Fill(value);
	}

	public void Put(int offset, byte value)
	{
		PutByte(offset, value);
	}

	public unsafe void PutStringUTF8(int offset, string value)
	{
		fixed (char* chars = value)
		{
			fixed (byte* reference = &MemoryMarshal.GetReference(_buffer.Span))
			{
				Encoding.UTF8.GetBytes(chars, value.Length, reference + offset, Length - offset);
			}
		}
	}

	public void PutShort(int offset, short value)
	{
		PutUshort(offset, (ushort)value);
	}

	public void PutUshort(int offset, ushort value)
	{
		BinaryPrimitives.WriteUInt16LittleEndian(_buffer.Span.Slice(offset), value);
	}

	public void PutInt(int offset, int value)
	{
		PutUint(offset, (uint)value);
	}

	public void PutUint(int offset, uint value)
	{
		BinaryPrimitives.WriteUInt32LittleEndian(_buffer.Span.Slice(offset), value);
	}

	public void PutLong(int offset, long value)
	{
		PutUlong(offset, (ulong)value);
	}

	public void PutUlong(int offset, ulong value)
	{
		BinaryPrimitives.WriteUInt64LittleEndian(_buffer.Span.Slice(offset), value);
	}

	public unsafe void PutFloat(int offset, float value)
	{
		fixed (byte* reference = &MemoryMarshal.GetReference(_buffer.Span))
		{
			if (BitConverter.IsLittleEndian)
			{
				*(float*)(reference + offset) = value;
			}
			else
			{
				*(uint*)(reference + offset) = ReverseBytes(*(uint*)(&value));
			}
		}
	}

	public unsafe void PutDouble(int offset, double value)
	{
		fixed (byte* reference = &MemoryMarshal.GetReference(_buffer.Span))
		{
			if (BitConverter.IsLittleEndian)
			{
				*(double*)(reference + offset) = value;
			}
			else
			{
				*(ulong*)(reference + offset) = ReverseBytes(*(ulong*)(&value));
			}
		}
	}

	public sbyte GetSbyte(int index)
	{
		return (sbyte)_buffer.ReadOnlySpan[index];
	}

	public byte Get(int index)
	{
		return _buffer.ReadOnlySpan[index];
	}

	public unsafe string GetStringUTF8(int startPos, int len)
	{
		fixed (byte* reference = &MemoryMarshal.GetReference(_buffer.ReadOnlySpan.Slice(startPos)))
		{
			return Encoding.UTF8.GetString(reference, len);
		}
	}

	public short GetShort(int offset)
	{
		return (short)GetUshort(offset);
	}

	public ushort GetUshort(int offset)
	{
		return BinaryPrimitives.ReadUInt16LittleEndian(_buffer.ReadOnlySpan.Slice(offset));
	}

	public int GetInt(int offset)
	{
		return (int)GetUint(offset);
	}

	public uint GetUint(int offset)
	{
		return BinaryPrimitives.ReadUInt32LittleEndian(_buffer.ReadOnlySpan.Slice(offset));
	}

	public long GetLong(int offset)
	{
		return (long)GetUlong(offset);
	}

	public ulong GetUlong(int offset)
	{
		return BinaryPrimitives.ReadUInt64LittleEndian(_buffer.ReadOnlySpan.Slice(offset));
	}

	public unsafe float GetFloat(int offset)
	{
		fixed (byte* reference = &MemoryMarshal.GetReference(_buffer.ReadOnlySpan))
		{
			if (BitConverter.IsLittleEndian)
			{
				return *(float*)(reference + offset);
			}
			uint num = ReverseBytes(*(uint*)(reference + offset));
			return *(float*)(&num);
		}
	}

	public unsafe double GetDouble(int offset)
	{
		fixed (byte* reference = &MemoryMarshal.GetReference(_buffer.ReadOnlySpan))
		{
			if (BitConverter.IsLittleEndian)
			{
				return *(double*)(reference + offset);
			}
			ulong num = ReverseBytes(*(ulong*)(reference + offset));
			return *(double*)(&num);
		}
	}

	public int Put<T>(int offset, T[] x) where T : struct
	{
		if (x == null)
		{
			throw new ArgumentNullException("Cannot put a null array");
		}
		return Put(offset, new ArraySegment<T>(x));
	}

	public int Put<T>(int offset, ArraySegment<T> x) where T : struct
	{
		if (x.Equals(default))
		{
			throw new ArgumentNullException("Cannot put a uninitialized array segment");
		}
		if (x.Count == 0)
		{
			throw new ArgumentException("Cannot put an empty array");
		}
		if (!IsSupportedType<T>())
		{
			throw new ArgumentException("Cannot put an array of type " + typeof(T)?.ToString() + " into this buffer");
		}
		if (BitConverter.IsLittleEndian)
		{
			int num = ArraySize(x);
			offset -= num;
			MemoryMarshal.Cast<T, byte>((Span<T>)x).CopyTo(_buffer.Span.Slice(offset, num));
			return offset;
		}
		throw new NotImplementedException("Big Endian Support not implemented yet for putting typed arrays");
	}

	public unsafe int Put<T>(int offset, nint ptr, int sizeInBytes) where T : struct
	{
		if (ptr == IntPtr.Zero)
		{
			throw new ArgumentNullException("Cannot add a null pointer");
		}
		if (sizeInBytes <= 0)
		{
			throw new ArgumentException("Cannot put an empty array");
		}
		if (!IsSupportedType<T>())
		{
			throw new ArgumentException("Cannot put an array of type " + typeof(T)?.ToString() + " into this buffer");
		}
		if (BitConverter.IsLittleEndian)
		{
			offset -= sizeInBytes;
			new Span<byte>(((IntPtr)ptr).ToPointer(), sizeInBytes).CopyTo(_buffer.Span.Slice(offset, sizeInBytes));
			return offset;
		}
		throw new NotImplementedException("Big Endian Support not implemented yet for putting typed arrays");
	}

	public int Put<T>(int offset, Span<T> x) where T : struct
	{
		if (x.Length == 0)
		{
			throw new ArgumentException("Cannot put an empty array");
		}
		if (!IsSupportedType<T>())
		{
			throw new ArgumentException("Cannot put an array of type " + typeof(T)?.ToString() + " into this buffer");
		}
		if (BitConverter.IsLittleEndian)
		{
			int num = ArraySize(x);
			offset -= num;
			MemoryMarshal.Cast<T, byte>(x).CopyTo(_buffer.Span.Slice(offset, num));
			return offset;
		}
		throw new NotImplementedException("Big Endian Support not implemented yet for putting typed arrays");
	}
}
