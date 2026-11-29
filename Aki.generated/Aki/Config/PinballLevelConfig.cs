using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PinballLevelConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ScoreLevelRewardCache;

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

	public int ShowRoleId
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

	public int Type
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

	public int PreLevelIdsLength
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

	public int FirstClearDropId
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

	public int InstId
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

	public string Name
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int StarCondLength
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

	public int RecommendRoleLength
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

	public int TrailRoleLength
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

	public string ScoreDesc
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ScoreLevelRewardLength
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

	public int LevelTime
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

	public int TowerNum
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

	public bool IsTowerBoss
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ScoreRatio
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

	public int MaxRevive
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

	public int FormationGroup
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

	public string FailTipsTxt
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelBg
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NextLevelId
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

	public int RecommendLevel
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

	public int AvgStyle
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

	public string FeverBarMaterialPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PinballLevelConfig GetRootAsPinballLevelConfig(ByteBuffer _bb)
	{
		return GetRootAsPinballLevelConfig(_bb, default);
	}

	public static PinballLevelConfig GetRootAsPinballLevelConfig(ByteBuffer _bb, PinballLevelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PinballLevelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PreLevelIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreLevelIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetPreLevelIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public int StarCond(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStarCondBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetStarCondArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int RecommendRole(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendRoleBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetRecommendRoleArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int TrailRole(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrailRoleBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetTrailRoleArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetScoreDescBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetScoreDescArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public DicIntInt? ScoreLevelReward(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetFailTipsTxtBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetFailTipsTxtArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelBgBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetLevelBgArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFeverBarMaterialPathBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetFeverBarMaterialPathArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public int[] PreLevelIds()
	{
		return GetPreLevelIdsArray();
	}

	public IEnumerable<int> PreLevelIdsIter()
	{
		int length = PreLevelIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreLevelIds(i);
		}
	}

	public int[] RecommendRole()
	{
		return GetRecommendRoleArray();
	}

	public IEnumerable<int> RecommendRoleIter()
	{
		int length = RecommendRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendRole(i);
		}
	}

	public Dictionary<int, int> ScoreLevelReward()
	{
		return ScoreLevelRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ScoreLevelRewardIter()
	{
		int length = ScoreLevelRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ScoreLevelReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] StarCond()
	{
		return GetStarCondArray();
	}

	public IEnumerable<int> StarCondIter()
	{
		int length = StarCondLength;
		for (int i = 0; i < length; i++)
		{
			yield return StarCond(i);
		}
	}

	public int[] TrailRole()
	{
		return GetTrailRoleArray();
	}

	public IEnumerable<int> TrailRoleIter()
	{
		int length = TrailRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrailRole(i);
		}
	}

	public int? GetScoreLevelReward(int key)
	{
		EnsureScoreLevelRewardCacheIfNeeded();
		if (!ScoreLevelRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureScoreLevelRewardCacheIfNeeded()
	{
		if (ScoreLevelRewardCache == null)
		{
			ScoreLevelRewardCache = ScoreLevelRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetScoreLevelRewardFrozenDict()
	{
		EnsureScoreLevelRewardCacheIfNeeded();
		return ScoreLevelRewardCache;
	}
}
