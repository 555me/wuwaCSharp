using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActionMapping : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? GamepadVersionMapCache;

	private FrozenDictionary<int, int>? KeyboardVersionMapCache;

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

	public string MobileIconPath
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

	public string DisplayName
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

	public bool IsIdleAction
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ActionMapping GetRootAsActionMapping(ByteBuffer _bb)
	{
		return GetRootAsActionMapping(_bb, default);
	}

	public static ActionMapping GetRootAsActionMapping(ByteBuffer _bb, ActionMapping obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActionMapping __assign(int _i, ByteBuffer _bb)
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

	public string PcKeys(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FrancePcKeys(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ThaiPcKeys(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string GamepadKeys(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetMobileIconPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMobileIconPathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDisplayNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetDisplayNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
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
}
