using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleMoveWithPathLine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTargetVehicle TargetVehicleType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTargetVehicle.NONE;
			}
			return (TTargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public TVehicleControlType ControlTypeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVehicleControlType.NONE;
			}
			return (TVehicleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleMoveWithPathLine GetRootAsIVehicleMoveWithPathLine(ByteBuffer _bb)
	{
		return GetRootAsIVehicleMoveWithPathLine(_bb, default);
	}

	public static IVehicleMoveWithPathLine GetRootAsIVehicleMoveWithPathLine(ByteBuffer _bb, IVehicleMoveWithPathLine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleMoveWithPathLine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetVehicle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAppointedVehicle TargetVehicleAsIAppointedVehicle()
	{
		return this.TargetVehicle<IAppointedVehicle>().Value;
	}

	public ICurrentVehicle TargetVehicleAsICurrentVehicle()
	{
		return this.TargetVehicle<ICurrentVehicle>().Value;
	}

	public IFishingBoatVehicle TargetVehicleAsIFishingBoatVehicle()
	{
		return this.TargetVehicle<IFishingBoatVehicle>().Value;
	}

	public ISelfVehicle TargetVehicleAsISelfVehicle()
	{
		return this.TargetVehicle<ISelfVehicle>().Value;
	}

	public ITriggeredVehicle TargetVehicleAsITriggeredVehicle()
	{
		return this.TargetVehicle<ITriggeredVehicle>().Value;
	}

	public IVehiclePlayerMotor TargetVehicleAsIVehiclePlayerMotor()
	{
		return this.TargetVehicle<IVehiclePlayerMotor>().Value;
	}

	public IVehicleTeam TargetVehicleAsIVehicleTeam()
	{
		return this.TargetVehicle<IVehicleTeam>().Value;
	}

	public TTable? ControlType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVehicleEnterPathMove ControlTypeAsIVehicleEnterPathMove()
	{
		return this.ControlType<IVehicleEnterPathMove>().Value;
	}

	public IVehicleExitPathMove ControlTypeAsIVehicleExitPathMove()
	{
		return this.ControlType<IVehicleExitPathMove>().Value;
	}
}
