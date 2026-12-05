using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEnterPathMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleControlType.EnterPathMoving;
			}
			return (EVehicleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVehicleCruisingParams? ControlParams
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleCruisingParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TSplineMovePattern PatternType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSplineMovePattern.NONE;
			}
			return (TSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleEnterPathMove GetRootAsIVehicleEnterPathMove(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEnterPathMove(_bb, default);
	}

	public static IVehicleEnterPathMove GetRootAsIVehicleEnterPathMove(ByteBuffer _bb, IVehicleEnterPathMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEnterPathMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirPassageMove PatternAsIAirPassageMove()
	{
		return this.Pattern<IAirPassageMove>().Value;
	}

	public IMechaAirPassageMove PatternAsIMechaAirPassageMove()
	{
		return this.Pattern<IMechaAirPassageMove>().Value;
	}

	public IMotorcycleTrack PatternAsIMotorcycleTrack()
	{
		return this.Pattern<IMotorcycleTrack>().Value;
	}

	public IPathLineMove PatternAsIPathLineMove()
	{
		return this.Pattern<IPathLineMove>().Value;
	}

	public IPetalGrabMove PatternAsIPetalGrabMove()
	{
		return this.Pattern<IPetalGrabMove>().Value;
	}

	public IRacingTrackMove PatternAsIRacingTrackMove()
	{
		return this.Pattern<IRacingTrackMove>().Value;
	}

	public ISlideTrackMove PatternAsISlideTrackMove()
	{
		return this.Pattern<ISlideTrackMove>().Value;
	}

	public static Offset<IVehicleEnterPathMove> CreateIVehicleEnterPathMove(FlatBufferBuilder builder, EVehicleControlType Type = EVehicleControlType.EnterPathMoving, Offset<IVehicleCruisingParams> ControlParamsOffset = default(Offset<IVehicleCruisingParams>), TSplineMovePattern Pattern_type = TSplineMovePattern.NONE, int PatternOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPattern(builder, PatternOffset);
		AddControlParams(builder, ControlParamsOffset);
		AddPatternType(builder, Pattern_type);
		AddType(builder, Type);
		return EndIVehicleEnterPathMove(builder);
	}

	public static void StartIVehicleEnterPathMove(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddControlParams(FlatBufferBuilder builder, Offset<IVehicleCruisingParams> controlParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, controlParamsOffset.Value, 0);
	}

	public static void AddPatternType(FlatBufferBuilder builder, TSplineMovePattern patternType)
	{
		builder.AddByte(2, (byte)patternType, (byte)0);
	}

	public static void AddPattern(FlatBufferBuilder builder, int patternOffset)
	{
		builder.AddOffset(3, patternOffset, 0);
	}

	public static Offset<IVehicleEnterPathMove> EndIVehicleEnterPathMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleEnterPathMove>(builder.EndTable());
	}

	public IVehicleEnterPathMoveT UnPack()
	{
		IVehicleEnterPathMoveT vehicleEnterPathMoveT = new IVehicleEnterPathMoveT();
		UnPackTo(vehicleEnterPathMoveT);
		return vehicleEnterPathMoveT;
	}

	public void UnPackTo(IVehicleEnterPathMoveT _o)
	{
		_o.Type = Type;
		_o.ControlParams = (ControlParams.HasValue ? ControlParams.Value.UnPack() : null);
		_o.Pattern = new TSplineMovePatternUnion();
		_o.Pattern.Type = PatternType;
		switch (PatternType)
		{
		case TSplineMovePattern.IAirPassageMove:
			_o.Pattern.Value = (this.Pattern<IAirPassageMove>().HasValue ? this.Pattern<IAirPassageMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IMechaAirPassageMove:
			_o.Pattern.Value = (this.Pattern<IMechaAirPassageMove>().HasValue ? this.Pattern<IMechaAirPassageMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IMotorcycleTrack:
			_o.Pattern.Value = (this.Pattern<IMotorcycleTrack>().HasValue ? this.Pattern<IMotorcycleTrack>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IPathLineMove:
			_o.Pattern.Value = (this.Pattern<IPathLineMove>().HasValue ? this.Pattern<IPathLineMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IPetalGrabMove:
			_o.Pattern.Value = (this.Pattern<IPetalGrabMove>().HasValue ? this.Pattern<IPetalGrabMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.IRacingTrackMove:
			_o.Pattern.Value = (this.Pattern<IRacingTrackMove>().HasValue ? this.Pattern<IRacingTrackMove>().Value.UnPack() : null);
			break;
		case TSplineMovePattern.ISlideTrackMove:
			_o.Pattern.Value = (this.Pattern<ISlideTrackMove>().HasValue ? this.Pattern<ISlideTrackMove>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVehicleEnterPathMove> Pack(FlatBufferBuilder builder, IVehicleEnterPathMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVehicleCruisingParams> controlParamsOffset = ((_o.ControlParams == null) ? default(Offset<IVehicleCruisingParams>) : IVehicleCruisingParams.Pack(builder, _o.ControlParams));
		TSplineMovePattern pattern_type = ((_o.Pattern != null) ? _o.Pattern.Type : TSplineMovePattern.NONE);
		int patternOffset = ((_o.Pattern != null) ? TSplineMovePatternUnion.Pack(builder, _o.Pattern) : 0);
		return CreateIVehicleEnterPathMove(builder, _o.Type, controlParamsOffset, pattern_type, patternOffset);
	}
}
