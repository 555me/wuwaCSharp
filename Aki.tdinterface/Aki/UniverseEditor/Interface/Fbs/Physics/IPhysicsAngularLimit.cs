using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public struct IPhysicsAngularLimit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAngularConstraintMotion Swing1MotionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAngularConstraintMotion.NONE;
			}
			return (TAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAngularConstraintMotion Swing2MotionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TAngularConstraintMotion.NONE;
			}
			return (TAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAngularConstraintMotion TwistMotionType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TAngularConstraintMotion.NONE;
			}
			return (TAngularConstraintMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? AngularRotationOffset
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IPhysicsAngularLimit GetRootAsIPhysicsAngularLimit(ByteBuffer _bb)
	{
		return GetRootAsIPhysicsAngularLimit(_bb, default);
	}

	public static IPhysicsAngularLimit GetRootAsIPhysicsAngularLimit(ByteBuffer _bb, IPhysicsAngularLimit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhysicsAngularLimit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Swing1Motion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAcmFree Swing1MotionAsIAcmFree()
	{
		return this.Swing1Motion<IAcmFree>().Value;
	}

	public IAcmLimited Swing1MotionAsIAcmLimited()
	{
		return this.Swing1Motion<IAcmLimited>().Value;
	}

	public IAcmLocked Swing1MotionAsIAcmLocked()
	{
		return this.Swing1Motion<IAcmLocked>().Value;
	}

	public TTable? Swing2Motion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAcmFree Swing2MotionAsIAcmFree()
	{
		return this.Swing2Motion<IAcmFree>().Value;
	}

	public IAcmLimited Swing2MotionAsIAcmLimited()
	{
		return this.Swing2Motion<IAcmLimited>().Value;
	}

	public IAcmLocked Swing2MotionAsIAcmLocked()
	{
		return this.Swing2Motion<IAcmLocked>().Value;
	}

	public TTable? TwistMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAcmFree TwistMotionAsIAcmFree()
	{
		return this.TwistMotion<IAcmFree>().Value;
	}

	public IAcmLimited TwistMotionAsIAcmLimited()
	{
		return this.TwistMotion<IAcmLimited>().Value;
	}

	public IAcmLocked TwistMotionAsIAcmLocked()
	{
		return this.TwistMotion<IAcmLocked>().Value;
	}
}
