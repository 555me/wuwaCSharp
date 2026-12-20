using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEnter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVehicleEnteringTarget EnteringTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVehicleEnteringTarget.NONE;
			}
			return (TVehicleEnteringTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetVehicle VehicleTargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetVehicle.NONE;
			}
			return (TTargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVehicleSeat Seat
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EVehicleSeat.Seat0;
			}
			return (EVehicleSeat)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public bool ForceExitLastVehicle
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleEnter GetRootAsIVehicleEnter(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEnter(_bb, default);
	}

	public static IVehicleEnter GetRootAsIVehicleEnter(ByteBuffer _bb, IVehicleEnter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEnter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EnteringTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVehicleEnteringNpcTarget EnteringTargetAsIVehicleEnteringNpcTarget()
	{
		return this.EnteringTarget<IVehicleEnteringNpcTarget>().Value;
	}

	public IVehicleEnteringPlayerTarget EnteringTargetAsIVehicleEnteringPlayerTarget()
	{
		return this.EnteringTarget<IVehicleEnteringPlayerTarget>().Value;
	}

	public TTable? VehicleTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAppointedVehicle VehicleTargetAsIAppointedVehicle()
	{
		return this.VehicleTarget<IAppointedVehicle>().Value;
	}

	public ICurrentVehicle VehicleTargetAsICurrentVehicle()
	{
		return this.VehicleTarget<ICurrentVehicle>().Value;
	}

	public IFishingBoatVehicle VehicleTargetAsIFishingBoatVehicle()
	{
		return this.VehicleTarget<IFishingBoatVehicle>().Value;
	}

	public ISelfVehicle VehicleTargetAsISelfVehicle()
	{
		return this.VehicleTarget<ISelfVehicle>().Value;
	}

	public ITriggeredVehicle VehicleTargetAsITriggeredVehicle()
	{
		return this.VehicleTarget<ITriggeredVehicle>().Value;
	}

	public IVehiclePlayerMotor VehicleTargetAsIVehiclePlayerMotor()
	{
		return this.VehicleTarget<IVehiclePlayerMotor>().Value;
	}

	public IVehicleTeam VehicleTargetAsIVehicleTeam()
	{
		return this.VehicleTarget<IVehicleTeam>().Value;
	}
}
