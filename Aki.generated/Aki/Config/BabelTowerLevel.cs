using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BabelTowerLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? MonstMaxLifeAddRatioCache;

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

	public int InstId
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

	public int MonstMaxLifeAddRatioLength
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

	public bool IsDifficult
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string NameText
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DesText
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

	public string LevelDesText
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

	public string BossNameText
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

	public string Texture
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BossTexture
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

	public string BossTitleTexture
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

	public int OpenDay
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

	public int FixBabelDeTermdsLength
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

	public int OptionalBabelBuffLength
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

	public int OptionalBabelBuffNum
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

	public int PassStar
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

	public int ReviveStar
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

	public int ReviveBuffId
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

	public int BabelTowerDeTermMutexArrayLength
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

	public int UnRecommendRoleListLength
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

	public int RecommendBuffLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BabelTowerLevel GetRootAsBabelTowerLevel(ByteBuffer _bb)
	{
		return GetRootAsBabelTowerLevel(_bb, default);
	}

	public static BabelTowerLevel GetRootAsBabelTowerLevel(ByteBuffer _bb, BabelTowerLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BabelTowerLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? MonstMaxLifeAddRatio(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetNameTextBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameTextArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDesTextBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDesTextArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDesTextBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetLevelDesTextArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBossNameTextBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBossNameTextArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextureBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTextureArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBossTextureBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBossTextureArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBossTitleTextureBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBossTitleTextureArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public int FixBabelDeTermds(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFixBabelDeTermdsBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetFixBabelDeTermdsArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int OptionalBabelBuff(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOptionalBabelBuffBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetOptionalBabelBuffArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int BabelTowerDeTermMutexArray(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBabelTowerDeTermMutexArrayBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetBabelTowerDeTermMutexArrayArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int UnRecommendRoleList(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnRecommendRoleListBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetUnRecommendRoleListArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public int RecommendBuff(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendBuffBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetRecommendBuffArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public int[] BabelTowerDeTermMutexArray()
	{
		return GetBabelTowerDeTermMutexArrayArray();
	}

	public IEnumerable<int> BabelTowerDeTermMutexArrayIter()
	{
		int length = BabelTowerDeTermMutexArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return BabelTowerDeTermMutexArray(i);
		}
	}

	public int[] FixBabelDeTermds()
	{
		return GetFixBabelDeTermdsArray();
	}

	public IEnumerable<int> FixBabelDeTermdsIter()
	{
		int length = FixBabelDeTermdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return FixBabelDeTermds(i);
		}
	}

	public Dictionary<int, int> MonstMaxLifeAddRatio()
	{
		return MonstMaxLifeAddRatioIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MonstMaxLifeAddRatioIter()
	{
		int length = MonstMaxLifeAddRatioLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MonstMaxLifeAddRatio(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] OptionalBabelBuff()
	{
		return GetOptionalBabelBuffArray();
	}

	public IEnumerable<int> OptionalBabelBuffIter()
	{
		int length = OptionalBabelBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return OptionalBabelBuff(i);
		}
	}

	public int[] RecommendBuff()
	{
		return GetRecommendBuffArray();
	}

	public IEnumerable<int> RecommendBuffIter()
	{
		int length = RecommendBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendBuff(i);
		}
	}

	public int[] UnRecommendRoleList()
	{
		return GetUnRecommendRoleListArray();
	}

	public IEnumerable<int> UnRecommendRoleListIter()
	{
		int length = UnRecommendRoleListLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnRecommendRoleList(i);
		}
	}

	public int? GetMonstMaxLifeAddRatio(int key)
	{
		EnsureMonstMaxLifeAddRatioCacheIfNeeded();
		if (!MonstMaxLifeAddRatioCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureMonstMaxLifeAddRatioCacheIfNeeded()
	{
		if (MonstMaxLifeAddRatioCache == null)
		{
			MonstMaxLifeAddRatioCache = MonstMaxLifeAddRatioIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetMonstMaxLifeAddRatioFrozenDict()
	{
		EnsureMonstMaxLifeAddRatioCacheIfNeeded();
		return MonstMaxLifeAddRatioCache;
	}
}
