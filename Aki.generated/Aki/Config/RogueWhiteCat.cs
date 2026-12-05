using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueWhiteCat : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? BossTabTextCache;

	private FrozenDictionary<int, int>? OpenConditionCache;

	private FrozenDictionary<int, string>? PreloadRoleIdsCache;

	private FrozenDictionary<int, string>? TabIconCache;

	private FrozenDictionary<int, string>? TabTextCache;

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

	public int ScoreId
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

	public int EnergyId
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

	public int MaxEnergy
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

	public int InstsLength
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

	public int BossRewardsLength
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

	public int LimitedTimeId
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

	public int RewardsLength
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

	public int FirstWhiteCatDungeonId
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

	public int RepeatWhiteCatDungeonId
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

	public int WhiteCatFirstOpenCondition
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

	public int FirstWhiteCatQuestId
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

	public int WhiteCatRepeatOpenCondition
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

	public int OpenConditionLength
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

	public int DreamLinkTeleportMarkId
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

	public int TabTextLength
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

	public int TabIconLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BossTabTextLength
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

	public string PlotRoleLinkAudio
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BossInstanceListLength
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

	public int WeaponPreviewId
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

	public int DungeonBaseProgress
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

	public int DungeonMaxProgress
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

	public int PreloadRoleIdsLength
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

	public int PlotRoleLinkTeamLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueWhiteCat GetRootAsRogueWhiteCat(ByteBuffer _bb)
	{
		return GetRootAsRogueWhiteCat(_bb, default);
	}

	public static RogueWhiteCat GetRootAsRogueWhiteCat(ByteBuffer _bb, RogueWhiteCat obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueWhiteCat __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Insts(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInstsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetInstsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int BossRewards(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBossRewardsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetBossRewardsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int Rewards(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetRewardsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public DicIntInt? OpenCondition(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? TabText(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? TabIcon(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? BossTabText(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetPlotRoleLinkAudioBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetPlotRoleLinkAudioArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public int BossInstanceList(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBossInstanceListBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetBossInstanceListArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public DicIntString? PreloadRoleIds(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PlotRoleLinkTeam(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPlotRoleLinkTeamBytes()
	{
		return __p.__vector_as_span<int>(52, 4);
	}

	public int[] GetPlotRoleLinkTeamArray()
	{
		return __p.__vector_as_array<int>(52) ?? Array.Empty<int>();
	}

	public int[] BossInstanceList()
	{
		return GetBossInstanceListArray();
	}

	public IEnumerable<int> BossInstanceListIter()
	{
		int length = BossInstanceListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BossInstanceList(i);
		}
	}

	public int[] BossRewards()
	{
		return GetBossRewardsArray();
	}

	public IEnumerable<int> BossRewardsIter()
	{
		int length = BossRewardsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BossRewards(i);
		}
	}

	public Dictionary<int, string> BossTabText()
	{
		return BossTabTextIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> BossTabTextIter()
	{
		int length = BossTabTextLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = BossTabText(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] Insts()
	{
		return GetInstsArray();
	}

	public IEnumerable<int> InstsIter()
	{
		int length = InstsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Insts(i);
		}
	}

	public Dictionary<int, int> OpenCondition()
	{
		return OpenConditionIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> OpenConditionIter()
	{
		int length = OpenConditionLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = OpenCondition(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] PlotRoleLinkTeam()
	{
		return GetPlotRoleLinkTeamArray();
	}

	public IEnumerable<int> PlotRoleLinkTeamIter()
	{
		int length = PlotRoleLinkTeamLength;
		for (int i = 0; i < length; i++)
		{
			yield return PlotRoleLinkTeam(i);
		}
	}

	public Dictionary<int, string> PreloadRoleIds()
	{
		return PreloadRoleIdsIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> PreloadRoleIdsIter()
	{
		int length = PreloadRoleIdsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = PreloadRoleIds(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] Rewards()
	{
		return GetRewardsArray();
	}

	public IEnumerable<int> RewardsIter()
	{
		int length = RewardsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Rewards(i);
		}
	}

	public Dictionary<int, string> TabIcon()
	{
		return TabIconIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TabIconIter()
	{
		int length = TabIconLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TabIcon(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> TabText()
	{
		return TabTextIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TabTextIter()
	{
		int length = TabTextLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TabText(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetBossTabText(int key)
	{
		EnsureBossTabTextCacheIfNeeded();
		if (!BossTabTextCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetOpenCondition(int key)
	{
		EnsureOpenConditionCacheIfNeeded();
		if (!OpenConditionCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetPreloadRoleIds(int key)
	{
		EnsurePreloadRoleIdsCacheIfNeeded();
		if (!PreloadRoleIdsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetTabIcon(int key)
	{
		EnsureTabIconCacheIfNeeded();
		if (!TabIconCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetTabText(int key)
	{
		EnsureTabTextCacheIfNeeded();
		if (!TabTextCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBossTabTextCacheIfNeeded()
	{
		if (BossTabTextCache == null)
		{
			BossTabTextCache = BossTabTextIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureOpenConditionCacheIfNeeded()
	{
		if (OpenConditionCache == null)
		{
			OpenConditionCache = OpenConditionIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePreloadRoleIdsCacheIfNeeded()
	{
		if (PreloadRoleIdsCache == null)
		{
			PreloadRoleIdsCache = PreloadRoleIdsIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureTabIconCacheIfNeeded()
	{
		if (TabIconCache == null)
		{
			TabIconCache = TabIconIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureTabTextCacheIfNeeded()
	{
		if (TabTextCache == null)
		{
			TabTextCache = TabTextIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetBossTabTextFrozenDict()
	{
		EnsureBossTabTextCacheIfNeeded();
		return BossTabTextCache;
	}

	public FrozenDictionary<int, int> GetOpenConditionFrozenDict()
	{
		EnsureOpenConditionCacheIfNeeded();
		return OpenConditionCache;
	}

	public FrozenDictionary<int, string> GetPreloadRoleIdsFrozenDict()
	{
		EnsurePreloadRoleIdsCacheIfNeeded();
		return PreloadRoleIdsCache;
	}

	public FrozenDictionary<int, string> GetTabIconFrozenDict()
	{
		EnsureTabIconCacheIfNeeded();
		return TabIconCache;
	}

	public FrozenDictionary<int, string> GetTabTextFrozenDict()
	{
		EnsureTabTextCacheIfNeeded();
		return TabTextCache;
	}
}
