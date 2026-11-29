using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueWeeklyParam : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DungeonRoleOpenTimeMapCache;

	private FrozenDictionary<int, int>? ValidRoleOpenTimeMapCache;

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

	public string RoguelikeSettleBgS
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

	public string RoguelikeSettleBgNormal
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoguelikeRoomFloatTipsNoHeadIcon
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

	public string RoguelikeRoomFloatTipsSpecialIcon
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

	public int RoguelikeSettleS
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

	public int RoguelikeSettleA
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

	public int RoguelikeSettleB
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

	public int RoguelikeSettleC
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

	public int PointItem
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

	public int PointItemMaxCount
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

	public int TokenItem
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeekTokenMaxCount
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InsideCurrency
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DungeonListLength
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

	public int ValidRoleOpenTimeMapLength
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

	public int DungeonRoleOpenTimeMapLength
	{
		get
		{
			int num = __p.__offset(36);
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

	public static RogueWeeklyParam GetRootAsRogueWeeklyParam(ByteBuffer _bb)
	{
		return GetRootAsRogueWeeklyParam(_bb, default);
	}

	public static RogueWeeklyParam GetRootAsRogueWeeklyParam(ByteBuffer _bb, RogueWeeklyParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueWeeklyParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoguelikeSettleBgSBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRoguelikeSettleBgSArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoguelikeSettleBgNormalBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRoguelikeSettleBgNormalArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoguelikeRoomFloatTipsNoHeadIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRoguelikeRoomFloatTipsNoHeadIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoguelikeRoomFloatTipsSpecialIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetRoguelikeRoomFloatTipsSpecialIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int DungeonList(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonListBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetDungeonListArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public DicIntInt? ValidRoleOpenTimeMap(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? DungeonRoleOpenTimeMap(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] DungeonList()
	{
		return GetDungeonListArray();
	}

	public IEnumerable<int> DungeonListIter()
	{
		int length = DungeonListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DungeonList(i);
		}
	}

	public Dictionary<int, int> DungeonRoleOpenTimeMap()
	{
		return DungeonRoleOpenTimeMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DungeonRoleOpenTimeMapIter()
	{
		int length = DungeonRoleOpenTimeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DungeonRoleOpenTimeMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> ValidRoleOpenTimeMap()
	{
		return ValidRoleOpenTimeMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ValidRoleOpenTimeMapIter()
	{
		int length = ValidRoleOpenTimeMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ValidRoleOpenTimeMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetDungeonRoleOpenTimeMap(int key)
	{
		EnsureDungeonRoleOpenTimeMapCacheIfNeeded();
		if (!DungeonRoleOpenTimeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetValidRoleOpenTimeMap(int key)
	{
		EnsureValidRoleOpenTimeMapCacheIfNeeded();
		if (!ValidRoleOpenTimeMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDungeonRoleOpenTimeMapCacheIfNeeded()
	{
		if (DungeonRoleOpenTimeMapCache == null)
		{
			DungeonRoleOpenTimeMapCache = DungeonRoleOpenTimeMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureValidRoleOpenTimeMapCacheIfNeeded()
	{
		if (ValidRoleOpenTimeMapCache == null)
		{
			ValidRoleOpenTimeMapCache = ValidRoleOpenTimeMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDungeonRoleOpenTimeMapFrozenDict()
	{
		EnsureDungeonRoleOpenTimeMapCacheIfNeeded();
		return DungeonRoleOpenTimeMapCache;
	}

	public FrozenDictionary<int, int> GetValidRoleOpenTimeMapFrozenDict()
	{
		EnsureValidRoleOpenTimeMapCacheIfNeeded();
		return ValidRoleOpenTimeMapCache;
	}
}
