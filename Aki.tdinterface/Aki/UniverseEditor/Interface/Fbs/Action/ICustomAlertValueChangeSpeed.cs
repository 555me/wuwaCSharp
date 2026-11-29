using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomAlertValueChangeSpeed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EValueChangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EValueChangeType.AddOrSub;
			}
			return (EValueChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float CustomValue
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomAlertValueChangeSpeed GetRootAsICustomAlertValueChangeSpeed(ByteBuffer _bb)
	{
		return GetRootAsICustomAlertValueChangeSpeed(_bb, default);
	}

	public static ICustomAlertValueChangeSpeed GetRootAsICustomAlertValueChangeSpeed(ByteBuffer _bb, ICustomAlertValueChangeSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomAlertValueChangeSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomAlertValueChangeSpeed> CreateICustomAlertValueChangeSpeed(FlatBufferBuilder builder, EValueChangeType Type = EValueChangeType.AddOrSub, float CustomValue = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCustomValue(builder, CustomValue);
		AddType(builder, Type);
		return EndICustomAlertValueChangeSpeed(builder);
	}

	public static void StartICustomAlertValueChangeSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EValueChangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCustomValue(FlatBufferBuilder builder, float customValue)
	{
		builder.AddFloat(1, customValue, 0.0);
	}

	public static Offset<ICustomAlertValueChangeSpeed> EndICustomAlertValueChangeSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomAlertValueChangeSpeed>(builder.EndTable());
	}

	public ICustomAlertValueChangeSpeedT UnPack()
	{
		ICustomAlertValueChangeSpeedT customAlertValueChangeSpeedT = new ICustomAlertValueChangeSpeedT();
		UnPackTo(customAlertValueChangeSpeedT);
		return customAlertValueChangeSpeedT;
	}

	public void UnPackTo(ICustomAlertValueChangeSpeedT _o)
	{
		_o.Type = Type;
		_o.CustomValue = CustomValue;
	}

	public static Offset<ICustomAlertValueChangeSpeed> Pack(FlatBufferBuilder builder, ICustomAlertValueChangeSpeedT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomAlertValueChangeSpeed(builder, _o.Type, _o.CustomValue);
	}
}
