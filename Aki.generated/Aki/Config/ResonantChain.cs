using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ResonantChain : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ActivateConsumeCache;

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

	public int GroupId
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

	public int GroupIndex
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

	public int NodeType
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

	public string NodeIndex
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

	public string NodeName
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

	public string AttributesDescription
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

	public string BgDescription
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

	public int BuffIdsLength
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

	public int AddPropLength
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

	public int ActivateConsumeLength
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

	public int AttributesDescriptionParamsLength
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

	public string NodeIcon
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ResonantChain GetRootAsResonantChain(ByteBuffer _bb)
	{
		return GetRootAsResonantChain(_bb, default);
	}

	public static ResonantChain GetRootAsResonantChain(ByteBuffer _bb, ResonantChain obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ResonantChain __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNodeIndexBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNodeIndexArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNodeNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNodeNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(20);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(20, 8));
	}

	public long[] GetBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(20) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public ConfigPropValue? AddProp(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ActivateConsume(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string AttributesDescriptionParams(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetNodeIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetNodeIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> ActivateConsume()
	{
		return ActivateConsumeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ActivateConsumeIter()
	{
		int length = ActivateConsumeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ActivateConsume(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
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

	public string[] AttributesDescriptionParams()
	{
		return AttributesDescriptionParamsIter().ToArray();
	}

	public IEnumerable<string> AttributesDescriptionParamsIter()
	{
		int length = AttributesDescriptionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = AttributesDescriptionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] BuffIds()
	{
		return GetBuffIdsArray();
	}

	public IEnumerable<long> BuffIdsIter()
	{
		int length = BuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIds(i);
		}
	}

	public int? GetActivateConsume(int key)
	{
		EnsureActivateConsumeCacheIfNeeded();
		if (!ActivateConsumeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureActivateConsumeCacheIfNeeded()
	{
		if (ActivateConsumeCache == null)
		{
			ActivateConsumeCache = ActivateConsumeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetActivateConsumeFrozenDict()
	{
		EnsureActivateConsumeCacheIfNeeded();
		return ActivateConsumeCache;
	}
}
