using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResBond : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? BattleEffectCache;

	private FrozenDictionary<int, int>? ExploreEffectCache;

	private FrozenDictionary<int, int>? LinkEffectCache;

	private FrozenDictionary<int, string>? LinkEffectDescCache;

	private FrozenDictionary<int, string>? LinkEffectDescParamCache;

	private FrozenDictionary<int, int>? StarMapCache;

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

	public int Rarity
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

	public int ActLinkNum
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StarMapType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StarMapLength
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

	public int BattleEffectLength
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

	public int ExploreEffectLength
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

	public int LinkRuleLength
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

	public int LinkEffectLength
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

	public int Cond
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FightEffectDescLength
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

	public int FightEffectDescParamLength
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

	public int ExploreEffectDescLength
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

	public int ExploreEffectDescParamLength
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

	public int LinkEffectDescLength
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

	public int LinkEffectDescParamLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResBond GetRootAsRogueResBond(ByteBuffer _bb)
	{
		return GetRootAsRogueResBond(_bb, default);
	}

	public static RogueResBond GetRootAsRogueResBond(ByteBuffer _bb, RogueResBond obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResBond __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? StarMap(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? BattleEffect(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ExploreEffect(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int LinkRule(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLinkRuleBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetLinkRuleArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public DicIntInt? LinkEffect(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string FightEffectDesc(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FightEffectDescParam(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ExploreEffectDesc(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ExploreEffectDescParam(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntString? LinkEffectDesc(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? LinkEffectDescParam(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, IntArray> BattleEffect()
	{
		return BattleEffectIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> BattleEffectIter()
	{
		int length = BattleEffectLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = BattleEffect(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, int> ExploreEffect()
	{
		return ExploreEffectIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ExploreEffectIter()
	{
		int length = ExploreEffectLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ExploreEffect(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public string[] ExploreEffectDesc()
	{
		return ExploreEffectDescIter().ToArray();
	}

	public IEnumerable<string> ExploreEffectDescIter()
	{
		int length = ExploreEffectDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExploreEffectDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ExploreEffectDescParam()
	{
		return ExploreEffectDescParamIter().ToArray();
	}

	public IEnumerable<string> ExploreEffectDescParamIter()
	{
		int length = ExploreEffectDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExploreEffectDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] FightEffectDesc()
	{
		return FightEffectDescIter().ToArray();
	}

	public IEnumerable<string> FightEffectDescIter()
	{
		int length = FightEffectDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = FightEffectDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] FightEffectDescParam()
	{
		return FightEffectDescParamIter().ToArray();
	}

	public IEnumerable<string> FightEffectDescParamIter()
	{
		int length = FightEffectDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = FightEffectDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> LinkEffect()
	{
		return LinkEffectIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> LinkEffectIter()
	{
		int length = LinkEffectLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = LinkEffect(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, string> LinkEffectDesc()
	{
		return LinkEffectDescIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> LinkEffectDescIter()
	{
		int length = LinkEffectDescLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = LinkEffectDesc(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> LinkEffectDescParam()
	{
		return LinkEffectDescParamIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> LinkEffectDescParamIter()
	{
		int length = LinkEffectDescParamLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = LinkEffectDescParam(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] LinkRule()
	{
		return GetLinkRuleArray();
	}

	public IEnumerable<int> LinkRuleIter()
	{
		int length = LinkRuleLength;
		for (int i = 0; i < length; i++)
		{
			yield return LinkRule(i);
		}
	}

	public Dictionary<int, int> StarMap()
	{
		return StarMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> StarMapIter()
	{
		int length = StarMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = StarMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public IntArray? GetBattleEffect(int key)
	{
		EnsureBattleEffectCacheIfNeeded();
		if (!BattleEffectCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetExploreEffect(int key)
	{
		EnsureExploreEffectCacheIfNeeded();
		if (!ExploreEffectCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetLinkEffect(int key)
	{
		EnsureLinkEffectCacheIfNeeded();
		if (!LinkEffectCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetLinkEffectDesc(int key)
	{
		EnsureLinkEffectDescCacheIfNeeded();
		if (!LinkEffectDescCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetLinkEffectDescParam(int key)
	{
		EnsureLinkEffectDescParamCacheIfNeeded();
		if (!LinkEffectDescParamCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetStarMap(int key)
	{
		EnsureStarMapCacheIfNeeded();
		if (!StarMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBattleEffectCacheIfNeeded()
	{
		if (BattleEffectCache == null)
		{
			BattleEffectCache = BattleEffectIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureExploreEffectCacheIfNeeded()
	{
		if (ExploreEffectCache == null)
		{
			ExploreEffectCache = ExploreEffectIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureLinkEffectCacheIfNeeded()
	{
		if (LinkEffectCache == null)
		{
			LinkEffectCache = LinkEffectIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureLinkEffectDescCacheIfNeeded()
	{
		if (LinkEffectDescCache == null)
		{
			LinkEffectDescCache = LinkEffectDescIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureLinkEffectDescParamCacheIfNeeded()
	{
		if (LinkEffectDescParamCache == null)
		{
			LinkEffectDescParamCache = LinkEffectDescParamIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureStarMapCacheIfNeeded()
	{
		if (StarMapCache == null)
		{
			StarMapCache = StarMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetBattleEffectFrozenDict()
	{
		EnsureBattleEffectCacheIfNeeded();
		return BattleEffectCache;
	}

	public FrozenDictionary<int, int> GetExploreEffectFrozenDict()
	{
		EnsureExploreEffectCacheIfNeeded();
		return ExploreEffectCache;
	}

	public FrozenDictionary<int, int> GetLinkEffectFrozenDict()
	{
		EnsureLinkEffectCacheIfNeeded();
		return LinkEffectCache;
	}

	public FrozenDictionary<int, string> GetLinkEffectDescFrozenDict()
	{
		EnsureLinkEffectDescCacheIfNeeded();
		return LinkEffectDescCache;
	}

	public FrozenDictionary<int, string> GetLinkEffectDescParamFrozenDict()
	{
		EnsureLinkEffectDescParamCacheIfNeeded();
		return LinkEffectDescParamCache;
	}

	public FrozenDictionary<int, int> GetStarMapFrozenDict()
	{
		EnsureStarMapCacheIfNeeded();
		return StarMapCache;
	}
}
