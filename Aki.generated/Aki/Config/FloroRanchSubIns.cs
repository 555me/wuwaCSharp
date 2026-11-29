using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloroRanchSubIns : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? CardCache;

	private FrozenDictionary<int, string>? FirstWinRewardCache;

	private FrozenDictionary<int, int>? TerrainCache;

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

	public int ActivityId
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

	public int Difficulty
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

	public int Tag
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

	public int RaceLength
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

	public int Stage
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

	public int StageDaysLength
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

	public int GoalLength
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

	public int FirstTechReward
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TechRewardLength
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

	public int ToyRewardLength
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

	public int FirstWinRewardLength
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

	public int TerrainLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CardBaseLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CardLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int StartToyLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EventGroup
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool EndlessMode
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EnvironmentTextLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendCardsLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendToysLength
	{
		get
		{
			int num = __p.__offset(44);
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

	public static FloroRanchSubIns GetRootAsFloroRanchSubIns(ByteBuffer _bb)
	{
		return GetRootAsFloroRanchSubIns(_bb, default);
	}

	public static FloroRanchSubIns GetRootAsFloroRanchSubIns(ByteBuffer _bb, FloroRanchSubIns obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloroRanchSubIns __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Race(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRaceBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetRaceArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int StageDays(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStageDaysBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetStageDaysArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int Goal(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGoalBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetGoalArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int TechReward(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTechRewardBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetTechRewardArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int ToyReward(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetToyRewardBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetToyRewardArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public DicIntString? FirstWinReward(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Terrain(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int CardBase(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCardBaseBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetCardBaseArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public DicIntInt? Card(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int StartToy(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStartToyBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetStartToyArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public string EnvironmentText(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int RecommendCards(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendCardsBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetRecommendCardsArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int RecommendToys(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendToysBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetRecommendToysArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public Dictionary<int, int> Card()
	{
		return CardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CardIter()
	{
		int length = CardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Card(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] CardBase()
	{
		return GetCardBaseArray();
	}

	public IEnumerable<int> CardBaseIter()
	{
		int length = CardBaseLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardBase(i);
		}
	}

	public string[] EnvironmentText()
	{
		return EnvironmentTextIter().ToArray();
	}

	public IEnumerable<string> EnvironmentTextIter()
	{
		int length = EnvironmentTextLength;
		for (int i = 0; i < length; i++)
		{
			string text = EnvironmentText(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, string> FirstWinReward()
	{
		return FirstWinRewardIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> FirstWinRewardIter()
	{
		int length = FirstWinRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = FirstWinReward(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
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

	public int[] Race()
	{
		return GetRaceArray();
	}

	public IEnumerable<int> RaceIter()
	{
		int length = RaceLength;
		for (int i = 0; i < length; i++)
		{
			yield return Race(i);
		}
	}

	public int[] RecommendCards()
	{
		return GetRecommendCardsArray();
	}

	public IEnumerable<int> RecommendCardsIter()
	{
		int length = RecommendCardsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendCards(i);
		}
	}

	public int[] RecommendToys()
	{
		return GetRecommendToysArray();
	}

	public IEnumerable<int> RecommendToysIter()
	{
		int length = RecommendToysLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendToys(i);
		}
	}

	public int[] StageDays()
	{
		return GetStageDaysArray();
	}

	public IEnumerable<int> StageDaysIter()
	{
		int length = StageDaysLength;
		for (int i = 0; i < length; i++)
		{
			yield return StageDays(i);
		}
	}

	public int[] StartToy()
	{
		return GetStartToyArray();
	}

	public IEnumerable<int> StartToyIter()
	{
		int length = StartToyLength;
		for (int i = 0; i < length; i++)
		{
			yield return StartToy(i);
		}
	}

	public int[] TechReward()
	{
		return GetTechRewardArray();
	}

	public IEnumerable<int> TechRewardIter()
	{
		int length = TechRewardLength;
		for (int i = 0; i < length; i++)
		{
			yield return TechReward(i);
		}
	}

	public Dictionary<int, int> Terrain()
	{
		return TerrainIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> TerrainIter()
	{
		int length = TerrainLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Terrain(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] ToyReward()
	{
		return GetToyRewardArray();
	}

	public IEnumerable<int> ToyRewardIter()
	{
		int length = ToyRewardLength;
		for (int i = 0; i < length; i++)
		{
			yield return ToyReward(i);
		}
	}

	public int? GetCard(int key)
	{
		EnsureCardCacheIfNeeded();
		if (!CardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetFirstWinReward(int key)
	{
		EnsureFirstWinRewardCacheIfNeeded();
		if (!FirstWinRewardCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetTerrain(int key)
	{
		EnsureTerrainCacheIfNeeded();
		if (!TerrainCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCardCacheIfNeeded()
	{
		if (CardCache == null)
		{
			CardCache = CardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureFirstWinRewardCacheIfNeeded()
	{
		if (FirstWinRewardCache == null)
		{
			FirstWinRewardCache = FirstWinRewardIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureTerrainCacheIfNeeded()
	{
		if (TerrainCache == null)
		{
			TerrainCache = TerrainIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetCardFrozenDict()
	{
		EnsureCardCacheIfNeeded();
		return CardCache;
	}

	public FrozenDictionary<int, string> GetFirstWinRewardFrozenDict()
	{
		EnsureFirstWinRewardCacheIfNeeded();
		return FirstWinRewardCache;
	}

	public FrozenDictionary<int, int> GetTerrainFrozenDict()
	{
		EnsureTerrainCacheIfNeeded();
		return TerrainCache;
	}
}
