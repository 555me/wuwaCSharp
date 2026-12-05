using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoadBookConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? VehicleClassificationNameCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActivityId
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

	public int MaxLevel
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

	public int ExpItemId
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

	public int FinalRewardId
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

	public int VehicleClassificationNameLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoadBookConfig GetRootAsRoadBookConfig(ByteBuffer _bb)
	{
		return GetRootAsRoadBookConfig(_bb, default);
	}

	public static RoadBookConfig GetRootAsRoadBookConfig(ByteBuffer _bb, RoadBookConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoadBookConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntString? VehicleClassificationName(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, string> VehicleClassificationName()
	{
		return VehicleClassificationNameIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> VehicleClassificationNameIter()
	{
		int length = VehicleClassificationNameLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = VehicleClassificationName(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetVehicleClassificationName(int key)
	{
		EnsureVehicleClassificationNameCacheIfNeeded();
		if (!VehicleClassificationNameCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureVehicleClassificationNameCacheIfNeeded()
	{
		if (VehicleClassificationNameCache == null)
		{
			VehicleClassificationNameCache = VehicleClassificationNameIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetVehicleClassificationNameFrozenDict()
	{
		EnsureVehicleClassificationNameCacheIfNeeded();
		return VehicleClassificationNameCache;
	}
}
