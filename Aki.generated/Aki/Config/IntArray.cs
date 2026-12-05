using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct IntArray : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ArrayIntLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IntArray GetRootAsIntArray(ByteBuffer _bb)
	{
		return GetRootAsIntArray(_bb, default);
	}

	public static IntArray GetRootAsIntArray(ByteBuffer _bb, IntArray obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IntArray __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ArrayInt(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetArrayIntBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetArrayIntArray()
	{
		return __p.__vector_as_array<int>(4) ?? Array.Empty<int>();
	}

	public int[] ArrayInt()
	{
		return GetArrayIntArray();
	}

	public IEnumerable<int> ArrayIntIter()
	{
		int length = ArrayIntLength;
		for (int i = 0; i < length; i++)
		{
			yield return ArrayInt(i);
		}
	}
}
