using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloroRanchTechEffect : IFlatbufferObject
{
	private Table __p;

	private Dictionary<string, string>? Param1Cache;

	private Dictionary<string, string>? Param2Cache;

	private Dictionary<string, string>? Param3Cache;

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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FloroRanchTechEffect GetRootAsFloroRanchTechEffect(ByteBuffer _bb)
	{
		return GetRootAsFloroRanchTechEffect(_bb, default);
	}

	public static FloroRanchTechEffect GetRootAsFloroRanchTechEffect(ByteBuffer _bb, FloroRanchTechEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloroRanchTechEffect __assign(int _i, ByteBuffer _bb)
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

	private void EnsureParam1CacheIfNeeded()
	{
		if (Param1Cache == null)
		{
			Param1Cache = Param1Iter().ToDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam2CacheIfNeeded()
	{
		if (Param2Cache == null)
		{
			Param2Cache = Param2Iter().ToDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureParam3CacheIfNeeded()
	{
		if (Param3Cache == null)
		{
			Param3Cache = Param3Iter().ToDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}
}
