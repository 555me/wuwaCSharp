using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveConfigType.Open;
			}
			return (ESplineMoveConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public TSplineMovePattern PatternType
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IOpenSplineMove GetRootAsIOpenSplineMove(ByteBuffer _bb)
	{
		return GetRootAsIOpenSplineMove(_bb, default);
	}

	public static IOpenSplineMove GetRootAsIOpenSplineMove(ByteBuffer _bb, IOpenSplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}

	public IVehicleEntity TargetAsIVehicleEntity()
	{
		return this.Target<IVehicleEntity>().Value;
	}

	public TTable? Pattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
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

	public static Offset<IOpenSplineMove> CreateIOpenSplineMove(FlatBufferBuilder builder, ESplineMoveConfigType Type = ESplineMoveConfigType.Open, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, int SplineEntityId = 0, TSplineMovePattern Pattern_type = TSplineMovePattern.NONE, int PatternOffset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPattern(builder, PatternOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddTarget(builder, TargetOffset);
		AddPatternType(builder, Pattern_type);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndIOpenSplineMove(builder);
	}

	public static void StartIOpenSplineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static void AddPatternType(FlatBufferBuilder builder, TSplineMovePattern patternType)
	{
		builder.AddByte(4, (byte)patternType, (byte)0);
	}

	public static void AddPattern(FlatBufferBuilder builder, int patternOffset)
	{
		builder.AddOffset(5, patternOffset, 0);
	}

	public static Offset<IOpenSplineMove> EndIOpenSplineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenSplineMove>(builder.EndTable());
	}

	public IOpenSplineMoveT UnPack()
	{
		IOpenSplineMoveT openSplineMoveT = new IOpenSplineMoveT();
		UnPackTo(openSplineMoveT);
		return openSplineMoveT;
	}

	public void UnPackTo(IOpenSplineMoveT _o)
	{
		_o.Type = Type;
		_o.Target = new TTargetEntityUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Target.Value = (this.Target<IPlayerEntity>().HasValue ? this.Target<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Target.Value = (this.Target<ISelfEntity>().HasValue ? this.Target<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Target.Value = (this.Target<ITargetEntity>().HasValue ? this.Target<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Target.Value = (this.Target<ITriggeredEntity>().HasValue ? this.Target<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.Target.Value = (this.Target<IVehicleEntity>().HasValue ? this.Target<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.SplineEntityId = SplineEntityId;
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

	public static Offset<IOpenSplineMove> Pack(FlatBufferBuilder builder, IOpenSplineMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		TSplineMovePattern pattern_type = ((_o.Pattern != null) ? _o.Pattern.Type : TSplineMovePattern.NONE);
		int patternOffset = ((_o.Pattern != null) ? TSplineMovePatternUnion.Pack(builder, _o.Pattern) : 0);
		return CreateIOpenSplineMove(builder, _o.Type, target_type, targetOffset, _o.SplineEntityId, pattern_type, patternOffset);
	}
}
