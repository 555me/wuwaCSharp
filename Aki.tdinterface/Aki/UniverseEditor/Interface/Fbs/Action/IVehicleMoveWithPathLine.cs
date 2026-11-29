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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IVehicleMoveWithPathLine> CreateIVehicleMoveWithPathLine(FlatBufferBuilder builder, TTargetVehicle TargetVehicle_type = TTargetVehicle.NONE, int TargetVehicleOffset = 0, int SplineEntityId = 0, TVehicleControlType ControlType_type = TVehicleControlType.NONE, int ControlTypeOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddControlType(builder, ControlTypeOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddTargetVehicle(builder, TargetVehicleOffset);
		AddControlTypeType(builder, ControlType_type);
		AddTargetVehicleType(builder, TargetVehicle_type);
		return EndIVehicleMoveWithPathLine(builder);
	}

	public static void StartIVehicleMoveWithPathLine(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTargetVehicleType(FlatBufferBuilder builder, TTargetVehicle targetVehicleType)
	{
		builder.AddByte(0, (byte)targetVehicleType, (byte)0);
	}

	public static void AddTargetVehicle(FlatBufferBuilder builder, int targetVehicleOffset)
	{
		builder.AddOffset(1, targetVehicleOffset, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddControlTypeType(FlatBufferBuilder builder, TVehicleControlType controlTypeType)
	{
		builder.AddByte(3, (byte)controlTypeType, (byte)0);
	}

	public static void AddControlType(FlatBufferBuilder builder, int controlTypeOffset)
	{
		builder.AddOffset(4, controlTypeOffset, 0);
	}

	public static Offset<IVehicleMoveWithPathLine> EndIVehicleMoveWithPathLine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleMoveWithPathLine>(builder.EndTable());
	}

	public IVehicleMoveWithPathLineT UnPack()
	{
		IVehicleMoveWithPathLineT vehicleMoveWithPathLineT = new IVehicleMoveWithPathLineT();
		UnPackTo(vehicleMoveWithPathLineT);
		return vehicleMoveWithPathLineT;
	}

	public void UnPackTo(IVehicleMoveWithPathLineT _o)
	{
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
		_o.SplineEntityId = SplineEntityId;
		_o.ControlType = new TVehicleControlTypeUnion();
		_o.ControlType.Type = ControlTypeType;
		switch (ControlTypeType)
		{
		case TVehicleControlType.IVehicleEnterPathMove:
			_o.ControlType.Value = (this.ControlType<IVehicleEnterPathMove>().HasValue ? this.ControlType<IVehicleEnterPathMove>().Value.UnPack() : null);
			break;
		case TVehicleControlType.IVehicleExitPathMove:
			_o.ControlType.Value = (this.ControlType<IVehicleExitPathMove>().HasValue ? this.ControlType<IVehicleExitPathMove>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVehicleMoveWithPathLine> Pack(FlatBufferBuilder builder, IVehicleMoveWithPathLineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetVehicle targetVehicle_type = ((_o.TargetVehicle != null) ? _o.TargetVehicle.Type : TTargetVehicle.NONE);
		int targetVehicleOffset = ((_o.TargetVehicle != null) ? TTargetVehicleUnion.Pack(builder, _o.TargetVehicle) : 0);
		TVehicleControlType controlType_type = ((_o.ControlType != null) ? _o.ControlType.Type : TVehicleControlType.NONE);
		int controlTypeOffset = ((_o.ControlType != null) ? TVehicleControlTypeUnion.Pack(builder, _o.ControlType) : 0);
		return CreateIVehicleMoveWithPathLine(builder, targetVehicle_type, targetVehicleOffset, _o.SplineEntityId, controlType_type, controlTypeOffset);
	}
}
