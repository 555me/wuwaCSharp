using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloroRanchActionType : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? Param1Cache;

	private FrozenDictionary<string, string>? Param2Cache;

	private FrozenDictionary<string, string>? Param3Cache;

	private FrozenDictionary<string, string>? Param4Cache;

	private FrozenDictionary<string, string>? Param5Cache;

	private FrozenDictionary<string, string>? Param6Cache;

	private FrozenDictionary<string, string>? Param7Cache;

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

	public int Param1Length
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

	public int Param2Length
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Param3Length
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

	public int Param4Length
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

	public int Param5Length
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Param6Length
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

	public int Param7Length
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FloroRanchActionType GetRootAsFloroRanchActionType(ByteBuffer _bb)
	{
		return GetRootAsFloroRanchActionType(_bb, default);
	}

	public static FloroRanchActionType GetRootAsFloroRanchActionType(ByteBuffer _bb, FloroRanchActionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloroRanchActionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringString? Param1(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? Param2(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? Param3(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? Param4(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? Param5(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? Param6(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? Param7(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> Param1()
	{
		return Param1Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param1Iter()
	{
		int length = Param1Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param1(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param2()
	{
		return Param2Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param2Iter()
	{
		int length = Param2Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param2(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param3()
	{
		return Param3Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param3Iter()
	{
		int length = Param3Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param3(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param4()
	{
		return Param4Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param4Iter()
	{
		int length = Param4Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param4(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param5()
	{
		return Param5Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param5Iter()
	{
		int length = Param5Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param5(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param6()
	{
		return Param6Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param6Iter()
	{
		int length = Param6Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param6(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> Param7()
	{
		return Param7Iter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> Param7Iter()
	{
		int length = Param7Length;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Param7(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetParam1(string key)
	{
		EnsureParam1CacheIfNeeded();
		if (!Param1Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam2(string key)
	{
		EnsureParam2CacheIfNeeded();
		if (!Param2Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam3(string key)
	{
		EnsureParam3CacheIfNeeded();
		if (!Param3Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam4(string key)
	{
		EnsureParam4CacheIfNeeded();
		if (!Param4Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam5(string key)
	{
		EnsureParam5CacheIfNeeded();
		if (!Param5Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam6(string key)
	{
		EnsureParam6CacheIfNeeded();
		if (!Param6Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetParam7(string key)
	{
		EnsureParam7CacheIfNeeded();
		if (!Param7Cache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureParam1CacheIfNeeded()
	{
		if (Param1Cache == null)
		{
			Param1Cache = Param1Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam2CacheIfNeeded()
	{
		if (Param2Cache == null)
		{
			Param2Cache = Param2Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam3CacheIfNeeded()
	{
		if (Param3Cache == null)
		{
			Param3Cache = Param3Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam4CacheIfNeeded()
	{
		if (Param4Cache == null)
		{
			Param4Cache = Param4Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam5CacheIfNeeded()
	{
		if (Param5Cache == null)
		{
			Param5Cache = Param5Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam6CacheIfNeeded()
	{
		if (Param6Cache == null)
		{
			Param6Cache = Param6Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam7CacheIfNeeded()
	{
		if (Param7Cache == null)
		{
			Param7Cache = Param7Iter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetParam1FrozenDict()
	{
		EnsureParam1CacheIfNeeded();
		return Param1Cache;
	}

	public FrozenDictionary<string, string> GetParam2FrozenDict()
	{
		EnsureParam2CacheIfNeeded();
		return Param2Cache;
	}

	public FrozenDictionary<string, string> GetParam3FrozenDict()
	{
		EnsureParam3CacheIfNeeded();
		return Param3Cache;
	}

	public FrozenDictionary<string, string> GetParam4FrozenDict()
	{
		EnsureParam4CacheIfNeeded();
		return Param4Cache;
	}

	public FrozenDictionary<string, string> GetParam5FrozenDict()
	{
		EnsureParam5CacheIfNeeded();
		return Param5Cache;
	}

	public FrozenDictionary<string, string> GetParam6FrozenDict()
	{
		EnsureParam6CacheIfNeeded();
		return Param6Cache;
	}

	public FrozenDictionary<string, string> GetParam7FrozenDict()
	{
		EnsureParam7CacheIfNeeded();
		return Param7Cache;
	}
}
