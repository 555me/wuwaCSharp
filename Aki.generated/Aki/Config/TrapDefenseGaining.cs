using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrapDefenseGaining : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? MapParamsCache;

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

	public int GainingType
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

	public int BuffsLength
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

	public int TowerTypeFilterLength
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

	public int MonsterTypeFilterLength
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

	public int ParamsLength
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

	public int MapParamsLength
	{
		get
		{
			int num = __p.__offset(16);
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

	public static TrapDefenseGaining GetRootAsTrapDefenseGaining(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseGaining(_bb, default);
	}

	public static TrapDefenseGaining GetRootAsTrapDefenseGaining(ByteBuffer _bb, TrapDefenseGaining obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseGaining __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Buffs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetBuffsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int TowerTypeFilter(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTowerTypeFilterBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetTowerTypeFilterArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int MonsterTypeFilter(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterTypeFilterBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetMonsterTypeFilterArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int Params(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetParamsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetParamsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public DicIntInt? MapParams(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] Buffs()
	{
		return GetBuffsArray();
	}

	public IEnumerable<int> BuffsIter()
	{
		int length = BuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Buffs(i);
		}
	}

	public Dictionary<int, int> MapParams()
	{
		return MapParamsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MapParamsIter()
	{
		int length = MapParamsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MapParams(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] MonsterTypeFilter()
	{
		return GetMonsterTypeFilterArray();
	}

	public IEnumerable<int> MonsterTypeFilterIter()
	{
		int length = MonsterTypeFilterLength;
		for (int i = 0; i < length; i++)
		{
			yield return MonsterTypeFilter(i);
		}
	}

	public int[] Params()
	{
		return GetParamsArray();
	}

	public IEnumerable<int> ParamsIter()
	{
		int length = ParamsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Params(i);
		}
	}

	public int[] TowerTypeFilter()
	{
		return GetTowerTypeFilterArray();
	}

	public IEnumerable<int> TowerTypeFilterIter()
	{
		int length = TowerTypeFilterLength;
		for (int i = 0; i < length; i++)
		{
			yield return TowerTypeFilter(i);
		}
	}

	public int? GetMapParams(int key)
	{
		EnsureMapParamsCacheIfNeeded();
		if (!MapParamsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureMapParamsCacheIfNeeded()
	{
		if (MapParamsCache == null)
		{
			MapParamsCache = MapParamsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetMapParamsFrozenDict()
	{
		EnsureMapParamsCacheIfNeeded();
		return MapParamsCache;
	}
}
