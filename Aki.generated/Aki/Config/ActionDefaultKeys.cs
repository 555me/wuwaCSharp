using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActionDefaultKeys : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? CombinationFrancePcKeysCache;

	private FrozenDictionary<string, string>? CombinationGamepadKeysCache;

	private FrozenDictionary<string, string>? CombinationPcKeysCache;

	private FrozenDictionary<string, string>? CombinationThaiPcKeysCache;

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

	public string ActionName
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

	public int InputType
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

	public int PcKeysLength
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

	public int FrancePcKeysLength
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

	public int ThaiPcKeysLength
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

	public int GamepadKeysLength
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

	public int CombinationPcKeysLength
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

	public int CombinationFrancePcKeysLength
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

	public int CombinationThaiPcKeysLength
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

	public int CombinationGamepadKeysLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ActionDefaultKeys GetRootAsActionDefaultKeys(ByteBuffer _bb)
	{
		return GetRootAsActionDefaultKeys(_bb, default);
	}

	public static ActionDefaultKeys GetRootAsActionDefaultKeys(ByteBuffer _bb, ActionDefaultKeys obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActionDefaultKeys __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActionNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string PcKeys(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FrancePcKeys(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ThaiPcKeys(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string GamepadKeys(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicStringString? CombinationPcKeys(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? CombinationFrancePcKeys(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? CombinationThaiPcKeys(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? CombinationGamepadKeys(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> CombinationFrancePcKeys()
	{
		return CombinationFrancePcKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> CombinationFrancePcKeysIter()
	{
		int length = CombinationFrancePcKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = CombinationFrancePcKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> CombinationGamepadKeys()
	{
		return CombinationGamepadKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> CombinationGamepadKeysIter()
	{
		int length = CombinationGamepadKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = CombinationGamepadKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> CombinationPcKeys()
	{
		return CombinationPcKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> CombinationPcKeysIter()
	{
		int length = CombinationPcKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = CombinationPcKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> CombinationThaiPcKeys()
	{
		return CombinationThaiPcKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> CombinationThaiPcKeysIter()
	{
		int length = CombinationThaiPcKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = CombinationThaiPcKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string[] FrancePcKeys()
	{
		return FrancePcKeysIter().ToArray();
	}

	public IEnumerable<string> FrancePcKeysIter()
	{
		int length = FrancePcKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = FrancePcKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] GamepadKeys()
	{
		return GamepadKeysIter().ToArray();
	}

	public IEnumerable<string> GamepadKeysIter()
	{
		int length = GamepadKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = GamepadKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] PcKeys()
	{
		return PcKeysIter().ToArray();
	}

	public IEnumerable<string> PcKeysIter()
	{
		int length = PcKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = PcKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ThaiPcKeys()
	{
		return ThaiPcKeysIter().ToArray();
	}

	public IEnumerable<string> ThaiPcKeysIter()
	{
		int length = ThaiPcKeysLength;
		for (int i = 0; i < length; i++)
		{
			string text = ThaiPcKeys(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string? GetCombinationFrancePcKeys(string key)
	{
		EnsureCombinationFrancePcKeysCacheIfNeeded();
		if (!CombinationFrancePcKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetCombinationGamepadKeys(string key)
	{
		EnsureCombinationGamepadKeysCacheIfNeeded();
		if (!CombinationGamepadKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetCombinationPcKeys(string key)
	{
		EnsureCombinationPcKeysCacheIfNeeded();
		if (!CombinationPcKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetCombinationThaiPcKeys(string key)
	{
		EnsureCombinationThaiPcKeysCacheIfNeeded();
		if (!CombinationThaiPcKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureCombinationFrancePcKeysCacheIfNeeded()
	{
		if (CombinationFrancePcKeysCache == null)
		{
			CombinationFrancePcKeysCache = CombinationFrancePcKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureCombinationGamepadKeysCacheIfNeeded()
	{
		if (CombinationGamepadKeysCache == null)
		{
			CombinationGamepadKeysCache = CombinationGamepadKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureCombinationPcKeysCacheIfNeeded()
	{
		if (CombinationPcKeysCache == null)
		{
			CombinationPcKeysCache = CombinationPcKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureCombinationThaiPcKeysCacheIfNeeded()
	{
		if (CombinationThaiPcKeysCache == null)
		{
			CombinationThaiPcKeysCache = CombinationThaiPcKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetCombinationFrancePcKeysFrozenDict()
	{
		EnsureCombinationFrancePcKeysCacheIfNeeded();
		return CombinationFrancePcKeysCache;
	}

	public FrozenDictionary<string, string> GetCombinationGamepadKeysFrozenDict()
	{
		EnsureCombinationGamepadKeysCacheIfNeeded();
		return CombinationGamepadKeysCache;
	}

	public FrozenDictionary<string, string> GetCombinationPcKeysFrozenDict()
	{
		EnsureCombinationPcKeysCacheIfNeeded();
		return CombinationPcKeysCache;
	}

	public FrozenDictionary<string, string> GetCombinationThaiPcKeysFrozenDict()
	{
		EnsureCombinationThaiPcKeysCacheIfNeeded();
		return CombinationThaiPcKeysCache;
	}
}
