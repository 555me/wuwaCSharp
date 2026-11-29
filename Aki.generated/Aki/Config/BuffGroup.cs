using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BuffGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BuffsLength
	{
		get
		{
			int num = __p.__offset(6);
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

	public static BuffGroup GetRootAsBuffGroup(ByteBuffer _bb)
	{
		return GetRootAsBuffGroup(_bb, default);
	}

	public static BuffGroup GetRootAsBuffGroup(ByteBuffer _bb, BuffGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BuffGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long Buffs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffsBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetBuffsArray()
	{
		return __p.__vector_as_array<long>(6) ?? Array.Empty<long>();
	}

	public long[] Buffs()
	{
		return GetBuffsArray();
	}

	public IEnumerable<long> BuffsIter()
	{
		int length = BuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Buffs(i);
		}
	}
}
