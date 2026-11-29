using System;
using System.Runtime.InteropServices;

namespace Google.FlatBuffers;

public struct Table
{
	public int bb_pos { get; private set; }

	public ByteBuffer bb { get; private set; }

	public ByteBuffer ByteBuffer => bb;

	public Table(int _i, ByteBuffer _bb)
	{
		this = default;
		bb = _bb;
		bb_pos = _i;
	}

	public int __offset(int vtableOffset)
	{
		int num = bb_pos - bb.GetInt(bb_pos);
		return (vtableOffset < bb.GetShort(num)) ? bb.GetShort(num + vtableOffset) : 0;
	}

	public static int __offset(int vtableOffset, int offset, ByteBuffer bb)
	{
		int num = bb.Length - offset;
		return bb.GetShort(num + vtableOffset - bb.GetInt(num)) + num;
	}

	public int __indirect(int offset)
	{
		return offset + bb.GetInt(offset);
	}

	public static int __indirect(int offset, ByteBuffer bb)
	{
		return offset + bb.GetInt(offset);
	}

	public string __string(int offset)
	{
		int num = bb.GetInt(offset);
		if (num == 0)
		{
			return null;
		}
		offset += num;
		int len = bb.GetInt(offset);
		int startPos = offset + 4;
		return bb.GetStringUTF8(startPos, len);
	}

	public int __vector_len(int offset)
	{
		offset += bb_pos;
		offset += bb.GetInt(offset);
		return bb.GetInt(offset);
	}

	public int __vector(int offset)
	{
		offset += bb_pos;
		return offset + bb.GetInt(offset) + 4;
	}

	public Span<T> __vector_as_span<T>(int offset, int elementSize) where T : struct
	{
		if (!BitConverter.IsLittleEndian)
		{
			throw new NotSupportedException("Getting typed span on a Big Endian system is not support");
		}
		int num = __offset(offset);
		if (num == 0)
		{
			return default;
		}
		int pos = __vector(num);
		int num2 = __vector_len(num);
		return MemoryMarshal.Cast<byte, T>(bb.ToSpan(pos, num2 * elementSize));
	}

	public T[] __vector_as_array<T>(int offset) where T : struct
	{
		if (!BitConverter.IsLittleEndian)
		{
			throw new NotSupportedException("Getting typed arrays on a Big Endian system is not support");
		}
		int num = __offset(offset);
		if (num == 0)
		{
			return null;
		}
		int pos = __vector(num);
		int len = __vector_len(num);
		return bb.ToArray<T>(pos, len);
	}

	public T __union<T>(int offset) where T : struct, IFlatbufferObject
	{
		T result = new T();
		result.__init(__indirect(offset), bb);
		return result;
	}

	public static bool __has_identifier(ByteBuffer bb, string ident)
	{
		if (ident.Length != 4)
		{
			throw new ArgumentException("FlatBuffers: file identifier must be length " + 4, "ident");
		}
		for (int i = 0; i < 4; i++)
		{
			if (ident[i] != bb.Get(bb.Position + 4 + i))
			{
				return false;
			}
		}
		return true;
	}

	public static int CompareStrings(int offset_1, int offset_2, ByteBuffer bb)
	{
		offset_1 += bb.GetInt(offset_1);
		offset_2 += bb.GetInt(offset_2);
		int num = bb.GetInt(offset_1);
		int num2 = bb.GetInt(offset_2);
		int num3 = offset_1 + 4;
		int num4 = offset_2 + 4;
		int num5 = Math.Min(num, num2);
		for (int i = 0; i < num5; i++)
		{
			byte b = bb.Get(i + num3);
			byte b2 = bb.Get(i + num4);
			if (b != b2)
			{
				return b - b2;
			}
		}
		return num - num2;
	}

	public static int CompareStrings(int offset_1, byte[] key, ByteBuffer bb)
	{
		offset_1 += bb.GetInt(offset_1);
		int num = bb.GetInt(offset_1);
		int num2 = key.Length;
		int num3 = offset_1 + 4;
		int num4 = Math.Min(num, num2);
		for (int i = 0; i < num4; i++)
		{
			byte b = bb.Get(i + num3);
			if (b != key[i])
			{
				return b - key[i];
			}
		}
		return num - num2;
	}
}
