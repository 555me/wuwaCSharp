using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IConstVarRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarValue ValueType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConstVarRef GetRootAsIConstVarRef(ByteBuffer _bb)
	{
		return GetRootAsIConstVarRef(_bb, default);
	}

	public static IConstVarRef GetRootAsIConstVarRef(ByteBuffer _bb, IConstVarRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstVarRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue ValueAsBooleanValue()
	{
		return this.Value<BooleanValue>().Value;
	}

	public IntValue ValueAsIntValue()
	{
		return this.Value<IntValue>().Value;
	}

	public FloatValue ValueAsFloatValue()
	{
		return this.Value<FloatValue>().Value;
	}

	public StringValue ValueAsStringValue()
	{
		return this.Value<StringValue>().Value;
	}

	public QuestStateValue ValueAsQuestStateValue()
	{
		return this.Value<QuestStateValue>().Value;
	}

	public EntityValue ValueAsEntityValue()
	{
		return this.Value<EntityValue>().Value;
	}

	public QuestValue ValueAsQuestValue()
	{
		return this.Value<QuestValue>().Value;
	}

	public PrefabValue ValueAsPrefabValue()
	{
		return this.Value<PrefabValue>().Value;
	}

	public TransformValue ValueAsTransformValue()
	{
		return this.Value<TransformValue>().Value;
	}

	public static Offset<IConstVarRef> CreateIConstVarRef(FlatBufferBuilder builder, EVar Type = EVar.Boolean, EVarRefSource Source = EVarRefSource.Constant, TVarValue Value_type = TVarValue.NONE, int ValueOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddValue(builder, ValueOffset);
		AddValueType(builder, Value_type);
		AddSource(builder, Source);
		AddType(builder, Type);
		return EndIConstVarRef(builder);
	}

	public static void StartIConstVarRef(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSource(FlatBufferBuilder builder, EVarRefSource source)
	{
		builder.AddByte(1, (byte)source, (byte)0);
	}

	public static void AddValueType(FlatBufferBuilder builder, TVarValue valueType)
	{
		builder.AddByte(2, (byte)valueType, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int valueOffset)
	{
		builder.AddOffset(3, valueOffset, 0);
	}

	public static Offset<IConstVarRef> EndIConstVarRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConstVarRef>(builder.EndTable());
	}

	public IConstVarRefT UnPack()
	{
		IConstVarRefT constVarRefT = new IConstVarRefT();
		UnPackTo(constVarRefT);
		return constVarRefT;
	}

	public void UnPackTo(IConstVarRefT _o)
	{
		_o.Type = Type;
		_o.Source = Source;
		_o.Value = new TVarValueUnion();
		_o.Value.Type = ValueType;
		switch (ValueType)
		{
		case TVarValue.BooleanValue:
			_o.Value.Value = (this.Value<BooleanValue>().HasValue ? this.Value<BooleanValue>().Value.UnPack() : null);
			break;
		case TVarValue.IntValue:
			_o.Value.Value = (this.Value<IntValue>().HasValue ? this.Value<IntValue>().Value.UnPack() : null);
			break;
		case TVarValue.FloatValue:
			_o.Value.Value = (this.Value<FloatValue>().HasValue ? this.Value<FloatValue>().Value.UnPack() : null);
			break;
		case TVarValue.StringValue:
			_o.Value.Value = (this.Value<StringValue>().HasValue ? this.Value<StringValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestStateValue:
			_o.Value.Value = (this.Value<QuestStateValue>().HasValue ? this.Value<QuestStateValue>().Value.UnPack() : null);
			break;
		case TVarValue.EntityValue:
			_o.Value.Value = (this.Value<EntityValue>().HasValue ? this.Value<EntityValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestValue:
			_o.Value.Value = (this.Value<QuestValue>().HasValue ? this.Value<QuestValue>().Value.UnPack() : null);
			break;
		case TVarValue.PrefabValue:
			_o.Value.Value = (this.Value<PrefabValue>().HasValue ? this.Value<PrefabValue>().Value.UnPack() : null);
			break;
		case TVarValue.TransformValue:
			_o.Value.Value = (this.Value<TransformValue>().HasValue ? this.Value<TransformValue>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IConstVarRef> Pack(FlatBufferBuilder builder, IConstVarRefT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarValue value_type = ((_o.Value != null) ? _o.Value.Type : TVarValue.NONE);
		int valueOffset = ((_o.Value != null) ? TVarValueUnion.Pack(builder, _o.Value) : 0);
		return CreateIConstVarRef(builder, _o.Type, _o.Source, value_type, valueOffset);
	}
}
