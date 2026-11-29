using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSpeedDownConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorParamsChangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorParamsChangeType.SpeedUp;
			}
			return (EMotorParamsChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMotorSpeedDownConfig SpeedDownTagId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMotorSpeedDownConfig.None;
			}
			return (EMotorSpeedDownConfig)__p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorSpeedDownConfig GetRootAsIMotorSpeedDownConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorSpeedDownConfig(_bb, default);
	}

	public static IMotorSpeedDownConfig GetRootAsIMotorSpeedDownConfig(ByteBuffer _bb, IMotorSpeedDownConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSpeedDownConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorSpeedDownConfig> CreateIMotorSpeedDownConfig(FlatBufferBuilder builder, EMotorParamsChangeType Type = EMotorParamsChangeType.SpeedUp, EMotorSpeedDownConfig SpeedDownTagId = EMotorSpeedDownConfig.None)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeedDownTagId(builder, SpeedDownTagId);
		AddType(builder, Type);
		return EndIMotorSpeedDownConfig(builder);
	}

	public static void StartIMotorSpeedDownConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorParamsChangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpeedDownTagId(FlatBufferBuilder builder, EMotorSpeedDownConfig speedDownTagId)
	{
		builder.AddInt(1, (int)speedDownTagId, 0);
	}

	public static Offset<IMotorSpeedDownConfig> EndIMotorSpeedDownConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSpeedDownConfig>(builder.EndTable());
	}

	public IMotorSpeedDownConfigT UnPack()
	{
		IMotorSpeedDownConfigT motorSpeedDownConfigT = new IMotorSpeedDownConfigT();
		UnPackTo(motorSpeedDownConfigT);
		return motorSpeedDownConfigT;
	}

	public void UnPackTo(IMotorSpeedDownConfigT _o)
	{
		_o.Type = Type;
		_o.SpeedDownTagId = SpeedDownTagId;
	}

	public static Offset<IMotorSpeedDownConfig> Pack(FlatBufferBuilder builder, IMotorSpeedDownConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorSpeedDownConfig(builder, _o.Type, _o.SpeedDownTagId);
	}
}
