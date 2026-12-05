using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MoraleLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Level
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

	public int BuffIdsLength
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

	public static MoraleLevel GetRootAsMoraleLevel(ByteBuffer _bb)
	{
		return GetRootAsMoraleLevel(_bb, default);
	}

	public static MoraleLevel GetRootAsMoraleLevel(ByteBuffer _bb, MoraleLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MoraleLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetBuffIdsArray()
	{
		return __p.__vector_as_array<long>(6) ?? Array.Empty<long>();
	}

	public long[] BuffIds()
	{
		return GetBuffIdsArray();
	}

	public IEnumerable<long> BuffIdsIter()
	{
		int length = BuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIds(i);
		}
	}
}
