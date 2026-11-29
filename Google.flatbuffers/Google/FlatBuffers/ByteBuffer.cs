using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Google.FlatBuffers;

public class ByteBuffer
{
	private ByteBufferAllocator _buffer;

	private int _pos;

	private static Dictionary<Type, int> genericSizes = new Dictionary<Type, int>
	{
		{
			typeof(bool),
			1
		},
		{
			typeof(float),
			4
		},
		{
			typeof(double),
			8
		},
		{
			typeof(sbyte),
			1
		},
		{
			typeof(byte),
			1
		},
		{
			typeof(short),
			2
		},
		{
			typeof(ushort),
			2
		},
		{
			typeof(int),
			4
		},
		{
			typeof(uint),
			4
		},
		{
			typeof(ulong),
			8
		},
		{
			typeof(long),
			8
		}
	};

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
		return genericSizes[typeof(T)];
	}

	public static bool IsSupportedType<T>()
	{
		return genericSizes.ContainsKey(typeof(T));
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
		AssertOffsetAndLength(pos, len);
		ReadOnlySpan<T> readOnlySpan = MemoryMarshal.Cast<byte, T>(_buffer.ReadOnlySpan.Slice(pos));
		readOnlySpan = readOnlySpan.Slice(0, len);
		return readOnlySpan.ToArray();
	}

	public byte[] ToSizedArray()
	{
		return ToArray<byte>(Position, Length - Position);
	}

	public byte[] ToFullArray()
	{
		return ToArray<byte>(0, Length);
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
		if (BitConverter.IsLittleEndian)
		{
			for (int i = 0; i < count; i++)
			{
				_buffer.Span[offset + i] = (byte)(data >> i * 8);
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				_buffer.Span[offset + count - 1 - j] = (byte)(data >> j * 8);
			}
		}
	}

	protected ulong ReadLittleEndian(int offset, int count)
	{
		AssertOffsetAndLength(offset, count);
		ulong num = 0uL;
		if (BitConverter.IsLittleEndian)
		{
			for (int i = 0; i < count; i++)
			{
				num |= (ulong)_buffer.Span[offset + i] << i * 8;
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				num |= (ulong)_buffer.Span[offset + count - 1 - j] << j * 8;
			}
		}
		return num;
	}

	private void AssertOffsetAndLength(int offset, int length)
	{
		if (offset < 0 || offset > _buffer.Length - length)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public void PutSbyte(int offset, sbyte value)
	{
		AssertOffsetAndLength(offset, 1);
		_buffer.Span[offset] = (byte)value;
	}

	public void PutByte(int offset, byte value)
	{
		AssertOffsetAndLength(offset, 1);
		_buffer.Span[offset] = value;
	}

	public void PutByte(int offset, byte value, int count)
	{
		AssertOffsetAndLength(offset, count);
		Span<byte> span = _buffer.Span.Slice(offset, count);
		for (int i = 0; i < span.Length; i++)
		{
			span[i] = value;
		}
	}

	public void Put(int offset, byte value)
	{
		PutByte(offset, value);
	}

	public unsafe void PutStringUTF8(int offset, string value)
	{
		AssertOffsetAndLength(offset, value.Length);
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
		AssertOffsetAndLength(offset, 2);
		Span<byte> destination = _buffer.Span.Slice(offset);
		BinaryPrimitives.WriteUInt16LittleEndian(destination, value);
	}

	public void PutInt(int offset, int value)
	{
		PutUint(offset, (uint)value);
	}

	public void PutUint(int offset, uint value)
	{
		AssertOffsetAndLength(offset, 4);
		Span<byte> destination = _buffer.Span.Slice(offset);
		BinaryPrimitives.WriteUInt32LittleEndian(destination, value);
	}

	public void PutLong(int offset, long value)
	{
		PutUlong(offset, (ulong)value);
	}

	public void PutUlong(int offset, ulong value)
	{
		AssertOffsetAndLength(offset, 8);
		Span<byte> destination = _buffer.Span.Slice(offset);
		BinaryPrimitives.WriteUInt64LittleEndian(destination, value);
	}

	public unsafe void PutFloat(int offset, float value)
	{
		AssertOffsetAndLength(offset, 4);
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
		AssertOffsetAndLength(offset, 8);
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
		AssertOffsetAndLength(index, 1);
		return (sbyte)_buffer.ReadOnlySpan[index];
	}

	public byte Get(int index)
	{
		AssertOffsetAndLength(index, 1);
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
		AssertOffsetAndLength(offset, 2);
		ReadOnlySpan<byte> source = _buffer.ReadOnlySpan.Slice(offset);
		return BinaryPrimitives.ReadUInt16LittleEndian(source);
	}

	public int GetInt(int offset)
	{
		return (int)GetUint(offset);
	}

	public uint GetUint(int offset)
	{
		AssertOffsetAndLength(offset, 4);
		ReadOnlySpan<byte> source = _buffer.ReadOnlySpan.Slice(offset);
		return BinaryPrimitives.ReadUInt32LittleEndian(source);
	}

	public long GetLong(int offset)
	{
		return (long)GetUlong(offset);
	}

	public ulong GetUlong(int offset)
	{
		AssertOffsetAndLength(offset, 8);
		ReadOnlySpan<byte> source = _buffer.ReadOnlySpan.Slice(offset);
		return BinaryPrimitives.ReadUInt64LittleEndian(source);
	}

	public unsafe float GetFloat(int offset)
	{
		AssertOffsetAndLength(offset, 4);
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
		AssertOffsetAndLength(offset, 8);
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
			AssertOffsetAndLength(offset, num);
			MemoryMarshal.Cast<T, byte>((Span<T>)x).CopyTo(_buffer.Span.Slice(offset, num));
			return offset;
		}
		throw new NotImplementedException("Big Endian Support not implemented yet for putting typed arrays");
	}

	public unsafe int Put<T>(int offset, IntPtr ptr, int sizeInBytes) where T : struct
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
			AssertOffsetAndLength(offset, sizeInBytes);
			new Span<byte>(ptr.ToPointer(), sizeInBytes).CopyTo(_buffer.Span.Slice(offset, sizeInBytes));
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
			AssertOffsetAndLength(offset, num);
			MemoryMarshal.Cast<T, byte>(x).CopyTo(_buffer.Span.Slice(offset, num));
			return offset;
		}
		throw new NotImplementedException("Big Endian Support not implemented yet for putting typed arrays");
	}
}
