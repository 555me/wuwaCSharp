using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlChallenge : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RecommendQualityCache;

	private FrozenDictionary<int, int>? ShopDiscountCache;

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

	public int PreChallenge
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

	public string SimpleName
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SelIcon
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

	public string BgNumIcon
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

	public string Desc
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

	public int FirstClearDropId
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

	public int UnlockRoleIdLength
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

	public int RecommendRoleIdLength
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

	public int BgStyle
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

	public int Mode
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

	public int SpineAtlasPathsLength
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

	public int SpineSkeletonDataPathsLength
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

	public int SpineNormalAnimsLength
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

	public int SpineLoopAnimsLength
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

	public string AdventureRoleIcon1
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

	public string AdventureRoleIcon2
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

	public string EnvirDesc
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

	public string PassCondDesc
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

	public string UnlockCondDesc
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int InstanceId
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

	public int WinCount
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HpCount
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoundListLength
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

	public int DefaultRoleId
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

	public int ShopRefreshCostId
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

	public int FatigueConfigLength
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AdditionRound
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

	public int ShopDiscountLength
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

	public int RecommendQualityLength
	{
		get
		{
			int num = __p.__offset(68);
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

	public static DangoBrawlChallenge GetRootAsDangoBrawlChallenge(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlChallenge(_bb, default);
	}

	public static DangoBrawlChallenge GetRootAsDangoBrawlChallenge(ByteBuffer _bb, DangoBrawlChallenge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlChallenge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSimpleNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSimpleNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSelIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSelIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgNumIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBgNumIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public int UnlockRoleId(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockRoleIdBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetUnlockRoleIdArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int RecommendRoleId(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendRoleIdBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetRecommendRoleIdArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public string SpineAtlasPaths(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SpineSkeletonDataPaths(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SpineNormalAnims(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SpineLoopAnims(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetAdventureRoleIcon1Bytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetAdventureRoleIcon1Array()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAdventureRoleIcon2Bytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetAdventureRoleIcon2Array()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnvirDescBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetEnvirDescArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPassCondDescBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetPassCondDescArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockCondDescBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetUnlockCondDescArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public int RoundList(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoundListBytes()
	{
		return __p.__vector_as_span<int>(56, 4);
	}

	public int[] GetRoundListArray()
	{
		return __p.__vector_as_array<int>(56) ?? Array.Empty<int>();
	}

	public int FatigueConfig(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFatigueConfigBytes()
	{
		return __p.__vector_as_span<int>(62, 4);
	}

	public int[] GetFatigueConfigArray()
	{
		return __p.__vector_as_array<int>(62) ?? Array.Empty<int>();
	}

	public DicIntInt? ShopDiscount(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RecommendQuality(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] FatigueConfig()
	{
		return GetFatigueConfigArray();
	}

	public IEnumerable<int> FatigueConfigIter()
	{
		int length = FatigueConfigLength;
		for (int i = 0; i < length; i++)
		{
			yield return FatigueConfig(i);
		}
	}

	public Dictionary<int, int> RecommendQuality()
	{
		return RecommendQualityIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RecommendQualityIter()
	{
		int length = RecommendQualityLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RecommendQuality(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RecommendRoleId()
	{
		return GetRecommendRoleIdArray();
	}

	public IEnumerable<int> RecommendRoleIdIter()
	{
		int length = RecommendRoleIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendRoleId(i);
		}
	}

	public int[] RoundList()
	{
		return GetRoundListArray();
	}

	public IEnumerable<int> RoundListIter()
	{
		int length = RoundListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoundList(i);
		}
	}

	public Dictionary<int, int> ShopDiscount()
	{
		return ShopDiscountIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ShopDiscountIter()
	{
		int length = ShopDiscountLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ShopDiscount(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public string[] SpineAtlasPaths()
	{
		return SpineAtlasPathsIter().ToArray();
	}

	public IEnumerable<string> SpineAtlasPathsIter()
	{
		int length = SpineAtlasPathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpineAtlasPaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SpineLoopAnims()
	{
		return SpineLoopAnimsIter().ToArray();
	}

	public IEnumerable<string> SpineLoopAnimsIter()
	{
		int length = SpineLoopAnimsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpineLoopAnims(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SpineNormalAnims()
	{
		return SpineNormalAnimsIter().ToArray();
	}

	public IEnumerable<string> SpineNormalAnimsIter()
	{
		int length = SpineNormalAnimsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpineNormalAnims(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SpineSkeletonDataPaths()
	{
		return SpineSkeletonDataPathsIter().ToArray();
	}

	public IEnumerable<string> SpineSkeletonDataPathsIter()
	{
		int length = SpineSkeletonDataPathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpineSkeletonDataPaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] UnlockRoleId()
	{
		return GetUnlockRoleIdArray();
	}

	public IEnumerable<int> UnlockRoleIdIter()
	{
		int length = UnlockRoleIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockRoleId(i);
		}
	}

	public int? GetRecommendQuality(int key)
	{
		EnsureRecommendQualityCacheIfNeeded();
		if (!RecommendQualityCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetShopDiscount(int key)
	{
		EnsureShopDiscountCacheIfNeeded();
		if (!ShopDiscountCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureRecommendQualityCacheIfNeeded()
	{
		if (RecommendQualityCache == null)
		{
			RecommendQualityCache = RecommendQualityIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureShopDiscountCacheIfNeeded()
	{
		if (ShopDiscountCache == null)
		{
			ShopDiscountCache = ShopDiscountIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRecommendQualityFrozenDict()
	{
		EnsureRecommendQualityCacheIfNeeded();
		return RecommendQualityCache;
	}

	public FrozenDictionary<int, int> GetShopDiscountFrozenDict()
	{
		EnsureShopDiscountCacheIfNeeded();
		return ShopDiscountCache;
	}
}
