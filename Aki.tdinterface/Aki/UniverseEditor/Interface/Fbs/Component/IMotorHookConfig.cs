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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IMotorHookConfig> CreateIMotorHookConfig(FlatBufferBuilder builder, Offset<IFaceToTargetMotorInteractConstraint> InteractConstraintOffset = default(Offset<IFaceToTargetMotorInteractConstraint>), float Radius = 0f, float NonInteractiveInnerRadius = 0f, Offset<IMotorHookEndDir> HookEndDirOffset = default(Offset<IMotorHookEndDir>), Offset<IMotorHookAcceleration> MotorHookAccelerationOffset = default(Offset<IMotorHookAcceleration>), THookLockScreenDetectType ScreenDetectType_type = THookLockScreenDetectType.NONE, int ScreenDetectTypeOffset = 0, bool AutoExit = false, Offset<IMotorHookPerformanceConfig> MotorHookPerformanceConfigOffset = default(Offset<IMotorHookPerformanceConfig>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddMotorHookPerformanceConfig(builder, MotorHookPerformanceConfigOffset);
		AddScreenDetectType(builder, ScreenDetectTypeOffset);
		AddMotorHookAcceleration(builder, MotorHookAccelerationOffset);
		AddHookEndDir(builder, HookEndDirOffset);
		AddNonInteractiveInnerRadius(builder, NonInteractiveInnerRadius);
		AddRadius(builder, Radius);
		AddInteractConstraint(builder, InteractConstraintOffset);
		AddNullMask(builder, NullMask);
		AddAutoExit(builder, AutoExit);
		AddScreenDetectTypeType(builder, ScreenDetectType_type);
		return EndIMotorHookConfig(builder);
	}

	public static void StartIMotorHookConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddInteractConstraint(FlatBufferBuilder builder, Offset<IFaceToTargetMotorInteractConstraint> interactConstraintOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, interactConstraintOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(1, radius, 0.0);
	}

	public static void AddNonInteractiveInnerRadius(FlatBufferBuilder builder, float nonInteractiveInnerRadius)
	{
		builder.AddFloat(2, nonInteractiveInnerRadius, 0.0);
	}

	public static void AddHookEndDir(FlatBufferBuilder builder, Offset<IMotorHookEndDir> hookEndDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, hookEndDirOffset.Value, 0);
	}

	public static void AddMotorHookAcceleration(FlatBufferBuilder builder, Offset<IMotorHookAcceleration> motorHookAccelerationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, motorHookAccelerationOffset.Value, 0);
	}

	public static void AddScreenDetectTypeType(FlatBufferBuilder builder, THookLockScreenDetectType screenDetectTypeType)
	{
		builder.AddByte(5, (byte)screenDetectTypeType, (byte)0);
	}

	public static void AddScreenDetectType(FlatBufferBuilder builder, int screenDetectTypeOffset)
	{
		builder.AddOffset(6, screenDetectTypeOffset, 0);
	}

	public static void AddAutoExit(FlatBufferBuilder builder, bool autoExit)
	{
		builder.AddBool(7, autoExit, false);
	}

	public static void AddMotorHookPerformanceConfig(FlatBufferBuilder builder, Offset<IMotorHookPerformanceConfig> motorHookPerformanceConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, motorHookPerformanceConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IMotorHookConfig> EndIMotorHookConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorHookConfig>(builder.EndTable());
	}

	public IMotorHookConfigT UnPack()
	{
		IMotorHookConfigT motorHookConfigT = new IMotorHookConfigT();
		UnPackTo(motorHookConfigT);
		return motorHookConfigT;
	}

	public void UnPackTo(IMotorHookConfigT _o)
	{
		_o.InteractConstraint = (InteractConstraint.HasValue ? InteractConstraint.Value.UnPack() : null);
		_o.Radius = Radius;
		_o.NonInteractiveInnerRadius = NonInteractiveInnerRadius;
		_o.HookEndDir = (HookEndDir.HasValue ? HookEndDir.Value.UnPack() : null);
		_o.MotorHookAcceleration = (MotorHookAcceleration.HasValue ? MotorHookAcceleration.Value.UnPack() : null);
		_o.ScreenDetectType = new THookLockScreenDetectTypeUnion();
		_o.ScreenDetectType.Type = ScreenDetectTypeType;
		switch (ScreenDetectTypeType)
		{
		case THookLockScreenDetectType.IHookLockScreenDetectTypeCentralEllipse:
			_o.ScreenDetectType.Value = (this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().HasValue ? this.ScreenDetectType<IHookLockScreenDetectTypeCentralEllipse>().Value.UnPack() : null);
			break;
		case THookLockScreenDetectType.IHookLockScreenDetectTypeFullScreen:
			_o.ScreenDetectType.Value = (this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().HasValue ? this.ScreenDetectType<IHookLockScreenDetectTypeFullScreen>().Value.UnPack() : null);
			break;
		}
		_o.AutoExit = AutoExit;
		_o.MotorHookPerformanceConfig = (MotorHookPerformanceConfig.HasValue ? MotorHookPerformanceConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorHookConfig> Pack(FlatBufferBuilder builder, IMotorHookConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFaceToTargetMotorInteractConstraint> interactConstraintOffset = ((_o.InteractConstraint == null) ? default(Offset<IFaceToTargetMotorInteractConstraint>) : IFaceToTargetMotorInteractConstraint.Pack(builder, _o.InteractConstraint));
		Offset<IMotorHookEndDir> hookEndDirOffset = ((_o.HookEndDir == null) ? default(Offset<IMotorHookEndDir>) : IMotorHookEndDir.Pack(builder, _o.HookEndDir));
		Offset<IMotorHookAcceleration> motorHookAccelerationOffset = ((_o.MotorHookAcceleration == null) ? default(Offset<IMotorHookAcceleration>) : IMotorHookAcceleration.Pack(builder, _o.MotorHookAcceleration));
		THookLockScreenDetectType screenDetectType_type = ((_o.ScreenDetectType != null) ? _o.ScreenDetectType.Type : THookLockScreenDetectType.NONE);
		int screenDetectTypeOffset = ((_o.ScreenDetectType != null) ? THookLockScreenDetectTypeUnion.Pack(builder, _o.ScreenDetectType) : 0);
		Offset<IMotorHookPerformanceConfig> motorHookPerformanceConfigOffset = ((_o.MotorHookPerformanceConfig == null) ? default(Offset<IMotorHookPerformanceConfig>) : IMotorHookPerformanceConfig.Pack(builder, _o.MotorHookPerformanceConfig));
		return CreateIMotorHookConfig(builder, interactConstraintOffset, _o.Radius, _o.NonInteractiveInnerRadius, hookEndDirOffset, motorHookAccelerationOffset, screenDetectType_type, screenDetectTypeOffset, _o.AutoExit, motorHookPerformanceConfigOffset, _o.NullMask);
	}
}
