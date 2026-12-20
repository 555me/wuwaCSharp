using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetEntityType.Target;
			}
			return (ETargetEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetVehicle VehicleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetVehicle.NONE;
			}
			return (TTargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleEntity GetRootAsIVehicleEntity(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEntity(_bb, default);
	}

	public static IVehicleEntity GetRootAsIVehicleEntity(ByteBuffer _bb, IVehicleEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Vehicle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAppointedVehicle VehicleAsIAppointedVehicle()
	{
		return this.Vehicle<IAppointedVehicle>().Value;
	}

	public ICurrentVehicle VehicleAsICurrentVehicle()
	{
		return this.Vehicle<ICurrentVehicle>().Value;
	}

	public IFishingBoatVehicle VehicleAsIFishingBoatVehicle()
	{
		return this.Vehicle<IFishingBoatVehicle>().Value;
	}

	public ISelfVehicle VehicleAsISelfVehicle()
	{
		return this.Vehicle<ISelfVehicle>().Value;
	}

	public ITriggeredVehicle VehicleAsITriggeredVehicle()
	{
		return this.Vehicle<ITriggeredVehicle>().Value;
	}

	public IVehiclePlayerMotor VehicleAsIVehiclePlayerMotor()
	{
		return this.Vehicle<IVehiclePlayerMotor>().Value;
	}

	public IVehicleTeam VehicleAsIVehicleTeam()
	{
		return this.Vehicle<IVehicleTeam>().Value;
	}
}
