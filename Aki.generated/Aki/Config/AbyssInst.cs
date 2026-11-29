using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AbyssInst : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? BtPropNameCache;

	private FrozenDictionary<int, int>? ConsumeItemCache;

	private FrozenDictionary<int, int>? MonsterTypeScoreCache;

	private FrozenDictionary<int, int>? RewardTimeCache;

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

	public int ActivityId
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

	public bool PlanarDungeon
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int InstEntranceId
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

	public int RouteId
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

	public int Difficulty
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

	public int OpenDay
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsEndless
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ConditionId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ConsumeItemLength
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

	public int BuffIdsLength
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

	public int ReviveTimesLength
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

	public int SingleReviveDelay
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MultiReviveDelay
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockLittleRoleLength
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

	public bool RankOpen
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TotalTime
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BtPropNameLength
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

	public int TotalScore
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MonsterTypeScoreLength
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

	public int RewardTimeLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DropPreviewId
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Title
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SubTitle
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Desc
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Goat
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnLockDesc
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AbyssColor
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SmallWorldShowSceneItem
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AbyssShowCake
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RecommendLittleRoleLength
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool AbyssDevelopEntr
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AbyssStoreEntr
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AbyssSynthesisEntr
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AbyssRank
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IfStoryChallenge
	{
		get
		{
			int num = __p.__offset(76);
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

	public static AbyssInst GetRootAsAbyssInst(ByteBuffer _bb)
	{
		return GetRootAsAbyssInst(_bb, default);
	}

	public static AbyssInst GetRootAsAbyssInst(ByteBuffer _bb, AbyssInst obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AbyssInst __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? ConsumeItem(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(26);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(26, 8));
	}

	public long[] GetBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(26) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public int ReviveTimes(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReviveTimesBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetReviveTimesArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int UnlockLittleRole(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockLittleRoleBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetUnlockLittleRoleArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public DicIntString? BtPropName(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? MonsterTypeScore(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RewardTime(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubTitleBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetSubTitleArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGoatBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetGoatArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnLockDescBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetUnLockDescArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssColorBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetAbyssColorArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallWorldShowSceneItemBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetSmallWorldShowSceneItemArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAbyssShowCakeBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetAbyssShowCakeArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public int RecommendLittleRole(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendLittleRoleBytes()
	{
		return __p.__vector_as_span<int>(66, 4);
	}

	public int[] GetRecommendLittleRoleArray()
	{
		return __p.__vector_as_array<int>(66) ?? Array.Empty<int>();
	}

	public Dictionary<int, string> BtPropName()
	{
		return BtPropNameIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> BtPropNameIter()
	{
		int length = BtPropNameLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = BtPropName(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public long[] BuffIds()
	{
		return GetBuffIdsArray();
	}

	public IEnumerable<long> BuffIdsIter()
	{
		int length = BuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIds(i);
		}
	}

	public Dictionary<int, int> ConsumeItem()
	{
		return ConsumeItemIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConsumeItemIter()
	{
		int length = ConsumeItemLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ConsumeItem(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> MonsterTypeScore()
	{
		return MonsterTypeScoreIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MonsterTypeScoreIter()
	{
		int length = MonsterTypeScoreLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MonsterTypeScore(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RecommendLittleRole()
	{
		return GetRecommendLittleRoleArray();
	}

	public IEnumerable<int> RecommendLittleRoleIter()
	{
		int length = RecommendLittleRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendLittleRole(i);
		}
	}

	public int[] ReviveTimes()
	{
		return GetReviveTimesArray();
	}

	public IEnumerable<int> ReviveTimesIter()
	{
		int length = ReviveTimesLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReviveTimes(i);
		}
	}

	public Dictionary<int, int> RewardTime()
	{
		return RewardTimeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RewardTimeIter()
	{
		int length = RewardTimeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RewardTime(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] UnlockLittleRole()
	{
		return GetUnlockLittleRoleArray();
	}

	public IEnumerable<int> UnlockLittleRoleIter()
	{
		int length = UnlockLittleRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockLittleRole(i);
		}
	}

	public string? GetBtPropName(int key)
	{
		EnsureBtPropNameCacheIfNeeded();
		if (!BtPropNameCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetConsumeItem(int key)
	{
		EnsureConsumeItemCacheIfNeeded();
		if (!ConsumeItemCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetMonsterTypeScore(int key)
	{
		EnsureMonsterTypeScoreCacheIfNeeded();
		if (!MonsterTypeScoreCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRewardTime(int key)
	{
		EnsureRewardTimeCacheIfNeeded();
		if (!RewardTimeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBtPropNameCacheIfNeeded()
	{
		if (BtPropNameCache == null)
		{
			BtPropNameCache = BtPropNameIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureConsumeItemCacheIfNeeded()
	{
		if (ConsumeItemCache == null)
		{
			ConsumeItemCache = ConsumeItemIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureMonsterTypeScoreCacheIfNeeded()
	{
		if (MonsterTypeScoreCache == null)
		{
			MonsterTypeScoreCache = MonsterTypeScoreIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRewardTimeCacheIfNeeded()
	{
		if (RewardTimeCache == null)
		{
			RewardTimeCache = RewardTimeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetBtPropNameFrozenDict()
	{
		EnsureBtPropNameCacheIfNeeded();
		return BtPropNameCache;
	}

	public FrozenDictionary<int, int> GetConsumeItemFrozenDict()
	{
		EnsureConsumeItemCacheIfNeeded();
		return ConsumeItemCache;
	}

	public FrozenDictionary<int, int> GetMonsterTypeScoreFrozenDict()
	{
		EnsureMonsterTypeScoreCacheIfNeeded();
		return MonsterTypeScoreCache;
	}

	public FrozenDictionary<int, int> GetRewardTimeFrozenDict()
	{
		EnsureRewardTimeCacheIfNeeded();
		return RewardTimeCache;
	}
}
