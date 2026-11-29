using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AbyssItem : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? AddTagCache;

	private FrozenDictionary<int, int>? CertainTagCache;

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

	public int SlotType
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

	public int QualityId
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

	public int BelongLittleRole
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

	public string PassiveBuffShowName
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

	public string PassiveBuffShowDesc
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

	public int LevelDescStrArrayLength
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

	public int AbyssBuffLength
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

	public int AbyssPhantomBuffLength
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

	public int PropLength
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

	public string AttributesDescription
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

	public int AddTagLength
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

	public int CertainTagLength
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

	public int AddPropLength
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

	public string Name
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

	public string TypeDescription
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

	public string BgDescription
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

	public string Icon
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

	public string IconMiddle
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

	public string IconSmall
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

	public string Mesh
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AbyssItem GetRootAsAbyssItem(ByteBuffer _bb)
	{
		return GetRootAsAbyssItem(_bb, default);
	}

	public static AbyssItem GetRootAsAbyssItem(ByteBuffer _bb, AbyssItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AbyssItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPassiveBuffShowNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetPassiveBuffShowNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPassiveBuffShowDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetPassiveBuffShowDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public StringArray? LevelDescStrArray(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(StringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public long AbyssBuff(int j)
	{
		int num = __p.__offset(20);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetAbyssBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(20, 8));
	}

	public long[] GetAbyssBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(20) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long AbyssPhantomBuff(int j)
	{
		int num = __p.__offset(22);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetAbyssPhantomBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(22, 8));
	}

	public long[] GetAbyssPhantomBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(22) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public ConfigPropValue? Prop(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public DicIntInt? AddTag(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? CertainTag(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ConfigPropValue? AddProp(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public long[] AbyssBuff()
	{
		return GetAbyssBuffArray();
	}

	public IEnumerable<long> AbyssBuffIter()
	{
		int length = AbyssBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return AbyssBuff(i);
		}
	}

	public long[] AbyssPhantomBuff()
	{
		return GetAbyssPhantomBuffArray();
	}

	public IEnumerable<long> AbyssPhantomBuffIter()
	{
		int length = AbyssPhantomBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return AbyssPhantomBuff(i);
		}
	}

	public ConfigPropValue[] AddProp()
	{
		return AddPropIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> AddPropIter()
	{
		int length = AddPropLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = AddProp(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}

	public Dictionary<int, int> AddTag()
	{
		return AddTagIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AddTagIter()
	{
		int length = AddTagLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AddTag(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> CertainTag()
	{
		return CertainTagIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> CertainTagIter()
	{
		int length = CertainTagLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = CertainTag(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public StringArray[] LevelDescStrArray()
	{
		return LevelDescStrArrayIter().ToArray();
	}

	public IEnumerable<StringArray> LevelDescStrArrayIter()
	{
		int length = LevelDescStrArrayLength;
		for (int i = 0; i < length; i++)
		{
			StringArray? stringArray = LevelDescStrArray(i);
			if (stringArray.HasValue)
			{
				yield return stringArray.Value;
			}
		}
	}

	public ConfigPropValue[] Prop()
	{
		return PropIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> PropIter()
	{
		int length = PropLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = Prop(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}

	public int? GetAddTag(int key)
	{
		EnsureAddTagCacheIfNeeded();
		if (!AddTagCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetCertainTag(int key)
	{
		EnsureCertainTagCacheIfNeeded();
		if (!CertainTagCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAddTagCacheIfNeeded()
	{
		if (AddTagCache == null)
		{
			AddTagCache = AddTagIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureCertainTagCacheIfNeeded()
	{
		if (CertainTagCache == null)
		{
			CertainTagCache = CertainTagIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetAddTagFrozenDict()
	{
		EnsureAddTagCacheIfNeeded();
		return AddTagCache;
	}

	public FrozenDictionary<int, int> GetCertainTagFrozenDict()
	{
		EnsureCertainTagCacheIfNeeded();
		return CertainTagCache;
	}
}
