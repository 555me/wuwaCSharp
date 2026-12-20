using System;
using System.Runtime.InteropServices;

namespace Google.FlatBuffers;

public struct Table
{
	public int bb_pos;

	public ByteBuffer bb;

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
		if (vtableOffset >= bb.GetShort(num))
		{
			return 0;
		}
		return bb.GetShort(num + vtableOffset);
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
		int len = bb.GetInt(offset_1);
		int len2 = bb.GetInt(offset_2);
		int pos = offset_1 + 4;
		int pos2 = offset_2 + 4;
		ReadOnlySpan<byte> span = bb.ToReadOnlySpan(pos, len);
		ReadOnlySpan<byte> other = bb.ToReadOnlySpan(pos2, len2);
		return span.SequenceCompareTo(other);
	}

	public static int CompareStrings(int offset_1, byte[] key, ByteBuffer bb)
	{
		offset_1 += bb.GetInt(offset_1);
		int len = bb.GetInt(offset_1);
		int pos = offset_1 + 4;
		ReadOnlySpan<byte> span = bb.ToReadOnlySpan(pos, len);
		ReadOnlySpan<byte> other = key;
		return span.SequenceCompareTo(other);
	}
}
