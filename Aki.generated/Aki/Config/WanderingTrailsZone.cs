using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct WanderingTrailsZone : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? AreaListCache;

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

	public int UnlockConditionGroup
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

	public int QuestTreeNodeIdsLength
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

	public int ListSort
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

	public string Name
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

	public string ListImage
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ZoneIcon
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ZoneSmallIcon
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

	public string ZoneLogo
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ZoneDecorationIcon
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

	public string BgImage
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

	public string BgImageMask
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

	public int AreaListLength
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

	public int TerminalGroupId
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

	public int ShowCondition
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static WanderingTrailsZone GetRootAsWanderingTrailsZone(ByteBuffer _bb)
	{
		return GetRootAsWanderingTrailsZone(_bb, default);
	}

	public static WanderingTrailsZone GetRootAsWanderingTrailsZone(ByteBuffer _bb, WanderingTrailsZone obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public WanderingTrailsZone __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int QuestTreeNodeIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestTreeNodeIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetQuestTreeNodeIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetListImageBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetListImageArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetZoneIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetZoneIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetZoneSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetZoneSmallIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetZoneLogoBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetZoneLogoArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetZoneDecorationIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetZoneDecorationIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgImageBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBgImageArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgImageMaskBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBgImageMaskArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public DicIntIntArray? AreaList(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, IntArray> AreaList()
	{
		return AreaListIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> AreaListIter()
	{
		int length = AreaListLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = AreaList(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public int[] QuestTreeNodeIds()
	{
		return GetQuestTreeNodeIdsArray();
	}

	public IEnumerable<int> QuestTreeNodeIdsIter()
	{
		int length = QuestTreeNodeIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuestTreeNodeIds(i);
		}
	}

	public IntArray? GetAreaList(int key)
	{
		EnsureAreaListCacheIfNeeded();
		if (!AreaListCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAreaListCacheIfNeeded()
	{
		if (AreaListCache == null)
		{
			AreaListCache = AreaListIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetAreaListFrozenDict()
	{
		EnsureAreaListCacheIfNeeded();
		return AreaListCache;
	}
}
