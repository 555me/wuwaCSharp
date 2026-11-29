using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrialMecha : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? SkillLevelsCache;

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

	public int ModelId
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

	public int BindToTrialRole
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

	public int BuffsLength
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

	public int Level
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

	public int SkillLevelsLength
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

	public bool UsePlayerDiy
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TrialMecha GetRootAsTrialMecha(ByteBuffer _bb)
	{
		return GetRootAsTrialMecha(_bb, default);
	}

	public static TrialMecha GetRootAsTrialMecha(ByteBuffer _bb, TrialMecha obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrialMecha __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long Buffs(int j)
	{
		int num = __p.__offset(10);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(10, 8));
	}

	public long[] GetBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(10) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public DicIntInt? SkillLevels(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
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

	public Dictionary<int, int> SkillLevels()
	{
		return SkillLevelsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SkillLevelsIter()
	{
		int length = SkillLevelsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SkillLevels(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetSkillLevels(int key)
	{
		EnsureSkillLevelsCacheIfNeeded();
		if (!SkillLevelsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureSkillLevelsCacheIfNeeded()
	{
		if (SkillLevelsCache == null)
		{
			SkillLevelsCache = SkillLevelsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetSkillLevelsFrozenDict()
	{
		EnsureSkillLevelsCacheIfNeeded();
		return SkillLevelsCache;
	}
}
