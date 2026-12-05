using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorParkourTrackingEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackingEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackingEventType.EasterEgg;
			}
			return (ETrackingEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMotorParkourPhase MotorParkourPhase
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMotorParkourPhase.Start;
			}
			return (EMotorParkourPhase)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef MotorParkourScoreVarRefType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorParkourTrackingEvent GetRootAsIMotorParkourTrackingEvent(ByteBuffer _bb)
	{
		return GetRootAsIMotorParkourTrackingEvent(_bb, default);
	}

	public static IMotorParkourTrackingEvent GetRootAsIMotorParkourTrackingEvent(ByteBuffer _bb, IMotorParkourTrackingEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorParkourTrackingEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MotorParkourScoreVarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef MotorParkourScoreVarRefAsIConstVarRef()
	{
		return this.MotorParkourScoreVarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef MotorParkourScoreVarRefAsIGlobalVarRef()
	{
		return this.MotorParkourScoreVarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef MotorParkourScoreVarRefAsIOtherVarRef()
	{
		return this.MotorParkourScoreVarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef MotorParkourScoreVarRefAsISelfVarRef()
	{
		return this.MotorParkourScoreVarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef MotorParkourScoreVarRefAsISystemVarRef()
	{
		return this.MotorParkourScoreVarRef<ISystemVarRef>().Value;
	}

	public static Offset<IMotorParkourTrackingEvent> CreateIMotorParkourTrackingEvent(FlatBufferBuilder builder, ETrackingEventType Type = ETrackingEventType.EasterEgg, EMotorParkourPhase MotorParkourPhase = EMotorParkourPhase.Start, TVarRef MotorParkourScoreVarRef_type = TVarRef.NONE, int MotorParkourScoreVarRefOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMotorParkourScoreVarRef(builder, MotorParkourScoreVarRefOffset);
		AddMotorParkourScoreVarRefType(builder, MotorParkourScoreVarRef_type);
		AddMotorParkourPhase(builder, MotorParkourPhase);
		AddType(builder, Type);
		return EndIMotorParkourTrackingEvent(builder);
	}

	public static void StartIMotorParkourTrackingEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackingEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMotorParkourPhase(FlatBufferBuilder builder, EMotorParkourPhase motorParkourPhase)
	{
		builder.AddByte(1, (byte)motorParkourPhase, (byte)0);
	}

	public static void AddMotorParkourScoreVarRefType(FlatBufferBuilder builder, TVarRef motorParkourScoreVarRefType)
	{
		builder.AddByte(2, (byte)motorParkourScoreVarRefType, (byte)0);
	}

	public static void AddMotorParkourScoreVarRef(FlatBufferBuilder builder, int motorParkourScoreVarRefOffset)
	{
		builder.AddOffset(3, motorParkourScoreVarRefOffset, 0);
	}

	public static Offset<IMotorParkourTrackingEvent> EndIMotorParkourTrackingEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorParkourTrackingEvent>(builder.EndTable());
	}

	public IMotorParkourTrackingEventT UnPack()
	{
		IMotorParkourTrackingEventT motorParkourTrackingEventT = new IMotorParkourTrackingEventT();
		UnPackTo(motorParkourTrackingEventT);
		return motorParkourTrackingEventT;
	}

	public void UnPackTo(IMotorParkourTrackingEventT _o)
	{
		_o.Type = Type;
		_o.MotorParkourPhase = MotorParkourPhase;
		_o.MotorParkourScoreVarRef = new TVarRefUnion();
		_o.MotorParkourScoreVarRef.Type = MotorParkourScoreVarRefType;
		switch (MotorParkourScoreVarRefType)
		{
		case TVarRef.IConstVarRef:
			_o.MotorParkourScoreVarRef.Value = (this.MotorParkourScoreVarRef<IConstVarRef>().HasValue ? this.MotorParkourScoreVarRef<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.MotorParkourScoreVarRef.Value = (this.MotorParkourScoreVarRef<IGlobalVarRef>().HasValue ? this.MotorParkourScoreVarRef<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.MotorParkourScoreVarRef.Value = (this.MotorParkourScoreVarRef<IOtherVarRef>().HasValue ? this.MotorParkourScoreVarRef<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.MotorParkourScoreVarRef.Value = (this.MotorParkourScoreVarRef<ISelfVarRef>().HasValue ? this.MotorParkourScoreVarRef<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.MotorParkourScoreVarRef.Value = (this.MotorParkourScoreVarRef<ISystemVarRef>().HasValue ? this.MotorParkourScoreVarRef<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMotorParkourTrackingEvent> Pack(FlatBufferBuilder builder, IMotorParkourTrackingEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef motorParkourScoreVarRef_type = ((_o.MotorParkourScoreVarRef != null) ? _o.MotorParkourScoreVarRef.Type : TVarRef.NONE);
		int motorParkourScoreVarRefOffset = ((_o.MotorParkourScoreVarRef != null) ? TVarRefUnion.Pack(builder, _o.MotorParkourScoreVarRef) : 0);
		return CreateIMotorParkourTrackingEvent(builder, _o.Type, _o.MotorParkourPhase, motorParkourScoreVarRef_type, motorParkourScoreVarRefOffset);
	}
}
