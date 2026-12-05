using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct HonamiStoryWeapon : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ExtraSuitAddEnhanceLevelCache;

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

	public int QualityId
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

	public int PropLibraryId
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

	public int BuffTempIdLength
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

	public int SuitIdLength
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

	public int PhantomItemId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExtraSuitAddEnhanceLevelLength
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

	public int PluginTagsLength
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

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AttributesDescriptionArgsLength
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

	public string AttributesDescriptionSimple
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

	public int AttributesDescriptionSimpleArgsLength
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconToggle
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Type
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Name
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

	public string GetWayDes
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

	public string LockDescription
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

	public bool IsShowReward
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TypeDescription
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static HonamiStoryWeapon GetRootAsHonamiStoryWeapon(ByteBuffer _bb)
	{
		return GetRootAsHonamiStoryWeapon(_bb, default);
	}

	public static HonamiStoryWeapon GetRootAsHonamiStoryWeapon(ByteBuffer _bb, HonamiStoryWeapon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public HonamiStoryWeapon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BuffTempId(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffTempIdBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBuffTempIdArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int SuitId(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSuitIdBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetSuitIdArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public DicIntInt? ExtraSuitAddEnhanceLevel(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PluginTags(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPluginTagsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetPluginTagsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string AttributesDescriptionArgs(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetAttributesDescriptionSimpleBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetAttributesDescriptionSimpleArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string AttributesDescriptionSimpleArgs(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconToggleBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetIconToggleArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGetWayDesBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetGetWayDesArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLockDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetLockDescriptionArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public string[] AttributesDescriptionArgs()
	{
		return AttributesDescriptionArgsIter().ToArray();
	}

	public IEnumerable<string> AttributesDescriptionArgsIter()
	{
		int length = AttributesDescriptionArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = AttributesDescriptionArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] AttributesDescriptionSimpleArgs()
	{
		return AttributesDescriptionSimpleArgsIter().ToArray();
	}

	public IEnumerable<string> AttributesDescriptionSimpleArgsIter()
	{
		int length = AttributesDescriptionSimpleArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = AttributesDescriptionSimpleArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] BuffTempId()
	{
		return GetBuffTempIdArray();
	}

	public IEnumerable<int> BuffTempIdIter()
	{
		int length = BuffTempIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffTempId(i);
		}
	}

	public Dictionary<int, int> ExtraSuitAddEnhanceLevel()
	{
		return ExtraSuitAddEnhanceLevelIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ExtraSuitAddEnhanceLevelIter()
	{
		int length = ExtraSuitAddEnhanceLevelLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ExtraSuitAddEnhanceLevel(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] PluginTags()
	{
		return GetPluginTagsArray();
	}

	public IEnumerable<int> PluginTagsIter()
	{
		int length = PluginTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PluginTags(i);
		}
	}

	public int[] SuitId()
	{
		return GetSuitIdArray();
	}

	public IEnumerable<int> SuitIdIter()
	{
		int length = SuitIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return SuitId(i);
		}
	}

	public int? GetExtraSuitAddEnhanceLevel(int key)
	{
		EnsureExtraSuitAddEnhanceLevelCacheIfNeeded();
		if (!ExtraSuitAddEnhanceLevelCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureExtraSuitAddEnhanceLevelCacheIfNeeded()
	{
		if (ExtraSuitAddEnhanceLevelCache == null)
		{
			ExtraSuitAddEnhanceLevelCache = ExtraSuitAddEnhanceLevelIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetExtraSuitAddEnhanceLevelFrozenDict()
	{
		EnsureExtraSuitAddEnhanceLevelCacheIfNeeded();
		return ExtraSuitAddEnhanceLevelCache;
	}
}
