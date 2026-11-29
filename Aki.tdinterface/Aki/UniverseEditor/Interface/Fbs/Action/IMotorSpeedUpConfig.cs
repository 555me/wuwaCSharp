using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSpeedUpConfig : IFlatbufferObject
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

	public EMotorSpeedUpConfigTag SpeedUpTagId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMotorSpeedUpConfigTag.None;
			}
			return (EMotorSpeedUpConfigTag)__p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorSpeedUpConfig GetRootAsIMotorSpeedUpConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorSpeedUpConfig(_bb, default);
	}

	public static IMotorSpeedUpConfig GetRootAsIMotorSpeedUpConfig(ByteBuffer _bb, IMotorSpeedUpConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSpeedUpConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorSpeedUpConfig> CreateIMotorSpeedUpConfig(FlatBufferBuilder builder, EMotorParamsChangeType Type = EMotorParamsChangeType.SpeedUp, EMotorSpeedUpConfigTag SpeedUpTagId = EMotorSpeedUpConfigTag.None)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeedUpTagId(builder, SpeedUpTagId);
		AddType(builder, Type);
		return EndIMotorSpeedUpConfig(builder);
	}

	public static void StartIMotorSpeedUpConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorParamsChangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpeedUpTagId(FlatBufferBuilder builder, EMotorSpeedUpConfigTag speedUpTagId)
	{
		builder.AddInt(1, (int)speedUpTagId, 0);
	}

	public static Offset<IMotorSpeedUpConfig> EndIMotorSpeedUpConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSpeedUpConfig>(builder.EndTable());
	}

	public IMotorSpeedUpConfigT UnPack()
	{
		IMotorSpeedUpConfigT motorSpeedUpConfigT = new IMotorSpeedUpConfigT();
		UnPackTo(motorSpeedUpConfigT);
		return motorSpeedUpConfigT;
	}

	public void UnPackTo(IMotorSpeedUpConfigT _o)
	{
		_o.Type = Type;
		_o.SpeedUpTagId = SpeedUpTagId;
	}

	public static Offset<IMotorSpeedUpConfig> Pack(FlatBufferBuilder builder, IMotorSpeedUpConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorSpeedUpConfig(builder, _o.Type, _o.SpeedUpTagId);
	}
}
