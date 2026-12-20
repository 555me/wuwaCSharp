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
}
