using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Area : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? EnterAreaTagsCache;

	private FrozenDictionary<int, int>? FunctionIDsCache;

	private FrozenDictionary<int, int>? LeaveAreaTagsCache;

	private FrozenDictionary<int, int>? WorldMonsterLevelMaxCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AreaId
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

	public int Level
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

	public int CountryId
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

	public int DeliveryMarkId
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

	public string AreaName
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

	public int MapConfigId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DungeonId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Title
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Father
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

	public int TagLength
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

	public int Record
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

	public int Tips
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

	public bool IsInitActived
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CurveId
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

	public int WorldMonsterLevelMaxLength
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

	public int WeatherGroupId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WuYinQuID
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

	public int StateId
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AtmosphereId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string EdgeWallName
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DeliveryMarkType
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SortIndex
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

	public int EnterAreaTagsLength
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

	public int LeaveAreaTagsLength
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

	public int PhantomFormationId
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

	public bool PhantomFormationMultiSwitch
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SunSpiritAreaCollectMaxNum
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsDisableInExplore
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsPlayerPosNeedCheck
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int IsEnableSceneInteractionEffects
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FunctionIDsLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OutAreaBorderConfigId
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TreasureChestStatTypesLength
	{
		get
		{
			int num = __p.__offset(68);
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

	public static Area GetRootAsArea(ByteBuffer _bb)
	{
		return GetRootAsArea(_bb, default);
	}

	public static Area GetRootAsArea(ByteBuffer _bb, Area obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Area __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAreaNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAreaNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int Tag(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetTagArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public DicIntInt? WorldMonsterLevelMax(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetEdgeWallNameBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetEdgeWallNameArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public DicIntInt? EnterAreaTags(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? LeaveAreaTags(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? FunctionIDs(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int TreasureChestStatTypes(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTreasureChestStatTypesBytes()
	{
		return __p.__vector_as_span<int>(68, 4);
	}

	public int[] GetTreasureChestStatTypesArray()
	{
		return __p.__vector_as_array<int>(68) ?? Array.Empty<int>();
	}

	public Dictionary<int, int> EnterAreaTags()
	{
		return EnterAreaTagsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> EnterAreaTagsIter()
	{
		int length = EnterAreaTagsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = EnterAreaTags(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> FunctionIDs()
	{
		return FunctionIDsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FunctionIDsIter()
	{
		int length = FunctionIDsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = FunctionIDs(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> LeaveAreaTags()
	{
		return LeaveAreaTagsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> LeaveAreaTagsIter()
	{
		int length = LeaveAreaTagsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = LeaveAreaTags(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] Tag()
	{
		return GetTagArray();
	}

	public IEnumerable<int> TagIter()
	{
		int length = TagLength;
		for (int i = 0; i < length; i++)
		{
			yield return Tag(i);
		}
	}

	public int[] TreasureChestStatTypes()
	{
		return GetTreasureChestStatTypesArray();
	}

	public IEnumerable<int> TreasureChestStatTypesIter()
	{
		int length = TreasureChestStatTypesLength;
		for (int i = 0; i < length; i++)
		{
			yield return TreasureChestStatTypes(i);
		}
	}

	public Dictionary<int, int> WorldMonsterLevelMax()
	{
		return WorldMonsterLevelMaxIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WorldMonsterLevelMaxIter()
	{
		int length = WorldMonsterLevelMaxLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WorldMonsterLevelMax(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetEnterAreaTags(int key)
	{
		EnsureEnterAreaTagsCacheIfNeeded();
		if (!EnterAreaTagsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetFunctionIDs(int key)
	{
		EnsureFunctionIDsCacheIfNeeded();
		if (!FunctionIDsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetLeaveAreaTags(int key)
	{
		EnsureLeaveAreaTagsCacheIfNeeded();
		if (!LeaveAreaTagsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetWorldMonsterLevelMax(int key)
	{
		EnsureWorldMonsterLevelMaxCacheIfNeeded();
		if (!WorldMonsterLevelMaxCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureEnterAreaTagsCacheIfNeeded()
	{
		if (EnterAreaTagsCache == null)
		{
			EnterAreaTagsCache = EnterAreaTagsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureFunctionIDsCacheIfNeeded()
	{
		if (FunctionIDsCache == null)
		{
			FunctionIDsCache = FunctionIDsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureLeaveAreaTagsCacheIfNeeded()
	{
		if (LeaveAreaTagsCache == null)
		{
			LeaveAreaTagsCache = LeaveAreaTagsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureWorldMonsterLevelMaxCacheIfNeeded()
	{
		if (WorldMonsterLevelMaxCache == null)
		{
			WorldMonsterLevelMaxCache = WorldMonsterLevelMaxIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetEnterAreaTagsFrozenDict()
	{
		EnsureEnterAreaTagsCacheIfNeeded();
		return EnterAreaTagsCache;
	}

	public FrozenDictionary<int, int> GetFunctionIDsFrozenDict()
	{
		EnsureFunctionIDsCacheIfNeeded();
		return FunctionIDsCache;
	}

	public FrozenDictionary<int, int> GetLeaveAreaTagsFrozenDict()
	{
		EnsureLeaveAreaTagsCacheIfNeeded();
		return LeaveAreaTagsCache;
	}

	public FrozenDictionary<int, int> GetWorldMonsterLevelMaxFrozenDict()
	{
		EnsureWorldMonsterLevelMaxCacheIfNeeded();
		return WorldMonsterLevelMaxCache;
	}
}
