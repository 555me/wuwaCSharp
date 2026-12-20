using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Config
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

	public IVehicleTypedMotorConfig? VehicleTypedConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleTypedMotorConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int VehicleBornTagLength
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

	public int VehicleRiddenTagLength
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

	public int RoleRiddingTagLength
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

	public IPassengerTeleportConfig? TeleportPlayersWhenDestroyed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPassengerTeleportConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int VehicleFeaturesTypeLength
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

	public int VehicleFeaturesLength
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

	public EVehicleSeatCount SeatCount
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return EVehicleSeatCount.None;
			}
			return (EVehicleSeatCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVehicleSeat DriverSeat
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return EVehicleSeat.Seat0;
			}
			return (EVehicleSeat)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public int DefaultPassengersLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleComponent GetRootAsIVehicleComponent(ByteBuffer _bb)
	{
		return GetRootAsIVehicleComponent(_bb, default);
	}

	public static IVehicleComponent GetRootAsIVehicleComponent(ByteBuffer _bb, IVehicleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int VehicleBornTag(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public int VehicleRiddenTag(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public int RoleRiddingTag(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TVehicleFeature VehicleFeaturesType(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return TVehicleFeature.NONE;
		}
		return (TVehicleFeature)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? VehicleFeatures<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IVehiclePassengerConfig? DefaultPassengers(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IVehiclePassengerConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
