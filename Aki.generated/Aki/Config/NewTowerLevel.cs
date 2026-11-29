using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewTowerLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ScoreLevelRuleCache;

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

	public int Param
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

	public int InstId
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

	public int Cond
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxLoopCount
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TeamLimit
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Diff
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int NewTowerBuffsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NewTowerBuffCount
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpecialBuffsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialBuffCount
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ScoreLevelRuleLength
	{
		get
		{
			int num = __p.__offset(26);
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

	public static NewTowerLevel GetRootAsNewTowerLevel(ByteBuffer _bb)
	{
		return GetRootAsNewTowerLevel(_bb, default);
	}

	public static NewTowerLevel GetRootAsNewTowerLevel(ByteBuffer _bb, NewTowerLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewTowerLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int NewTowerBuffs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNewTowerBuffsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetNewTowerBuffsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int SpecialBuffs(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialBuffsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetSpecialBuffsArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public DicIntInt? ScoreLevelRule(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] NewTowerBuffs()
	{
		return GetNewTowerBuffsArray();
	}

	public IEnumerable<int> NewTowerBuffsIter()
	{
		int length = NewTowerBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return NewTowerBuffs(i);
		}
	}

	public Dictionary<int, int> ScoreLevelRule()
	{
		return ScoreLevelRuleIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ScoreLevelRuleIter()
	{
		int length = ScoreLevelRuleLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ScoreLevelRule(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] SpecialBuffs()
	{
		return GetSpecialBuffsArray();
	}

	public IEnumerable<int> SpecialBuffsIter()
	{
		int length = SpecialBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialBuffs(i);
		}
	}

	public int? GetScoreLevelRule(int key)
	{
		EnsureScoreLevelRuleCacheIfNeeded();
		if (!ScoreLevelRuleCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureScoreLevelRuleCacheIfNeeded()
	{
		if (ScoreLevelRuleCache == null)
		{
			ScoreLevelRuleCache = ScoreLevelRuleIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetScoreLevelRuleFrozenDict()
	{
		EnsureScoreLevelRuleCacheIfNeeded();
		return ScoreLevelRuleCache;
	}
}
