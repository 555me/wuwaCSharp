using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueWeeklyCycle : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, long>? BattleBuffIdMapCache;

	private FrozenDictionary<int, int>? BlackFlowerCostCache;

	private FrozenDictionary<int, int>? DiffCache;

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

	public int LoopId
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

	public int TimeId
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

	public int DiffLength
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

	public int MapMark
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

	public int QuestId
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

	public int EntranceId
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

	public int InstId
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

	public int RecommendedRoleLength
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

	public int ScoreRate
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

	public string RoguelikeRoomFloatTipsSpecialIcon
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

	public int BlackFlowerCostLength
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

	public int BlackFlowerAward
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

	public int GoldItemId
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

	public string CycleName
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ViewBackground
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BuffIcon
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BuffPR
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BuffDesc
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BuffDescParamLength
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

	public int HelpId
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

	public int BlackFlowerHelpId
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

	public int BaseScore
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 4000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxScore
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LinkId
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BattleBuffIdMapLength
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

	public long BattleBuffId
	{
		get
		{
			int num = __p.__offset(58);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueWeeklyCycle GetRootAsRogueWeeklyCycle(ByteBuffer _bb)
	{
		return GetRootAsRogueWeeklyCycle(_bb, default);
	}

	public static RogueWeeklyCycle GetRootAsRogueWeeklyCycle(ByteBuffer _bb, RogueWeeklyCycle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueWeeklyCycle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Diff(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int RecommendedRole(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendedRoleBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetRecommendedRoleArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public Span<byte> GetRoguelikeRoomFloatTipsSpecialIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetRoguelikeRoomFloatTipsSpecialIconArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public DicIntInt? BlackFlowerCost(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetCycleNameBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetCycleNameArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetViewBackgroundBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetViewBackgroundArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetBuffIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffDescBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetBuffDescArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public string BuffDescParam(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntLong54? BattleBuffIdMap(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntLong54).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, long> BattleBuffIdMap()
	{
		return BattleBuffIdMapIter().ToDictionary((DicIntLong54 element) => element.Key, (DicIntLong54 element) => element.Value);
	}

	public IEnumerable<DicIntLong54> BattleBuffIdMapIter()
	{
		int length = BattleBuffIdMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntLong54? dicIntLong = BattleBuffIdMap(i);
			if (dicIntLong.HasValue)
			{
				yield return dicIntLong.Value;
			}
		}
	}

	public Dictionary<int, int> BlackFlowerCost()
	{
		return BlackFlowerCostIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BlackFlowerCostIter()
	{
		int length = BlackFlowerCostLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BlackFlowerCost(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public string[] BuffDescParam()
	{
		return BuffDescParamIter().ToArray();
	}

	public IEnumerable<string> BuffDescParamIter()
	{
		int length = BuffDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> Diff()
	{
		return DiffIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DiffIter()
	{
		int length = DiffLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Diff(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RecommendedRole()
	{
		return GetRecommendedRoleArray();
	}

	public IEnumerable<int> RecommendedRoleIter()
	{
		int length = RecommendedRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendedRole(i);
		}
	}

	public long? GetBattleBuffIdMap(int key)
	{
		EnsureBattleBuffIdMapCacheIfNeeded();
		if (!BattleBuffIdMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetBlackFlowerCost(int key)
	{
		EnsureBlackFlowerCostCacheIfNeeded();
		if (!BlackFlowerCostCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetDiff(int key)
	{
		EnsureDiffCacheIfNeeded();
		if (!DiffCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBattleBuffIdMapCacheIfNeeded()
	{
		if (BattleBuffIdMapCache == null)
		{
			BattleBuffIdMapCache = BattleBuffIdMapIter().ToFrozenDictionary((DicIntLong54 kvp) => kvp.Key, (DicIntLong54 kvp) => kvp.Value);
		}
	}

	private void EnsureBlackFlowerCostCacheIfNeeded()
	{
		if (BlackFlowerCostCache == null)
		{
			BlackFlowerCostCache = BlackFlowerCostIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureDiffCacheIfNeeded()
	{
		if (DiffCache == null)
		{
			DiffCache = DiffIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, long> GetBattleBuffIdMapFrozenDict()
	{
		EnsureBattleBuffIdMapCacheIfNeeded();
		return BattleBuffIdMapCache;
	}

	public FrozenDictionary<int, int> GetBlackFlowerCostFrozenDict()
	{
		EnsureBlackFlowerCostCacheIfNeeded();
		return BlackFlowerCostCache;
	}

	public FrozenDictionary<int, int> GetDiffFrozenDict()
	{
		EnsureDiffCacheIfNeeded();
		return DiffCache;
	}
}
