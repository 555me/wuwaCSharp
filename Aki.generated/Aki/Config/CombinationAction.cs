using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CombinationAction : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? FrancePcKeysCache;

	private FrozenDictionary<string, string>? GamepadKeysCache;

	private FrozenDictionary<int, int>? GamepadVersionMapCache;

	private FrozenDictionary<int, int>? KeyboardVersionMapCache;

	private FrozenDictionary<string, string>? PcKeysCache;

	private FrozenDictionary<string, string>? ThaiPcKeysCache;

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

	public int ActionType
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

	public string InputTag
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

	public int ExclusiveType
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

	public int ExclusiveTypeListLength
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

	public int PcKeysLength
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

	public int FrancePcKeysLength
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

	public int ThaiPcKeysLength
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

	public int GamepadKeysLength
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

	public int SecondaryKeyValidTime
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string MobileIconPath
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

	public string DisplayName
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

	public int KeyboardVersionMapLength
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

	public int GamepadVersionMapLength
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

	public int BlockInputLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CombinationAction GetRootAsCombinationAction(ByteBuffer _bb)
	{
		return GetRootAsCombinationAction(_bb, default);
	}

	public static CombinationAction GetRootAsCombinationAction(ByteBuffer _bb, CombinationAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CombinationAction __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetInputTagBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetInputTagArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int ExclusiveTypeList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExclusiveTypeListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetExclusiveTypeListArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public DicStringString? PcKeys(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? FrancePcKeys(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? ThaiPcKeys(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? GamepadKeys(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetMobileIconPathBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetMobileIconPathArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDisplayNameBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetDisplayNameArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public DicIntInt? KeyboardVersionMap(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? GamepadVersionMap(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string BlockInput(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] BlockInput()
	{
		return BlockInputIter().ToArray();
	}

	public IEnumerable<string> BlockInputIter()
	{
		int length = BlockInputLength;
		for (int i = 0; i < length; i++)
		{
			string text = BlockInput(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExclusiveTypeList()
	{
		return GetExclusiveTypeListArray();
	}

	public IEnumerable<int> ExclusiveTypeListIter()
	{
		int length = ExclusiveTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExclusiveTypeList(i);
		}
	}

	public Dictionary<string, string> FrancePcKeys()
	{
		return FrancePcKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> FrancePcKeysIter()
	{
		int length = FrancePcKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = FrancePcKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> GamepadKeys()
	{
		return GamepadKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> GamepadKeysIter()
	{
		int length = GamepadKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = GamepadKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<int, int> GamepadVersionMap()
	{
		return GamepadVersionMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> GamepadVersionMapIter()
	{
		int length = GamepadVersionMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = GamepadVersionMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> KeyboardVersionMap()
	{
		return KeyboardVersionMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> KeyboardVersionMapIter()
	{
		int length = KeyboardVersionMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = KeyboardVersionMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<string, string> PcKeys()
	{
		return PcKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> PcKeysIter()
	{
		int length = PcKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = PcKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> ThaiPcKeys()
	{
		return ThaiPcKeysIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> ThaiPcKeysIter()
	{
		int length = ThaiPcKeysLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = ThaiPcKeys(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetFrancePcKeys(string key)
	{
		EnsureFrancePcKeysCacheIfNeeded();
		if (!FrancePcKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetGamepadKeys(string key)
	{
		EnsureGamepadKeysCacheIfNeeded();
		if (!GamepadKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetGamepadVersionMap(int key)
	{
		EnsureGamepadVersionMapCacheIfNeeded();
		if (!GamepadVersionMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetKeyboardVersionMap(int key)
	{
		EnsureKeyboardVersionMapCacheIfNeeded();
		if (!KeyboardVersionMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetPcKeys(string key)
	{
		EnsurePcKeysCacheIfNeeded();
		if (!PcKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetThaiPcKeys(string key)
	{
		EnsureThaiPcKeysCacheIfNeeded();
		if (!ThaiPcKeysCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFrancePcKeysCacheIfNeeded()
	{
		if (FrancePcKeysCache == null)
		{
			FrancePcKeysCache = FrancePcKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureGamepadKeysCacheIfNeeded()
	{
		if (GamepadKeysCache == null)
		{
			GamepadKeysCache = GamepadKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureGamepadVersionMapCacheIfNeeded()
	{
		if (GamepadVersionMapCache == null)
		{
			GamepadVersionMapCache = GamepadVersionMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureKeyboardVersionMapCacheIfNeeded()
	{
		if (KeyboardVersionMapCache == null)
		{
			KeyboardVersionMapCache = KeyboardVersionMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePcKeysCacheIfNeeded()
	{
		if (PcKeysCache == null)
		{
			PcKeysCache = PcKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureThaiPcKeysCacheIfNeeded()
	{
		if (ThaiPcKeysCache == null)
		{
			ThaiPcKeysCache = ThaiPcKeysIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetFrancePcKeysFrozenDict()
	{
		EnsureFrancePcKeysCacheIfNeeded();
		return FrancePcKeysCache;
	}

	public FrozenDictionary<string, string> GetGamepadKeysFrozenDict()
	{
		EnsureGamepadKeysCacheIfNeeded();
		return GamepadKeysCache;
	}

	public FrozenDictionary<int, int> GetGamepadVersionMapFrozenDict()
	{
		EnsureGamepadVersionMapCacheIfNeeded();
		return GamepadVersionMapCache;
	}

	public FrozenDictionary<int, int> GetKeyboardVersionMapFrozenDict()
	{
		EnsureKeyboardVersionMapCacheIfNeeded();
		return KeyboardVersionMapCache;
	}

	public FrozenDictionary<string, string> GetPcKeysFrozenDict()
	{
		EnsurePcKeysCacheIfNeeded();
		return PcKeysCache;
	}

	public FrozenDictionary<string, string> GetThaiPcKeysFrozenDict()
	{
		EnsureThaiPcKeysCacheIfNeeded();
		return ThaiPcKeysCache;
	}
}
