using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoStructure : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, float>? InheritScaleCache;

	private FrozenDictionary<int, int>? InheritSourceCache;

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

	public int BasicProperty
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

	public int TemplateId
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

	public int SimpleCombatSubtypeId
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

	public int DeathrattlesLength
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

	public string Type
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

	public string Param1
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

	public string Param2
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

	public string Param3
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

	public string Param4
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

	public string Param5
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

	public string Param6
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

	public int InheritScaleLength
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

	public int InheritSourceLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoStructure GetRootAsKurotatoStructure(ByteBuffer _bb)
	{
		return GetRootAsKurotatoStructure(_bb, default);
	}

	public static KurotatoStructure GetRootAsKurotatoStructure(ByteBuffer _bb, KurotatoStructure obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoStructure __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Deathrattles(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDeathrattlesBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetDeathrattlesArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParam1Bytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetParam1Array()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParam2Bytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetParam2Array()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParam3Bytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetParam3Array()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParam4Bytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetParam4Array()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParam5Bytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetParam5Array()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetParam6Bytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetParam6Array()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public DicIntFloat? InheritScale(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntFloat).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? InheritSource(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] Deathrattles()
	{
		return GetDeathrattlesArray();
	}

	public IEnumerable<int> DeathrattlesIter()
	{
		int length = DeathrattlesLength;
		for (int i = 0; i < length; i++)
		{
			yield return Deathrattles(i);
		}
	}

	public Dictionary<int, float> InheritScale()
	{
		return InheritScaleIter().ToDictionary((DicIntFloat element) => element.Key, (DicIntFloat element) => element.Value);
	}

	public IEnumerable<DicIntFloat> InheritScaleIter()
	{
		int length = InheritScaleLength;
		for (int i = 0; i < length; i++)
		{
			DicIntFloat? dicIntFloat = InheritScale(i);
			if (dicIntFloat.HasValue)
			{
				yield return dicIntFloat.Value;
			}
		}
	}

	public Dictionary<int, int> InheritSource()
	{
		return InheritSourceIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> InheritSourceIter()
	{
		int length = InheritSourceLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = InheritSource(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public float? GetInheritScale(int key)
	{
		EnsureInheritScaleCacheIfNeeded();
		if (!InheritScaleCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetInheritSource(int key)
	{
		EnsureInheritSourceCacheIfNeeded();
		if (!InheritSourceCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureInheritScaleCacheIfNeeded()
	{
		if (InheritScaleCache == null)
		{
			InheritScaleCache = InheritScaleIter().ToFrozenDictionary((DicIntFloat kvp) => kvp.Key, (DicIntFloat kvp) => kvp.Value);
		}
	}

	private void EnsureInheritSourceCacheIfNeeded()
	{
		if (InheritSourceCache == null)
		{
			InheritSourceCache = InheritSourceIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, float> GetInheritScaleFrozenDict()
	{
		EnsureInheritScaleCacheIfNeeded();
		return InheritScaleCache;
	}

	public FrozenDictionary<int, int> GetInheritSourceFrozenDict()
	{
		EnsureInheritSourceCacheIfNeeded();
		return InheritSourceCache;
	}
}
