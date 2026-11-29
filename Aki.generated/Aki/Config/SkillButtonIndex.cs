using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillButtonIndex : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? DesktopButtonTypeMapCache;

	private FrozenDictionary<int, IntArray>? GamepadButtonTypeMapCache;

	private FrozenDictionary<int, IntArray>? MotorJoystickPadButtonTypeMapCache;

	private FrozenDictionary<int, IntArray>? MotorPadButtonTypeMapCache;

	private FrozenDictionary<int, IntArray>? PadButtonTypeMapCache;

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

	public int RoleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DesktopButtonTypeListLength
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

	public int PadButtonTypeListLength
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

	public int TagListLength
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

	public int TagDesktopButtonTypeListLength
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

	public int TagPadButtonTypeListLength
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

	public int DesktopButtonTypeMapLength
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

	public int PadButtonTypeMapLength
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

	public int GamepadButtonTypeMapLength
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

	public int MotorPadButtonTypeMapLength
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

	public int MotorJoystickPadButtonTypeMapLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SkillButtonIndex GetRootAsSkillButtonIndex(ByteBuffer _bb)
	{
		return GetRootAsSkillButtonIndex(_bb, default);
	}

	public static SkillButtonIndex GetRootAsSkillButtonIndex(ByteBuffer _bb, SkillButtonIndex obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillButtonIndex __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DesktopButtonTypeList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDesktopButtonTypeListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetDesktopButtonTypeListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int PadButtonTypeList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPadButtonTypeListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetPadButtonTypeListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public GameplayTagArray? TagList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(GameplayTagArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntArray? TagDesktopButtonTypeList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntArray? TagPadButtonTypeList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? DesktopButtonTypeMap(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? PadButtonTypeMap(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? GamepadButtonTypeMap(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? MotorPadButtonTypeMap(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? MotorJoystickPadButtonTypeMap(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] DesktopButtonTypeList()
	{
		return GetDesktopButtonTypeListArray();
	}

	public IEnumerable<int> DesktopButtonTypeListIter()
	{
		int length = DesktopButtonTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DesktopButtonTypeList(i);
		}
	}

	public Dictionary<int, IntArray> DesktopButtonTypeMap()
	{
		return DesktopButtonTypeMapIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> DesktopButtonTypeMapIter()
	{
		int length = DesktopButtonTypeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = DesktopButtonTypeMap(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, IntArray> GamepadButtonTypeMap()
	{
		return GamepadButtonTypeMapIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> GamepadButtonTypeMapIter()
	{
		int length = GamepadButtonTypeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = GamepadButtonTypeMap(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, IntArray> MotorJoystickPadButtonTypeMap()
	{
		return MotorJoystickPadButtonTypeMapIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> MotorJoystickPadButtonTypeMapIter()
	{
		int length = MotorJoystickPadButtonTypeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = MotorJoystickPadButtonTypeMap(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, IntArray> MotorPadButtonTypeMap()
	{
		return MotorPadButtonTypeMapIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> MotorPadButtonTypeMapIter()
	{
		int length = MotorPadButtonTypeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = MotorPadButtonTypeMap(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public int[] PadButtonTypeList()
	{
		return GetPadButtonTypeListArray();
	}

	public IEnumerable<int> PadButtonTypeListIter()
	{
		int length = PadButtonTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PadButtonTypeList(i);
		}
	}

	public Dictionary<int, IntArray> PadButtonTypeMap()
	{
		return PadButtonTypeMapIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> PadButtonTypeMapIter()
	{
		int length = PadButtonTypeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = PadButtonTypeMap(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public IntArray[] TagDesktopButtonTypeList()
	{
		return TagDesktopButtonTypeListIter().ToArray();
	}

	public IEnumerable<IntArray> TagDesktopButtonTypeListIter()
	{
		int length = TagDesktopButtonTypeListLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = TagDesktopButtonTypeList(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public GameplayTagArray[] TagList()
	{
		return TagListIter().ToArray();
	}

	public IEnumerable<GameplayTagArray> TagListIter()
	{
		int length = TagListLength;
		for (int i = 0; i < length; i++)
		{
			GameplayTagArray? gameplayTagArray = TagList(i);
			if (gameplayTagArray.HasValue)
			{
				yield return gameplayTagArray.Value;
			}
		}
	}

	public IntArray[] TagPadButtonTypeList()
	{
		return TagPadButtonTypeListIter().ToArray();
	}

	public IEnumerable<IntArray> TagPadButtonTypeListIter()
	{
		int length = TagPadButtonTypeListLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = TagPadButtonTypeList(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public IntArray? GetDesktopButtonTypeMap(int key)
	{
		EnsureDesktopButtonTypeMapCacheIfNeeded();
		if (!DesktopButtonTypeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetGamepadButtonTypeMap(int key)
	{
		EnsureGamepadButtonTypeMapCacheIfNeeded();
		if (!GamepadButtonTypeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetMotorJoystickPadButtonTypeMap(int key)
	{
		EnsureMotorJoystickPadButtonTypeMapCacheIfNeeded();
		if (!MotorJoystickPadButtonTypeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetMotorPadButtonTypeMap(int key)
	{
		EnsureMotorPadButtonTypeMapCacheIfNeeded();
		if (!MotorPadButtonTypeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetPadButtonTypeMap(int key)
	{
		EnsurePadButtonTypeMapCacheIfNeeded();
		if (!PadButtonTypeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDesktopButtonTypeMapCacheIfNeeded()
	{
		if (DesktopButtonTypeMapCache == null)
		{
			DesktopButtonTypeMapCache = DesktopButtonTypeMapIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureGamepadButtonTypeMapCacheIfNeeded()
	{
		if (GamepadButtonTypeMapCache == null)
		{
			GamepadButtonTypeMapCache = GamepadButtonTypeMapIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureMotorJoystickPadButtonTypeMapCacheIfNeeded()
	{
		if (MotorJoystickPadButtonTypeMapCache == null)
		{
			MotorJoystickPadButtonTypeMapCache = MotorJoystickPadButtonTypeMapIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureMotorPadButtonTypeMapCacheIfNeeded()
	{
		if (MotorPadButtonTypeMapCache == null)
		{
			MotorPadButtonTypeMapCache = MotorPadButtonTypeMapIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsurePadButtonTypeMapCacheIfNeeded()
	{
		if (PadButtonTypeMapCache == null)
		{
			PadButtonTypeMapCache = PadButtonTypeMapIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetDesktopButtonTypeMapFrozenDict()
	{
		EnsureDesktopButtonTypeMapCacheIfNeeded();
		return DesktopButtonTypeMapCache;
	}

	public FrozenDictionary<int, IntArray> GetGamepadButtonTypeMapFrozenDict()
	{
		EnsureGamepadButtonTypeMapCacheIfNeeded();
		return GamepadButtonTypeMapCache;
	}

	public FrozenDictionary<int, IntArray> GetMotorJoystickPadButtonTypeMapFrozenDict()
	{
		EnsureMotorJoystickPadButtonTypeMapCacheIfNeeded();
		return MotorJoystickPadButtonTypeMapCache;
	}

	public FrozenDictionary<int, IntArray> GetMotorPadButtonTypeMapFrozenDict()
	{
		EnsureMotorPadButtonTypeMapCacheIfNeeded();
		return MotorPadButtonTypeMapCache;
	}

	public FrozenDictionary<int, IntArray> GetPadButtonTypeMapFrozenDict()
	{
		EnsurePadButtonTypeMapCacheIfNeeded();
		return PadButtonTypeMapCache;
	}
}
