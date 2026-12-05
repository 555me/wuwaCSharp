using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolRewards : IFlatbufferObject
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

	public int RewardIdsLength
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

	public static SolarSchoolRewards GetRootAsSolarSchoolRewards(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolRewards(_bb, default);
	}

	public static SolarSchoolRewards GetRootAsSolarSchoolRewards(ByteBuffer _bb, SolarSchoolRewards obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolRewards __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRewardIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int[] RewardIds()
	{
		return GetRewardIdsArray();
	}

	public IEnumerable<int> RewardIdsIter()
	{
		int length = RewardIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardIds(i);
		}
	}
}
