using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomOneKeyEquip : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? NormalPlanCache;

	private FrozenDictionary<int, int>? SpecialPlanCache;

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

	public int LevelRangeLength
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

	public int FirstVisionCost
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

	public bool FirstVisionSpecial
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SpecialPlanLength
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

	public int NormalPlanLength
	{
		get
		{
			int num = __p.__offset(14);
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

	public static PhantomOneKeyEquip GetRootAsPhantomOneKeyEquip(ByteBuffer _bb)
	{
		return GetRootAsPhantomOneKeyEquip(_bb, default);
	}

	public static PhantomOneKeyEquip GetRootAsPhantomOneKeyEquip(ByteBuffer _bb, PhantomOneKeyEquip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomOneKeyEquip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelRange(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelRangeBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLevelRangeArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public DicIntInt? SpecialPlan(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? NormalPlan(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] LevelRange()
	{
		return GetLevelRangeArray();
	}

	public IEnumerable<int> LevelRangeIter()
	{
		int length = LevelRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelRange(i);
		}
	}

	public Dictionary<int, int> NormalPlan()
	{
		return NormalPlanIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> NormalPlanIter()
	{
		int length = NormalPlanLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = NormalPlan(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> SpecialPlan()
	{
		return SpecialPlanIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpecialPlanIter()
	{
		int length = SpecialPlanLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SpecialPlan(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetNormalPlan(int key)
	{
		EnsureNormalPlanCacheIfNeeded();
		if (!NormalPlanCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSpecialPlan(int key)
	{
		EnsureSpecialPlanCacheIfNeeded();
		if (!SpecialPlanCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureNormalPlanCacheIfNeeded()
	{
		if (NormalPlanCache == null)
		{
			NormalPlanCache = NormalPlanIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSpecialPlanCacheIfNeeded()
	{
		if (SpecialPlanCache == null)
		{
			SpecialPlanCache = SpecialPlanIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetNormalPlanFrozenDict()
	{
		EnsureNormalPlanCacheIfNeeded();
		return NormalPlanCache;
	}

	public FrozenDictionary<int, int> GetSpecialPlanFrozenDict()
	{
		EnsureSpecialPlanCacheIfNeeded();
		return SpecialPlanCache;
	}
}
