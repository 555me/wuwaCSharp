using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNumberVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TVarValue ValueType
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ISetNumberVar GetRootAsISetNumberVar(ByteBuffer _bb)
	{
		return GetRootAsISetNumberVar(_bb, default);
	}

	public static ISetNumberVar GetRootAsISetNumberVar(ByteBuffer _bb, ISetNumberVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNumberVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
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

	public static Offset<ISetNumberVar> CreateISetNumberVar(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), TVarValue Value_type = TVarValue.NONE, int ValueOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValue(builder, ValueOffset);
		AddName(builder, NameOffset);
		AddValueType(builder, Value_type);
		return EndISetNumberVar(builder);
	}

	public static void StartISetNumberVar(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddValueType(FlatBufferBuilder builder, TVarValue valueType)
	{
		builder.AddByte(1, (byte)valueType, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int valueOffset)
	{
		builder.AddOffset(2, valueOffset, 0);
	}

	public static Offset<ISetNumberVar> EndISetNumberVar(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetNumberVar>(builder.EndTable());
	}

	public ISetNumberVarT UnPack()
	{
		ISetNumberVarT setNumberVarT = new ISetNumberVarT();
		UnPackTo(setNumberVarT);
		return setNumberVarT;
	}

	public void UnPackTo(ISetNumberVarT _o)
	{
		_o.Name = Name;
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

	public static Offset<ISetNumberVar> Pack(FlatBufferBuilder builder, ISetNumberVarT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		TVarValue value_type = ((_o.Value != null) ? _o.Value.Type : TVarValue.NONE);
		int valueOffset = ((_o.Value != null) ? TVarValueUnion.Pack(builder, _o.Value) : 0);
		return CreateISetNumberVar(builder, nameOffset, value_type, valueOffset);
	}
}
