using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CalabashDevelopCondition : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RewardExpCache;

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

	public int Condition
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

	public int ConditionParamLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Description
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RewardExpLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static CalabashDevelopCondition GetRootAsCalabashDevelopCondition(ByteBuffer _bb)
	{
		return GetRootAsCalabashDevelopCondition(_bb, default);
	}

	public static CalabashDevelopCondition GetRootAsCalabashDevelopCondition(ByteBuffer _bb, CalabashDevelopCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CalabashDevelopCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ConditionParam(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConditionParamBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetConditionParamArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public DicIntInt? RewardExp(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] ConditionParam()
	{
		return GetConditionParamArray();
	}

	public IEnumerable<int> ConditionParamIter()
	{
		int length = ConditionParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConditionParam(i);
		}
	}

	public Dictionary<int, int> RewardExp()
	{
		return RewardExpIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RewardExpIter()
	{
		int length = RewardExpLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RewardExp(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetRewardExp(int key)
	{
		EnsureRewardExpCacheIfNeeded();
		if (!RewardExpCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureRewardExpCacheIfNeeded()
	{
		if (RewardExpCache == null)
		{
			RewardExpCache = RewardExpIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRewardExpFrozenDict()
	{
		EnsureRewardExpCacheIfNeeded();
		return RewardExpCache;
	}
}
