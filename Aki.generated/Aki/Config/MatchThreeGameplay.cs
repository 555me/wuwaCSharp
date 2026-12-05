using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MatchThreeGameplay : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? EnviromentsCache;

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

	public int Board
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

	public int TurnCount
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

	public int GoalLength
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

	public string EnvironmentDesc
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EnviromentsLength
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

	public int ExchangeEnergy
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

	public int PointerDownTimeThreshold
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 500;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ValidMoveTimeThreshold
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 7000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FillRulesLength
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

	public int SpecialTilesLength
	{
		get
		{
			int num = __p.__offset(24);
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

	public static MatchThreeGameplay GetRootAsMatchThreeGameplay(ByteBuffer _bb)
	{
		return GetRootAsMatchThreeGameplay(_bb, default);
	}

	public static MatchThreeGameplay GetRootAsMatchThreeGameplay(ByteBuffer _bb, MatchThreeGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MatchThreeGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Goal(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGoalBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetGoalArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetEnvironmentDescBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetEnvironmentDescArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public DicIntInt? Enviroments(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int FillRules(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFillRulesBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetFillRulesArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int SpecialTiles(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialTilesBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetSpecialTilesArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public Dictionary<int, int> Enviroments()
	{
		return EnviromentsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> EnviromentsIter()
	{
		int length = EnviromentsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Enviroments(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] FillRules()
	{
		return GetFillRulesArray();
	}

	public IEnumerable<int> FillRulesIter()
	{
		int length = FillRulesLength;
		for (int i = 0; i < length; i++)
		{
			yield return FillRules(i);
		}
	}

	public int[] Goal()
	{
		return GetGoalArray();
	}

	public IEnumerable<int> GoalIter()
	{
		int length = GoalLength;
		for (int i = 0; i < length; i++)
		{
			yield return Goal(i);
		}
	}

	public int[] SpecialTiles()
	{
		return GetSpecialTilesArray();
	}

	public IEnumerable<int> SpecialTilesIter()
	{
		int length = SpecialTilesLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialTiles(i);
		}
	}

	public int? GetEnviroments(int key)
	{
		EnsureEnviromentsCacheIfNeeded();
		if (!EnviromentsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureEnviromentsCacheIfNeeded()
	{
		if (EnviromentsCache == null)
		{
			EnviromentsCache = EnviromentsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetEnviromentsFrozenDict()
	{
		EnsureEnviromentsCacheIfNeeded();
		return EnviromentsCache;
	}
}
