using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LongArray : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ArrayLongLength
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

	public static LongArray GetRootAsLongArray(ByteBuffer _bb)
	{
		return GetRootAsLongArray(_bb, default);
	}

	public static LongArray GetRootAsLongArray(ByteBuffer _bb, LongArray obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LongArray __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long ArrayLong(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetArrayLongBytes()
	{
		return __p.__vector_as_span<long>(4, 8);
	}

	public long[] GetArrayLongArray()
	{
		return __p.__vector_as_array<long>(4) ?? Array.Empty<long>();
	}

	public long[] ArrayLong()
	{
		return GetArrayLongArray();
	}

	public IEnumerable<long> ArrayLongIter()
	{
		int length = ArrayLongLength;
		for (int i = 0; i < length; i++)
		{
			yield return ArrayLong(i);
		}
	}
}
