using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddOrSubAlertValue : IFlatbufferObject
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

	public float DeltaValue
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

	public static IAddOrSubAlertValue GetRootAsIAddOrSubAlertValue(ByteBuffer _bb)
	{
		return GetRootAsIAddOrSubAlertValue(_bb, default);
	}

	public static IAddOrSubAlertValue GetRootAsIAddOrSubAlertValue(ByteBuffer _bb, IAddOrSubAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddOrSubAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAddOrSubAlertValue> CreateIAddOrSubAlertValue(FlatBufferBuilder builder, EValueChangeType Type = EValueChangeType.AddOrSub, float DeltaValue = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDeltaValue(builder, DeltaValue);
		AddType(builder, Type);
		return EndIAddOrSubAlertValue(builder);
	}

	public static void StartIAddOrSubAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EValueChangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDeltaValue(FlatBufferBuilder builder, float deltaValue)
	{
		builder.AddFloat(1, deltaValue, 0.0);
	}

	public static Offset<IAddOrSubAlertValue> EndIAddOrSubAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddOrSubAlertValue>(builder.EndTable());
	}

	public IAddOrSubAlertValueT UnPack()
	{
		IAddOrSubAlertValueT addOrSubAlertValueT = new IAddOrSubAlertValueT();
		UnPackTo(addOrSubAlertValueT);
		return addOrSubAlertValueT;
	}

	public void UnPackTo(IAddOrSubAlertValueT _o)
	{
		_o.Type = Type;
		_o.DeltaValue = DeltaValue;
	}

	public static Offset<IAddOrSubAlertValue> Pack(FlatBufferBuilder builder, IAddOrSubAlertValueT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAddOrSubAlertValue(builder, _o.Type, _o.DeltaValue);
	}
}
