using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlActivity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? MainRoleSexChangeCache;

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

	public int DangoBrawlGridSizeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DangoBrawlSellDiscount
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

	public int HasteBpLimit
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

	public int ShopId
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

	public int LimitCoinId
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

	public int LimitCoinMax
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

	public int ScoreItemId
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

	public int MinLuckyCoinPer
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

	public int MaxLuckyCoinPer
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

	public int BenchItemLimit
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

	public int BuffLimit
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

	public int DefaultUnlockRoleIdLength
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

	public int VisionSkinItemId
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

	public int LimitScoreRewardId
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

	public int RecommendQuestId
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

	public int RecommendQuestNodeId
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

	public int RecommendQuestCondition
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

	public string RecommendQuestLabel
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

	public int MainRoleListLength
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

	public int MainRoleSexChangeLength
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

	public int DamageTxtNormal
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

	public int DamageTxtHeal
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

	public int DamageTxtShield
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DamageTxtLifeSteal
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

	public int CoinText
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

	public int ShopTipsTalkGapTime
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShopWeaponTalkQuality
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StartFightDuringTime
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

	public int HpChangeColor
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoBrawlActivity GetRootAsDangoBrawlActivity(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlActivity(_bb, default);
	}

	public static DangoBrawlActivity GetRootAsDangoBrawlActivity(ByteBuffer _bb, DangoBrawlActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DangoBrawlGridSize(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDangoBrawlGridSizeBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetDangoBrawlGridSizeArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int DefaultUnlockRoleId(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultUnlockRoleIdBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetDefaultUnlockRoleIdArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public Span<byte> GetRecommendQuestLabelBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetRecommendQuestLabelArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public int MainRoleList(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainRoleListBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetMainRoleListArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public DicIntInt? MainRoleSexChange(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] DangoBrawlGridSize()
	{
		return GetDangoBrawlGridSizeArray();
	}

	public IEnumerable<int> DangoBrawlGridSizeIter()
	{
		int length = DangoBrawlGridSizeLength;
		for (int i = 0; i < length; i++)
		{
			yield return DangoBrawlGridSize(i);
		}
	}

	public int[] DefaultUnlockRoleId()
	{
		return GetDefaultUnlockRoleIdArray();
	}

	public IEnumerable<int> DefaultUnlockRoleIdIter()
	{
		int length = DefaultUnlockRoleIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return DefaultUnlockRoleId(i);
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

	public int? GetMainRoleSexChange(int key)
	{
		EnsureMainRoleSexChangeCacheIfNeeded();
		if (!MainRoleSexChangeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureMainRoleSexChangeCacheIfNeeded()
	{
		if (MainRoleSexChangeCache == null)
		{
			MainRoleSexChangeCache = MainRoleSexChangeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetMainRoleSexChangeFrozenDict()
	{
		EnsureMainRoleSexChangeCacheIfNeeded();
		return MainRoleSexChangeCache;
	}
}
