using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleActivity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? CardMaxLimitCache;

	private FrozenDictionary<int, int>? CardMinRequiredCache;

	private FrozenDictionary<int, int>? FuncOpenChallengeCache;

	private FrozenDictionary<int, int>? MainRoleSexChangeCache;

	private FrozenDictionary<int, int>? MaxItemLimitCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActivityId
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

	public int TimeQuantumId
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

	public int ShopId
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

	public int ShopItemId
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

	public int DustItemId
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

	public int ExpItemId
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

	public int Integration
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

	public int AttackFactor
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

	public int LifeFactor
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

	public int CardGroupNeedNum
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

	public int CanBattlePhantomNum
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

	public int BattleSlotNum
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FourCostCardCount
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaCardCount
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

	public int ItemCardMaxCount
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

	public int NormalCardCount
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DeckLimit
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

	public int CardMinRequiredLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CardMaxLimitLength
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

	public int GroupNameLimitLength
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

	public int ElementMax
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeeklyExpLimit
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxItemLimitLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int QuicklyBuildLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BadgeGroupEffectsLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FuncOpenChallengeLength
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MainRoleListLength
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MainRoleSexChangeLength
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CopyUidPlayer
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CopyUidNpc
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CopyUidDifference
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SlotLongPressTime
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 1000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SlotLongPressStartTime
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 250;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SlotLongPressEndTime
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 750;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardItemId
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RecommendQuestId
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RecommendQuestTips
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleActivity GetRootAsPhantomBattleActivity(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleActivity(_bb, default);
	}

	public static PhantomBattleActivity GetRootAsPhantomBattleActivity(ByteBuffer _bb, PhantomBattleActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? CardMinRequired(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? CardMaxLimit(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int GroupNameLimit(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGroupNameLimitBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetGroupNameLimitArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public DicIntInt? MaxItemLimit(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int QuicklyBuild(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuicklyBuildBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetQuicklyBuildArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public int BadgeGroupEffects(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBadgeGroupEffectsBytes()
	{
		return __p.__vector_as_span<int>(52, 4);
	}

	public int[] GetBadgeGroupEffectsArray()
	{
		return __p.__vector_as_array<int>(52) ?? Array.Empty<int>();
	}

	public DicIntInt? FuncOpenChallenge(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int MainRoleList(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainRoleListBytes()
	{
		return __p.__vector_as_span<int>(56, 4);
	}

	public int[] GetMainRoleListArray()
	{
		return __p.__vector_as_array<int>(56) ?? Array.Empty<int>();
	}

	public DicIntInt? MainRoleSexChange(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetRecommendQuestTipsBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetRecommendQuestTipsArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public int[] BadgeGroupEffects()
	{
		return GetBadgeGroupEffectsArray();
	}

	public IEnumerable<int> BadgeGroupEffectsIter()
	{
		int length = BadgeGroupEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BadgeGroupEffects(i);
		}
	}

	public Dictionary<int, int> CardMaxLimit()
	{
		return CardMaxLimitIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CardMaxLimitIter()
	{
		int length = CardMaxLimitLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = CardMaxLimit(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> CardMinRequired()
	{
		return CardMinRequiredIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CardMinRequiredIter()
	{
		int length = CardMinRequiredLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = CardMinRequired(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> FuncOpenChallenge()
	{
		return FuncOpenChallengeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FuncOpenChallengeIter()
	{
		int length = FuncOpenChallengeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = FuncOpenChallenge(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] GroupNameLimit()
	{
		return GetGroupNameLimitArray();
	}

	public IEnumerable<int> GroupNameLimitIter()
	{
		int length = GroupNameLimitLength;
		for (int i = 0; i < length; i++)
		{
			yield return GroupNameLimit(i);
		}
	}

	public int[] MainRoleList()
	{
		return GetMainRoleListArray();
	}

	public IEnumerable<int> MainRoleListIter()
	{
		int length = MainRoleListLength;
		for (int i = 0; i < length; i++)
		{
			yield return MainRoleList(i);
		}
	}

	public Dictionary<int, int> MainRoleSexChange()
	{
		return MainRoleSexChangeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MainRoleSexChangeIter()
	{
		int length = MainRoleSexChangeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MainRoleSexChange(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> MaxItemLimit()
	{
		return MaxItemLimitIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MaxItemLimitIter()
	{
		int length = MaxItemLimitLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MaxItemLimit(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] QuicklyBuild()
	{
		return GetQuicklyBuildArray();
	}

	public IEnumerable<int> QuicklyBuildIter()
	{
		int length = QuicklyBuildLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuicklyBuild(i);
		}
	}

	public int? GetCardMaxLimit(int key)
	{
		EnsureCardMaxLimitCacheIfNeeded();
		if (!CardMaxLimitCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetCardMinRequired(int key)
	{
		EnsureCardMinRequiredCacheIfNeeded();
		if (!CardMinRequiredCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetFuncOpenChallenge(int key)
	{
		EnsureFuncOpenChallengeCacheIfNeeded();
		if (!FuncOpenChallengeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetMainRoleSexChange(int key)
	{
		EnsureMainRoleSexChangeCacheIfNeeded();
		if (!MainRoleSexChangeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetMaxItemLimit(int key)
	{
		EnsureMaxItemLimitCacheIfNeeded();
		if (!MaxItemLimitCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCardMaxLimitCacheIfNeeded()
	{
		if (CardMaxLimitCache == null)
		{
			CardMaxLimitCache = CardMaxLimitIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureCardMinRequiredCacheIfNeeded()
	{
		if (CardMinRequiredCache == null)
		{
			CardMinRequiredCache = CardMinRequiredIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureFuncOpenChallengeCacheIfNeeded()
	{
		if (FuncOpenChallengeCache == null)
		{
			FuncOpenChallengeCache = FuncOpenChallengeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureMainRoleSexChangeCacheIfNeeded()
	{
		if (MainRoleSexChangeCache == null)
		{
			MainRoleSexChangeCache = MainRoleSexChangeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureMaxItemLimitCacheIfNeeded()
	{
		if (MaxItemLimitCache == null)
		{
			MaxItemLimitCache = MaxItemLimitIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetCardMaxLimitFrozenDict()
	{
		EnsureCardMaxLimitCacheIfNeeded();
		return CardMaxLimitCache;
	}

	public FrozenDictionary<int, int> GetCardMinRequiredFrozenDict()
	{
		EnsureCardMinRequiredCacheIfNeeded();
		return CardMinRequiredCache;
	}

	public FrozenDictionary<int, int> GetFuncOpenChallengeFrozenDict()
	{
		EnsureFuncOpenChallengeCacheIfNeeded();
		return FuncOpenChallengeCache;
	}

	public FrozenDictionary<int, int> GetMainRoleSexChangeFrozenDict()
	{
		EnsureMainRoleSexChangeCacheIfNeeded();
		return MainRoleSexChangeCache;
	}

	public FrozenDictionary<int, int> GetMaxItemLimitFrozenDict()
	{
		EnsureMaxItemLimitCacheIfNeeded();
		return MaxItemLimitCache;
	}
}
