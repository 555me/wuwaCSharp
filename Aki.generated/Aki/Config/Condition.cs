using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Condition : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? LimitParamsCache;

	private FrozenDictionary<string, string>? LimitParamsOpeCache;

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

	public string Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NeedNum
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LimitParamsLength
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

	public int LimitParamsOpeLength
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

	public bool IsClient
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Description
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

	public int AccessId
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

	public int ContainingCheckLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Condition GetRootAsCondition(ByteBuffer _bb)
	{
		return GetRootAsCondition(_bb, default);
	}

	public static Condition GetRootAsCondition(ByteBuffer _bb, Condition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Condition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicStringString? LimitParams(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? LimitParamsOpe(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int ContainingCheck(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetContainingCheckBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetContainingCheckArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int[] ContainingCheck()
	{
		return GetContainingCheckArray();
	}

	public IEnumerable<int> ContainingCheckIter()
	{
		int length = ContainingCheckLength;
		for (int i = 0; i < length; i++)
		{
			yield return ContainingCheck(i);
		}
	}

	public Dictionary<string, string> LimitParams()
	{
		return LimitParamsIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> LimitParamsIter()
	{
		int length = LimitParamsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = LimitParams(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> LimitParamsOpe()
	{
		return LimitParamsOpeIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> LimitParamsOpeIter()
	{
		int length = LimitParamsOpeLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = LimitParamsOpe(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetLimitParams(string key)
	{
		EnsureLimitParamsCacheIfNeeded();
		if (!LimitParamsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetLimitParamsOpe(string key)
	{
		EnsureLimitParamsOpeCacheIfNeeded();
		if (!LimitParamsOpeCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureLimitParamsCacheIfNeeded()
	{
		if (LimitParamsCache == null)
		{
			LimitParamsCache = LimitParamsIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureLimitParamsOpeCacheIfNeeded()
	{
		if (LimitParamsOpeCache == null)
		{
			LimitParamsOpeCache = LimitParamsOpeIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetLimitParamsFrozenDict()
	{
		EnsureLimitParamsCacheIfNeeded();
		return LimitParamsCache;
	}

	public FrozenDictionary<string, string> GetLimitParamsOpeFrozenDict()
	{
		EnsureLimitParamsOpeCacheIfNeeded();
		return LimitParamsOpeCache;
	}
}
