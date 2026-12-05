using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomAlertValue : IFlatbufferObject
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

	public static ICustomAlertValue GetRootAsICustomAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICustomAlertValue(_bb, default);
	}

	public static ICustomAlertValue GetRootAsICustomAlertValue(ByteBuffer _bb, ICustomAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomAlertValue> CreateICustomAlertValue(FlatBufferBuilder builder, EValueChangeType Type = EValueChangeType.AddOrSub, float CustomValue = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCustomValue(builder, CustomValue);
		AddType(builder, Type);
		return EndICustomAlertValue(builder);
	}

	public static void StartICustomAlertValue(FlatBufferBuilder builder)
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

	public static Offset<ICustomAlertValue> EndICustomAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomAlertValue>(builder.EndTable());
	}

	public ICustomAlertValueT UnPack()
	{
		ICustomAlertValueT customAlertValueT = new ICustomAlertValueT();
		UnPackTo(customAlertValueT);
		return customAlertValueT;
	}

	public void UnPackTo(ICustomAlertValueT _o)
	{
		_o.Type = Type;
		_o.CustomValue = CustomValue;
	}

	public static Offset<ICustomAlertValue> Pack(FlatBufferBuilder builder, ICustomAlertValueT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomAlertValue(builder, _o.Type, _o.CustomValue);
	}
}
