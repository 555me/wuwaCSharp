using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SpringFestivalArea : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? DefaultFurnituresCache;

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

	public int Floor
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

	public int ActivityId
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

	public int MaxAtmosphere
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

	public int SlotEntityIdsLength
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

	public int QuestId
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

	public int NodeId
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

	public int AtmosphereLevelId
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

	public int DefaultFurnituresLength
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

	public Vector? CameraLocation
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? CameraRotator
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CameraFov
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 90;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CameraListLength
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

	public string AreaName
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

	public string AreaDescription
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

	public string AreaFinishedSmallIcon
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AreaUnFinishedSmallIcon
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

	public string AreaFinishedBigIcon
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

	public string AreaUnFinishedBigIcon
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

	public int MaxSlotCount
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RangeEntityListLength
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

	public Vector? TeleportLocation
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? TeleportRotator
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SpringFestivalArea GetRootAsSpringFestivalArea(ByteBuffer _bb)
	{
		return GetRootAsSpringFestivalArea(_bb, default);
	}

	public static SpringFestivalArea GetRootAsSpringFestivalArea(ByteBuffer _bb, SpringFestivalArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SpringFestivalArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SlotEntityIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSlotEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetSlotEntityIdsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public DicIntIntArray? DefaultFurnitures(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int CameraList(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCameraListBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetCameraListArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public Span<byte> GetAreaNameBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetAreaNameArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAreaDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetAreaDescriptionArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAreaFinishedSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetAreaFinishedSmallIconArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAreaUnFinishedSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetAreaUnFinishedSmallIconArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAreaFinishedBigIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetAreaFinishedBigIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAreaUnFinishedBigIconBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetAreaUnFinishedBigIconArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public int RangeEntityList(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEntityListBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetRangeEntityListArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public int[] CameraList()
	{
		return GetCameraListArray();
	}

	public IEnumerable<int> CameraListIter()
	{
		int length = CameraListLength;
		for (int i = 0; i < length; i++)
		{
			yield return CameraList(i);
		}
	}

	public Dictionary<int, IntArray> DefaultFurnitures()
	{
		return DefaultFurnituresIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> DefaultFurnituresIter()
	{
		int length = DefaultFurnituresLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = DefaultFurnitures(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public int[] RangeEntityList()
	{
		return GetRangeEntityListArray();
	}

	public IEnumerable<int> RangeEntityListIter()
	{
		int length = RangeEntityListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RangeEntityList(i);
		}
	}

	public int[] SlotEntityIds()
	{
		return GetSlotEntityIdsArray();
	}

	public IEnumerable<int> SlotEntityIdsIter()
	{
		int length = SlotEntityIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SlotEntityIds(i);
		}
	}

	public IntArray? GetDefaultFurnitures(int key)
	{
		EnsureDefaultFurnituresCacheIfNeeded();
		if (!DefaultFurnituresCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDefaultFurnituresCacheIfNeeded()
	{
		if (DefaultFurnituresCache == null)
		{
			DefaultFurnituresCache = DefaultFurnituresIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetDefaultFurnituresFrozenDict()
	{
		EnsureDefaultFurnituresCacheIfNeeded();
		return DefaultFurnituresCache;
	}
}
