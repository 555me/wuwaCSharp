using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IHealthAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerAttributeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerAttributeType.Health;
			}
			return (EPlayerAttributeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHealthAttribute GetRootAsIHealthAttribute(ByteBuffer _bb)
	{
		return GetRootAsIHealthAttribute(_bb, default);
	}

	public static IHealthAttribute GetRootAsIHealthAttribute(ByteBuffer _bb, IHealthAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHealthAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHealthAttribute> CreateIHealthAttribute(FlatBufferBuilder builder, EPlayerAttributeType Type = EPlayerAttributeType.Health, ECompare Compare = ECompare.Eq, float Value = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValue(builder, Value);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIHealthAttribute(builder);
	}

	public static void StartIHealthAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerAttributeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, float value)
	{
		builder.AddFloat(2, value, 0.0);
	}

	public static Offset<IHealthAttribute> EndIHealthAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHealthAttribute>(builder.EndTable());
	}

	public IHealthAttributeT UnPack()
	{
		IHealthAttributeT healthAttributeT = new IHealthAttributeT();
		UnPackTo(healthAttributeT);
		return healthAttributeT;
	}

	public void UnPackTo(IHealthAttributeT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Value = Value;
	}

	public static Offset<IHealthAttribute> Pack(FlatBufferBuilder builder, IHealthAttributeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHealthAttribute(builder, _o.Type, _o.Compare, _o.Value);
	}
}
