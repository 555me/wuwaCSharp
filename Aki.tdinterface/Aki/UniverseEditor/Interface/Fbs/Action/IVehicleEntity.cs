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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IVehicleEntity> CreateIVehicleEntity(FlatBufferBuilder builder, ETargetEntityType Type = ETargetEntityType.Target, TTargetVehicle Vehicle_type = TTargetVehicle.NONE, int VehicleOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddVehicle(builder, VehicleOffset);
		AddVehicleType(builder, Vehicle_type);
		AddType(builder, Type);
		return EndIVehicleEntity(builder);
	}

	public static void StartIVehicleEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVehicleType(FlatBufferBuilder builder, TTargetVehicle vehicleType)
	{
		builder.AddByte(1, (byte)vehicleType, (byte)0);
	}

	public static void AddVehicle(FlatBufferBuilder builder, int vehicleOffset)
	{
		builder.AddOffset(2, vehicleOffset, 0);
	}

	public static Offset<IVehicleEntity> EndIVehicleEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleEntity>(builder.EndTable());
	}

	public IVehicleEntityT UnPack()
	{
		IVehicleEntityT vehicleEntityT = new IVehicleEntityT();
		UnPackTo(vehicleEntityT);
		return vehicleEntityT;
	}

	public void UnPackTo(IVehicleEntityT _o)
	{
		_o.Type = Type;
		_o.Vehicle = new TTargetVehicleUnion();
		_o.Vehicle.Type = VehicleType;
		switch (VehicleType)
		{
		case TTargetVehicle.IAppointedVehicle:
			_o.Vehicle.Value = (this.Vehicle<IAppointedVehicle>().HasValue ? this.Vehicle<IAppointedVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ICurrentVehicle:
			_o.Vehicle.Value = (this.Vehicle<ICurrentVehicle>().HasValue ? this.Vehicle<ICurrentVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IFishingBoatVehicle:
			_o.Vehicle.Value = (this.Vehicle<IFishingBoatVehicle>().HasValue ? this.Vehicle<IFishingBoatVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ISelfVehicle:
			_o.Vehicle.Value = (this.Vehicle<ISelfVehicle>().HasValue ? this.Vehicle<ISelfVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ITriggeredVehicle:
			_o.Vehicle.Value = (this.Vehicle<ITriggeredVehicle>().HasValue ? this.Vehicle<ITriggeredVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IVehiclePlayerMotor:
			_o.Vehicle.Value = (this.Vehicle<IVehiclePlayerMotor>().HasValue ? this.Vehicle<IVehiclePlayerMotor>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IVehicleTeam:
			_o.Vehicle.Value = (this.Vehicle<IVehicleTeam>().HasValue ? this.Vehicle<IVehicleTeam>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVehicleEntity> Pack(FlatBufferBuilder builder, IVehicleEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetVehicle vehicle_type = ((_o.Vehicle != null) ? _o.Vehicle.Type : TTargetVehicle.NONE);
		int vehicleOffset = ((_o.Vehicle != null) ? TTargetVehicleUnion.Pack(builder, _o.Vehicle) : 0);
		return CreateIVehicleEntity(builder, _o.Type, vehicle_type, vehicleOffset);
	}
}
