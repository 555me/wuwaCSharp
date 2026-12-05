using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMotorSpeed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMotorConstraintConfig? MotorConstraint
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorConstraintConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISetMotorSpeedTargetSpeed? SpeedConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISetMotorSpeedTargetSpeed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetMotorSpeed GetRootAsISetMotorSpeed(ByteBuffer _bb)
	{
		return GetRootAsISetMotorSpeed(_bb, default);
	}

	public static ISetMotorSpeed GetRootAsISetMotorSpeed(ByteBuffer _bb, ISetMotorSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMotorSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetMotorSpeed> CreateISetMotorSpeed(FlatBufferBuilder builder, Offset<IMotorConstraintConfig> MotorConstraintOffset = default(Offset<IMotorConstraintConfig>), Offset<ISetMotorSpeedTargetSpeed> SpeedConfigOffset = default(Offset<ISetMotorSpeedTargetSpeed>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeedConfig(builder, SpeedConfigOffset);
		AddMotorConstraint(builder, MotorConstraintOffset);
		return EndISetMotorSpeed(builder);
	}

	public static void StartISetMotorSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMotorConstraint(FlatBufferBuilder builder, Offset<IMotorConstraintConfig> motorConstraintOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, motorConstraintOffset.Value, 0);
	}

	public static void AddSpeedConfig(FlatBufferBuilder builder, Offset<ISetMotorSpeedTargetSpeed> speedConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, speedConfigOffset.Value, 0);
	}

	public static Offset<ISetMotorSpeed> EndISetMotorSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetMotorSpeed>(builder.EndTable());
	}

	public ISetMotorSpeedT UnPack()
	{
		ISetMotorSpeedT setMotorSpeedT = new ISetMotorSpeedT();
		UnPackTo(setMotorSpeedT);
		return setMotorSpeedT;
	}

	public void UnPackTo(ISetMotorSpeedT _o)
	{
		_o.MotorConstraint = (MotorConstraint.HasValue ? MotorConstraint.Value.UnPack() : null);
		_o.SpeedConfig = (SpeedConfig.HasValue ? SpeedConfig.Value.UnPack() : null);
	}

	public static Offset<ISetMotorSpeed> Pack(FlatBufferBuilder builder, ISetMotorSpeedT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMotorConstraintConfig> motorConstraintOffset = ((_o.MotorConstraint == null) ? default(Offset<IMotorConstraintConfig>) : IMotorConstraintConfig.Pack(builder, _o.MotorConstraint));
		Offset<ISetMotorSpeedTargetSpeed> speedConfigOffset = ((_o.SpeedConfig == null) ? default(Offset<ISetMotorSpeedTargetSpeed>) : ISetMotorSpeedTargetSpeed.Pack(builder, _o.SpeedConfig));
		return CreateISetMotorSpeed(builder, motorConstraintOffset, speedConfigOffset);
	}
}
