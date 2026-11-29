using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueSeason : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? InstanceDungeonListCache;

	private FrozenDictionary<int, string>? InstanceDungeonTypeNameCache;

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

	public string SeasonName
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

	public int PointItem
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

	public int InstanceDungeonEntrance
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

	public int InstanceDungeonListLength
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

	public int InstanceDungeonTypeNameLength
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

	public int ChallengeInstanceId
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

	public int SaveDataMaxNum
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

	public string TabIcon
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

	public int ShopId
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

	public int Achievement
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

	public int ParamId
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

	public string RogueThemeType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueSeason GetRootAsRogueSeason(ByteBuffer _bb)
	{
		return GetRootAsRogueSeason(_bb, default);
	}

	public static RogueSeason GetRootAsRogueSeason(ByteBuffer _bb, RogueSeason obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueSeason __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSeasonNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSeasonNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntIntArray? InstanceDungeonList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? InstanceDungeonTypeName(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTabIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTabIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRogueThemeTypeBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetRogueThemeTypeArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Dictionary<int, IntArray> InstanceDungeonList()
	{
		return InstanceDungeonListIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> InstanceDungeonListIter()
	{
		int length = InstanceDungeonListLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = InstanceDungeonList(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, string> InstanceDungeonTypeName()
	{
		return InstanceDungeonTypeNameIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> InstanceDungeonTypeNameIter()
	{
		int length = InstanceDungeonTypeNameLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = InstanceDungeonTypeName(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public IntArray? GetInstanceDungeonList(int key)
	{
		EnsureInstanceDungeonListCacheIfNeeded();
		if (!InstanceDungeonListCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetInstanceDungeonTypeName(int key)
	{
		EnsureInstanceDungeonTypeNameCacheIfNeeded();
		if (!InstanceDungeonTypeNameCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureInstanceDungeonListCacheIfNeeded()
	{
		if (InstanceDungeonListCache == null)
		{
			InstanceDungeonListCache = InstanceDungeonListIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureInstanceDungeonTypeNameCacheIfNeeded()
	{
		if (InstanceDungeonTypeNameCache == null)
		{
			InstanceDungeonTypeNameCache = InstanceDungeonTypeNameIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetInstanceDungeonListFrozenDict()
	{
		EnsureInstanceDungeonListCacheIfNeeded();
		return InstanceDungeonListCache;
	}

	public FrozenDictionary<int, string> GetInstanceDungeonTypeNameFrozenDict()
	{
		EnsureInstanceDungeonTypeNameCacheIfNeeded();
		return InstanceDungeonTypeNameCache;
	}
}
