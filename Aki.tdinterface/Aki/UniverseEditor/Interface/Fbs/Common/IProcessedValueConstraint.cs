using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IProcessedValueConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProcessedValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProcessedValueType.Constant;
			}
			return (EProcessedValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TConstraintValue ValueType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TConstraintValue.NONE;
			}
			return (TConstraintValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProcessedValueConstraint GetRootAsIProcessedValueConstraint(ByteBuffer _bb)
	{
		return GetRootAsIProcessedValueConstraint(_bb, default);
	}

	public static IProcessedValueConstraint GetRootAsIProcessedValueConstraint(ByteBuffer _bb, IProcessedValueConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProcessedValueConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstraintValueClamp ValueAsIConstraintValueClamp()
	{
		return this.Value<IConstraintValueClamp>().Value;
	}

	public IConstraintValueMax ValueAsIConstraintValueMax()
	{
		return this.Value<IConstraintValueMax>().Value;
	}

	public IConstraintValueMin ValueAsIConstraintValueMin()
	{
		return this.Value<IConstraintValueMin>().Value;
	}

	public static Offset<IProcessedValueConstraint> CreateIProcessedValueConstraint(FlatBufferBuilder builder, EProcessedValueType Type = EProcessedValueType.Constant, TConstraintValue Value_type = TConstraintValue.NONE, int ValueOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValue(builder, ValueOffset);
		AddValueType(builder, Value_type);
		AddType(builder, Type);
		return EndIProcessedValueConstraint(builder);
	}

	public static void StartIProcessedValueConstraint(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EProcessedValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddValueType(FlatBufferBuilder builder, TConstraintValue valueType)
	{
		builder.AddByte(1, (byte)valueType, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int valueOffset)
	{
		builder.AddOffset(2, valueOffset, 0);
	}

	public static Offset<IProcessedValueConstraint> EndIProcessedValueConstraint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProcessedValueConstraint>(builder.EndTable());
	}

	public IProcessedValueConstraintT UnPack()
	{
		IProcessedValueConstraintT processedValueConstraintT = new IProcessedValueConstraintT();
		UnPackTo(processedValueConstraintT);
		return processedValueConstraintT;
	}

	public void UnPackTo(IProcessedValueConstraintT _o)
	{
		_o.Type = Type;
		_o.Value = new TConstraintValueUnion();
		_o.Value.Type = ValueType;
		switch (ValueType)
		{
		case TConstraintValue.IConstraintValueClamp:
			_o.Value.Value = (this.Value<IConstraintValueClamp>().HasValue ? this.Value<IConstraintValueClamp>().Value.UnPack() : null);
			break;
		case TConstraintValue.IConstraintValueMax:
			_o.Value.Value = (this.Value<IConstraintValueMax>().HasValue ? this.Value<IConstraintValueMax>().Value.UnPack() : null);
			break;
		case TConstraintValue.IConstraintValueMin:
			_o.Value.Value = (this.Value<IConstraintValueMin>().HasValue ? this.Value<IConstraintValueMin>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IProcessedValueConstraint> Pack(FlatBufferBuilder builder, IProcessedValueConstraintT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TConstraintValue value_type = ((_o.Value != null) ? _o.Value.Type : TConstraintValue.NONE);
		int valueOffset = ((_o.Value != null) ? TConstraintValueUnion.Pack(builder, _o.Value) : 0);
		return CreateIProcessedValueConstraint(builder, _o.Type, value_type, valueOffset);
	}
}
