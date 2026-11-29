using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResGridExplore : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DropMapCache;

	private FrozenDictionary<int, int>? RankMapCache;

	private FrozenDictionary<int, int>? ScoreMapCache;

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

	public int InstId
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

	public int FinishCountTypeLength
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

	public int CountTypeALength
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

	public int DescALength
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

	public int CountTypeBLength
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

	public int DescBLength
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

	public int ScoreMapLength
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

	public int RankMapLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DropMapLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResGridExplore GetRootAsRogueResGridExplore(ByteBuffer _bb)
	{
		return GetRootAsRogueResGridExplore(_bb, default);
	}

	public static RogueResGridExplore GetRootAsRogueResGridExplore(ByteBuffer _bb, RogueResGridExplore obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResGridExplore __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string FinishCountType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string CountTypeA(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DescA(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int CountTypeB(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCountTypeBBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetCountTypeBArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public string DescB(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntInt? ScoreMap(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RankMap(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? DropMap(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string[] CountTypeA()
	{
		return CountTypeAIter().ToArray();
	}

	public IEnumerable<string> CountTypeAIter()
	{
		int length = CountTypeALength;
		for (int i = 0; i < length; i++)
		{
			string text = CountTypeA(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] CountTypeB()
	{
		return GetCountTypeBArray();
	}

	public IEnumerable<int> CountTypeBIter()
	{
		int length = CountTypeBLength;
		for (int i = 0; i < length; i++)
		{
			yield return CountTypeB(i);
		}
	}

	public string[] DescA()
	{
		return DescAIter().ToArray();
	}

	public IEnumerable<string> DescAIter()
	{
		int length = DescALength;
		for (int i = 0; i < length; i++)
		{
			string text = DescA(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DescB()
	{
		return DescBIter().ToArray();
	}

	public IEnumerable<string> DescBIter()
	{
		int length = DescBLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescB(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> DropMap()
	{
		return DropMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DropMapIter()
	{
		int length = DropMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DropMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public string[] FinishCountType()
	{
		return FinishCountTypeIter().ToArray();
	}

	public IEnumerable<string> FinishCountTypeIter()
	{
		int length = FinishCountTypeLength;
		for (int i = 0; i < length; i++)
		{
			string text = FinishCountType(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> RankMap()
	{
		return RankMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RankMapIter()
	{
		int length = RankMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RankMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> ScoreMap()
	{
		return ScoreMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ScoreMapIter()
	{
		int length = ScoreMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ScoreMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDropMap(int key)
	{
		EnsureDropMapCacheIfNeeded();
		if (!DropMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRankMap(int key)
	{
		EnsureRankMapCacheIfNeeded();
		if (!RankMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetScoreMap(int key)
	{
		EnsureScoreMapCacheIfNeeded();
		if (!ScoreMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDropMapCacheIfNeeded()
	{
		if (DropMapCache == null)
		{
			DropMapCache = DropMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRankMapCacheIfNeeded()
	{
		if (RankMapCache == null)
		{
			RankMapCache = RankMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureScoreMapCacheIfNeeded()
	{
		if (ScoreMapCache == null)
		{
			ScoreMapCache = ScoreMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDropMapFrozenDict()
	{
		EnsureDropMapCacheIfNeeded();
		return DropMapCache;
	}

	public FrozenDictionary<int, int> GetRankMapFrozenDict()
	{
		EnsureRankMapCacheIfNeeded();
		return RankMapCache;
	}

	public FrozenDictionary<int, int> GetScoreMapFrozenDict()
	{
		EnsureScoreMapCacheIfNeeded();
		return ScoreMapCache;
	}
}
