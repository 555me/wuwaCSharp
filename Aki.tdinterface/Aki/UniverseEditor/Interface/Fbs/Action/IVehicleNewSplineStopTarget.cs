using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleNewSplineStopTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewSplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return (ENewSplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetVehicle TargetVehicleType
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

	public static IVehicleNewSplineStopTarget GetRootAsIVehicleNewSplineStopTarget(ByteBuffer _bb)
	{
		return GetRootAsIVehicleNewSplineStopTarget(_bb, default);
	}

	public static IVehicleNewSplineStopTarget GetRootAsIVehicleNewSplineStopTarget(ByteBuffer _bb, IVehicleNewSplineStopTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleNewSplineStopTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetVehicle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<IVehicleNewSplineStopTarget> CreateIVehicleNewSplineStopTarget(FlatBufferBuilder builder, ENewSplineMoveTargetType Type = ENewSplineMoveTargetType.Player, TTargetVehicle TargetVehicle_type = TTargetVehicle.NONE, int TargetVehicleOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTargetVehicle(builder, TargetVehicleOffset);
		AddTargetVehicleType(builder, TargetVehicle_type);
		AddType(builder, Type);
		return EndIVehicleNewSplineStopTarget(builder);
	}

	public static void StartIVehicleNewSplineStopTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetVehicleType(FlatBufferBuilder builder, TTargetVehicle targetVehicleType)
	{
		builder.AddByte(1, (byte)targetVehicleType, (byte)0);
	}

	public static void AddTargetVehicle(FlatBufferBuilder builder, int targetVehicleOffset)
	{
		builder.AddOffset(2, targetVehicleOffset, 0);
	}

	public static Offset<IVehicleNewSplineStopTarget> EndIVehicleNewSplineStopTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleNewSplineStopTarget>(builder.EndTable());
	}

	public IVehicleNewSplineStopTargetT UnPack()
	{
		IVehicleNewSplineStopTargetT vehicleNewSplineStopTargetT = new IVehicleNewSplineStopTargetT();
		UnPackTo(vehicleNewSplineStopTargetT);
		return vehicleNewSplineStopTargetT;
	}

	public void UnPackTo(IVehicleNewSplineStopTargetT _o)
	{
		_o.Type = Type;
		_o.TargetVehicle = new TTargetVehicleUnion();
		_o.TargetVehicle.Type = TargetVehicleType;
		switch (TargetVehicleType)
		{
		case TTargetVehicle.IAppointedVehicle:
			_o.TargetVehicle.Value = (this.TargetVehicle<IAppointedVehicle>().HasValue ? this.TargetVehicle<IAppointedVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ICurrentVehicle:
			_o.TargetVehicle.Value = (this.TargetVehicle<ICurrentVehicle>().HasValue ? this.TargetVehicle<ICurrentVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IFishingBoatVehicle:
			_o.TargetVehicle.Value = (this.TargetVehicle<IFishingBoatVehicle>().HasValue ? this.TargetVehicle<IFishingBoatVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ISelfVehicle:
			_o.TargetVehicle.Value = (this.TargetVehicle<ISelfVehicle>().HasValue ? this.TargetVehicle<ISelfVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.ITriggeredVehicle:
			_o.TargetVehicle.Value = (this.TargetVehicle<ITriggeredVehicle>().HasValue ? this.TargetVehicle<ITriggeredVehicle>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IVehiclePlayerMotor:
			_o.TargetVehicle.Value = (this.TargetVehicle<IVehiclePlayerMotor>().HasValue ? this.TargetVehicle<IVehiclePlayerMotor>().Value.UnPack() : null);
			break;
		case TTargetVehicle.IVehicleTeam:
			_o.TargetVehicle.Value = (this.TargetVehicle<IVehicleTeam>().HasValue ? this.TargetVehicle<IVehicleTeam>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVehicleNewSplineStopTarget> Pack(FlatBufferBuilder builder, IVehicleNewSplineStopTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetVehicle targetVehicle_type = ((_o.TargetVehicle != null) ? _o.TargetVehicle.Type : TTargetVehicle.NONE);
		int targetVehicleOffset = ((_o.TargetVehicle != null) ? TTargetVehicleUnion.Pack(builder, _o.TargetVehicle) : 0);
		return CreateIVehicleNewSplineStopTarget(builder, _o.Type, targetVehicle_type, targetVehicleOffset);
	}
}
