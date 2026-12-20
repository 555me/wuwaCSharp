using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorHookConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFaceToTargetMotorInteractConstraint? InteractConstraint
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFaceToTargetMotorInteractConstraint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Radius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float NonInteractiveInnerRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IMotorHookEndDir? HookEndDir
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorHookEndDir).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMotorHookAcceleration? MotorHookAcceleration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorHookAcceleration).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public THookLockScreenDetectType ScreenDetectTypeType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return THookLockScreenDetectType.NONE;
			}
			return (THookLockScreenDetectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool AutoExit
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IMotorHookPerformanceConfig? MotorHookPerformanceConfig
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorHookPerformanceConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMotorHookConfig GetRootAsIMotorHookConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorHookConfig(_bb, default);
	}

	public static IMotorHookConfig GetRootAsIMotorHookConfig(ByteBuffer _bb, IMotorHookConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorHookConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScreenDetectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHookLockScreenDetectTypeCentralEllipse ScreenDetectTypeAsIHookLockScreenDetectTypeCentralEllipse()
	{
		return this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().Value;
	}

	public IHookLockScreenDetectTypeFullScreen ScreenDetectTypeAsIHookLockScreenDetectTypeFullScreen()
	{
		return this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().Value;
	}
}
