using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlShopEvt : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? Term2ItemIdCache;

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

	public int AddAttrLength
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

	public int Quality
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

	public string QualityBg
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

	public string QualityCircle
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

	public string Name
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

	public string Icon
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

	public int RecommendOccupationLength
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

	public bool IsShowTips
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int HyperLinkType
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

	public int Term2ItemIdLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoBrawlShopEvt GetRootAsDangoBrawlShopEvt(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlShopEvt(_bb, default);
	}

	public static DangoBrawlShopEvt GetRootAsDangoBrawlShopEvt(ByteBuffer _bb, DangoBrawlShopEvt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlShopEvt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ProAddEntry? AddAttr(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ProAddEntry).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetQualityBgBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetQualityBgArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQualityCircleBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetQualityCircleArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetIconArray()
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

	public int RecommendOccupation(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendOccupationBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetRecommendOccupationArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public DicIntInt? Term2ItemId(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ProAddEntry[] AddAttr()
	{
		return AddAttrIter().ToArray();
	}

	public IEnumerable<ProAddEntry> AddAttrIter()
	{
		int length = AddAttrLength;
		for (int i = 0; i < length; i++)
		{
			ProAddEntry? proAddEntry = AddAttr(i);
			if (proAddEntry.HasValue)
			{
				yield return proAddEntry.Value;
			}
		}
	}

	public int[] RecommendOccupation()
	{
		return GetRecommendOccupationArray();
	}

	public IEnumerable<int> RecommendOccupationIter()
	{
		int length = RecommendOccupationLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendOccupation(i);
		}
	}

	public Dictionary<int, int> Term2ItemId()
	{
		return Term2ItemIdIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> Term2ItemIdIter()
	{
		int length = Term2ItemIdLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Term2ItemId(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetTerm2ItemId(int key)
	{
		EnsureTerm2ItemIdCacheIfNeeded();
		if (!Term2ItemIdCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTerm2ItemIdCacheIfNeeded()
	{
		if (Term2ItemIdCache == null)
		{
			Term2ItemIdCache = Term2ItemIdIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetTerm2ItemIdFrozenDict()
	{
		EnsureTerm2ItemIdCacheIfNeeded();
		return Term2ItemIdCache;
	}
}
