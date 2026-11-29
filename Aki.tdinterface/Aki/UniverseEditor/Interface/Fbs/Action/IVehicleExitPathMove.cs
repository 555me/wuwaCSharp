using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleExitPathMove : IFlatbufferObject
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

	public TCloseSplineMovePattern PatternType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCloseSplineMovePattern.NONE;
			}
			return (TCloseSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleExitPathMove GetRootAsIVehicleExitPathMove(ByteBuffer _bb)
	{
		return GetRootAsIVehicleExitPathMove(_bb, default);
	}

	public static IVehicleExitPathMove GetRootAsIVehicleExitPathMove(ByteBuffer _bb, IVehicleExitPathMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleExitPathMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICloseAirPassageMove PatternAsICloseAirPassageMove()
	{
		return this.Pattern<ICloseAirPassageMove>().Value;
	}

	public ICloseMotorcycleTrackMove PatternAsICloseMotorcycleTrackMove()
	{
		return this.Pattern<ICloseMotorcycleTrackMove>().Value;
	}

	public IClosePathLineMove PatternAsIClosePathLineMove()
	{
		return this.Pattern<IClosePathLineMove>().Value;
	}

	public ICloseRacingTrackMove PatternAsICloseRacingTrackMove()
	{
		return this.Pattern<ICloseRacingTrackMove>().Value;
	}

	public ICloseSlideTrackMove PatternAsICloseSlideTrackMove()
	{
		return this.Pattern<ICloseSlideTrackMove>().Value;
	}

	public static Offset<IVehicleExitPathMove> CreateIVehicleExitPathMove(FlatBufferBuilder builder, EVehicleControlType Type = EVehicleControlType.EnterPathMoving, TCloseSplineMovePattern Pattern_type = TCloseSplineMovePattern.NONE, int PatternOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPattern(builder, PatternOffset);
		AddPatternType(builder, Pattern_type);
		AddType(builder, Type);
		return EndIVehicleExitPathMove(builder);
	}

	public static void StartIVehicleExitPathMove(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPatternType(FlatBufferBuilder builder, TCloseSplineMovePattern patternType)
	{
		builder.AddByte(1, (byte)patternType, (byte)0);
	}

	public static void AddPattern(FlatBufferBuilder builder, int patternOffset)
	{
		builder.AddOffset(2, patternOffset, 0);
	}

	public static Offset<IVehicleExitPathMove> EndIVehicleExitPathMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleExitPathMove>(builder.EndTable());
	}

	public IVehicleExitPathMoveT UnPack()
	{
		IVehicleExitPathMoveT vehicleExitPathMoveT = new IVehicleExitPathMoveT();
		UnPackTo(vehicleExitPathMoveT);
		return vehicleExitPathMoveT;
	}

	public void UnPackTo(IVehicleExitPathMoveT _o)
	{
		_o.Type = Type;
		_o.Pattern = new TCloseSplineMovePatternUnion();
		_o.Pattern.Type = PatternType;
		switch (PatternType)
		{
		case TCloseSplineMovePattern.ICloseAirPassageMove:
			_o.Pattern.Value = (this.Pattern<ICloseAirPassageMove>().HasValue ? this.Pattern<ICloseAirPassageMove>().Value.UnPack() : null);
			break;
		case TCloseSplineMovePattern.ICloseMotorcycleTrackMove:
			_o.Pattern.Value = (this.Pattern<ICloseMotorcycleTrackMove>().HasValue ? this.Pattern<ICloseMotorcycleTrackMove>().Value.UnPack() : null);
			break;
		case TCloseSplineMovePattern.IClosePathLineMove:
			_o.Pattern.Value = (this.Pattern<IClosePathLineMove>().HasValue ? this.Pattern<IClosePathLineMove>().Value.UnPack() : null);
			break;
		case TCloseSplineMovePattern.ICloseRacingTrackMove:
			_o.Pattern.Value = (this.Pattern<ICloseRacingTrackMove>().HasValue ? this.Pattern<ICloseRacingTrackMove>().Value.UnPack() : null);
			break;
		case TCloseSplineMovePattern.ICloseSlideTrackMove:
			_o.Pattern.Value = (this.Pattern<ICloseSlideTrackMove>().HasValue ? this.Pattern<ICloseSlideTrackMove>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVehicleExitPathMove> Pack(FlatBufferBuilder builder, IVehicleExitPathMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCloseSplineMovePattern pattern_type = ((_o.Pattern != null) ? _o.Pattern.Type : TCloseSplineMovePattern.NONE);
		int patternOffset = ((_o.Pattern != null) ? TCloseSplineMovePatternUnion.Pack(builder, _o.Pattern) : 0);
		return CreateIVehicleExitPathMove(builder, _o.Type, pattern_type, patternOffset);
	}
}
