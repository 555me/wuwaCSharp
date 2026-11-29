using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueActivity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? AttributeNameCache;

	private FrozenDictionary<int, string>? SettleLevelIconCache;

	private FrozenDictionary<int, string>? SlotEmptyIconCache;

	private FrozenDictionary<int, string>? SlotNameCache;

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

	public int InsideCurrencyItemId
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

	public int TalentPointItemId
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

	public int TokenItemId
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

	public int ShopId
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

	public int ShopRedDotPrice
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BlessRepeatSortId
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

	public int BaseRefreshBless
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

	public int BaseRefreshBlessGroup
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BaseRefreshRoleEnhance
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BaseRefreshShop
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SettleLevelLength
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

	public int RoomTypeMonsterLength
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

	public int RoomTypeEssenceLength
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

	public int RoomTypeBossLength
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

	public int SettleLevelIconLength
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

	public int SafeguardRoomReward
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SlotListLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SlotEmptyIconLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SlotNameLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AttributeListLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BlessRoleInfoShowTime
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AttributeNameLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int IgnoreLoseEffectTypeLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TaskCoreReward
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ReviveBuffIdsLength
	{
		get
		{
			int num = __p.__offset(54);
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

	public static RoverRogueActivity GetRootAsRoverRogueActivity(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueActivity(_bb, default);
	}

	public static RoverRogueActivity GetRootAsRoverRogueActivity(ByteBuffer _bb, RoverRogueActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SettleLevel(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSettleLevelBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetSettleLevelArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public string RoomTypeMonster(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RoomTypeEssence(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RoomTypeBoss(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntString? SettleLevelIcon(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int SlotList(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSlotListBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetSlotListArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public DicIntString? SlotEmptyIcon(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? SlotName(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int AttributeList(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttributeListBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetAttributeListArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public DicIntString? AttributeName(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string IgnoreLoseEffectType(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long ReviveBuffIds(int j)
	{
		int num = __p.__offset(54);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetReviveBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(54, 8));
	}

	public long[] GetReviveBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(54) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public int[] AttributeList()
	{
		return GetAttributeListArray();
	}

	public IEnumerable<int> AttributeListIter()
	{
		int length = AttributeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttributeList(i);
		}
	}

	public Dictionary<int, string> AttributeName()
	{
		return AttributeNameIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> AttributeNameIter()
	{
		int length = AttributeNameLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = AttributeName(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string[] IgnoreLoseEffectType()
	{
		return IgnoreLoseEffectTypeIter().ToArray();
	}

	public IEnumerable<string> IgnoreLoseEffectTypeIter()
	{
		int length = IgnoreLoseEffectTypeLength;
		for (int i = 0; i < length; i++)
		{
			string text = IgnoreLoseEffectType(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] ReviveBuffIds()
	{
		return GetReviveBuffIdsArray();
	}

	public IEnumerable<long> ReviveBuffIdsIter()
	{
		int length = ReviveBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReviveBuffIds(i);
		}
	}

	public string[] RoomTypeBoss()
	{
		return RoomTypeBossIter().ToArray();
	}

	public IEnumerable<string> RoomTypeBossIter()
	{
		int length = RoomTypeBossLength;
		for (int i = 0; i < length; i++)
		{
			string text = RoomTypeBoss(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] RoomTypeEssence()
	{
		return RoomTypeEssenceIter().ToArray();
	}

	public IEnumerable<string> RoomTypeEssenceIter()
	{
		int length = RoomTypeEssenceLength;
		for (int i = 0; i < length; i++)
		{
			string text = RoomTypeEssence(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] RoomTypeMonster()
	{
		return RoomTypeMonsterIter().ToArray();
	}

	public IEnumerable<string> RoomTypeMonsterIter()
	{
		int length = RoomTypeMonsterLength;
		for (int i = 0; i < length; i++)
		{
			string text = RoomTypeMonster(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SettleLevel()
	{
		return GetSettleLevelArray();
	}

	public IEnumerable<int> SettleLevelIter()
	{
		int length = SettleLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return SettleLevel(i);
		}
	}

	public Dictionary<int, string> SettleLevelIcon()
	{
		return SettleLevelIconIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> SettleLevelIconIter()
	{
		int length = SettleLevelIconLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = SettleLevelIcon(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> SlotEmptyIcon()
	{
		return SlotEmptyIconIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> SlotEmptyIconIter()
	{
		int length = SlotEmptyIconLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = SlotEmptyIcon(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] SlotList()
	{
		return GetSlotListArray();
	}

	public IEnumerable<int> SlotListIter()
	{
		int length = SlotListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SlotList(i);
		}
	}

	public Dictionary<int, string> SlotName()
	{
		return SlotNameIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> SlotNameIter()
	{
		int length = SlotNameLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = SlotName(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetAttributeName(int key)
	{
		EnsureAttributeNameCacheIfNeeded();
		if (!AttributeNameCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetSettleLevelIcon(int key)
	{
		EnsureSettleLevelIconCacheIfNeeded();
		if (!SettleLevelIconCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetSlotEmptyIcon(int key)
	{
		EnsureSlotEmptyIconCacheIfNeeded();
		if (!SlotEmptyIconCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetSlotName(int key)
	{
		EnsureSlotNameCacheIfNeeded();
		if (!SlotNameCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAttributeNameCacheIfNeeded()
	{
		if (AttributeNameCache == null)
		{
			AttributeNameCache = AttributeNameIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureSettleLevelIconCacheIfNeeded()
	{
		if (SettleLevelIconCache == null)
		{
			SettleLevelIconCache = SettleLevelIconIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureSlotEmptyIconCacheIfNeeded()
	{
		if (SlotEmptyIconCache == null)
		{
			SlotEmptyIconCache = SlotEmptyIconIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureSlotNameCacheIfNeeded()
	{
		if (SlotNameCache == null)
		{
			SlotNameCache = SlotNameIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetAttributeNameFrozenDict()
	{
		EnsureAttributeNameCacheIfNeeded();
		return AttributeNameCache;
	}

	public FrozenDictionary<int, string> GetSettleLevelIconFrozenDict()
	{
		EnsureSettleLevelIconCacheIfNeeded();
		return SettleLevelIconCache;
	}

	public FrozenDictionary<int, string> GetSlotEmptyIconFrozenDict()
	{
		EnsureSlotEmptyIconCacheIfNeeded();
		return SlotEmptyIconCache;
	}

	public FrozenDictionary<int, string> GetSlotNameFrozenDict()
	{
		EnsureSlotNameCacheIfNeeded();
		return SlotNameCache;
	}
}
