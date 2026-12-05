using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AccessPath : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? FunctionOpenCheckMapCache;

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

	public int Type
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

	public int SkipName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Val1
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

	public string Val2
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

	public string Val3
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

	public int FunctionOpenCheckMapLength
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

	public int SortIndex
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

	public string Description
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

	public int ClientConditionLength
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

	public string PathValue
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AccessPath GetRootAsAccessPath(ByteBuffer _bb)
	{
		return GetRootAsAccessPath(_bb, default);
	}

	public static AccessPath GetRootAsAccessPath(ByteBuffer _bb, AccessPath obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AccessPath __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVal1Bytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetVal1Array()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVal2Bytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetVal2Array()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVal3Bytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetVal3Array()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public DicIntString? FunctionOpenCheckMap(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public int ClientCondition(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetClientConditionBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetClientConditionArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public Span<byte> GetPathValueBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetPathValueArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public int[] ClientCondition()
	{
		return GetClientConditionArray();
	}

	public IEnumerable<int> ClientConditionIter()
	{
		int length = ClientConditionLength;
		for (int i = 0; i < length; i++)
		{
			yield return ClientCondition(i);
		}
	}

	public Dictionary<int, string> FunctionOpenCheckMap()
	{
		return FunctionOpenCheckMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> FunctionOpenCheckMapIter()
	{
		int length = FunctionOpenCheckMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = FunctionOpenCheckMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetFunctionOpenCheckMap(int key)
	{
		EnsureFunctionOpenCheckMapCacheIfNeeded();
		if (!FunctionOpenCheckMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFunctionOpenCheckMapCacheIfNeeded()
	{
		if (FunctionOpenCheckMapCache == null)
		{
			FunctionOpenCheckMapCache = FunctionOpenCheckMapIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetFunctionOpenCheckMapFrozenDict()
	{
		EnsureFunctionOpenCheckMapCacheIfNeeded();
		return FunctionOpenCheckMapCache;
	}
}
