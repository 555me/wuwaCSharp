using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IStabilityPointAttribute : IFlatbufferObject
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

	public int Value
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ValueGroup
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IStabilityPointAttribute GetRootAsIStabilityPointAttribute(ByteBuffer _bb)
	{
		return GetRootAsIStabilityPointAttribute(_bb, default);
	}

	public static IStabilityPointAttribute GetRootAsIStabilityPointAttribute(ByteBuffer _bb, IStabilityPointAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStabilityPointAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStabilityPointAttribute> CreateIStabilityPointAttribute(FlatBufferBuilder builder, EPlayerAttributeType Type = EPlayerAttributeType.Health, ECompare Compare = ECompare.Eq, int Value = 0, int ValueGroup = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddValueGroup(builder, ValueGroup);
		AddValue(builder, Value);
		AddNullMask(builder, NullMask);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIStabilityPointAttribute(builder);
	}

	public static void StartIStabilityPointAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerAttributeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(2, value, 0);
	}

	public static void AddValueGroup(FlatBufferBuilder builder, int valueGroup)
	{
		builder.AddInt(3, valueGroup, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IStabilityPointAttribute> EndIStabilityPointAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStabilityPointAttribute>(builder.EndTable());
	}

	public IStabilityPointAttributeT UnPack()
	{
		IStabilityPointAttributeT stabilityPointAttributeT = new IStabilityPointAttributeT();
		UnPackTo(stabilityPointAttributeT);
		return stabilityPointAttributeT;
	}

	public void UnPackTo(IStabilityPointAttributeT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Value = Value;
		_o.ValueGroup = ValueGroup;
		_o.NullMask = NullMask;
	}

	public static Offset<IStabilityPointAttribute> Pack(FlatBufferBuilder builder, IStabilityPointAttributeT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStabilityPointAttribute(builder, _o.Type, _o.Compare, _o.Value, _o.ValueGroup, _o.NullMask);
	}
}
