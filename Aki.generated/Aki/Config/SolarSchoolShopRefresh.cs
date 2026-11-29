using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolShopRefresh : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? GroupWeightsCache;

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

	public int ShopId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Week
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GroupWeightsLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static SolarSchoolShopRefresh GetRootAsSolarSchoolShopRefresh(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolShopRefresh(_bb, default);
	}

	public static SolarSchoolShopRefresh GetRootAsSolarSchoolShopRefresh(ByteBuffer _bb, SolarSchoolShopRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolShopRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? GroupWeights(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> GroupWeights()
	{
		return GroupWeightsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> GroupWeightsIter()
	{
		int length = GroupWeightsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = GroupWeights(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetGroupWeights(int key)
	{
		EnsureGroupWeightsCacheIfNeeded();
		if (!GroupWeightsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureGroupWeightsCacheIfNeeded()
	{
		if (GroupWeightsCache == null)
		{
			GroupWeightsCache = GroupWeightsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetGroupWeightsFrozenDict()
	{
		EnsureGroupWeightsCacheIfNeeded();
		return GroupWeightsCache;
	}
}
