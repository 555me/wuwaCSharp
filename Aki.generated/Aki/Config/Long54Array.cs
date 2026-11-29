using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Long54Array : IFlatbufferObject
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

	public static Long54Array GetRootAsLong54Array(ByteBuffer _bb)
	{
		return GetRootAsLong54Array(_bb, default);
	}

	public static Long54Array GetRootAsLong54Array(ByteBuffer _bb, Long54Array obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Long54Array __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long ArrayLong(int j)
	{
		int num = __p.__offset(4);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetArrayLongBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(4, 8));
	}

	public long[] GetArrayLongArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(4) ?? Array.Empty<double>(), (double x) => (long)x);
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
