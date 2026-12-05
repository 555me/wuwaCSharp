using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TVarValueUnion
{
	public TVarValue Type { get; set; }

	public object Value { get; set; }

	public TVarValueUnion()
	{
		Type = TVarValue.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public BooleanValueT AsBooleanValue()
	{
		return As<BooleanValueT>();
	}

	public static TVarValueUnion FromBooleanValue(BooleanValueT _booleanvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.BooleanValue,
			Value = _booleanvalue
		};
	}

	public IntValueT AsIntValue()
	{
		return As<IntValueT>();
	}

	public static TVarValueUnion FromIntValue(IntValueT _intvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.IntValue,
			Value = _intvalue
		};
	}

	public FloatValueT AsFloatValue()
	{
		return As<FloatValueT>();
	}

	public static TVarValueUnion FromFloatValue(FloatValueT _floatvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.FloatValue,
			Value = _floatvalue
		};
	}

	public StringValueT AsStringValue()
	{
		return As<StringValueT>();
	}

	public static TVarValueUnion FromStringValue(StringValueT _stringvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.StringValue,
			Value = _stringvalue
		};
	}

	public QuestStateValueT AsQuestStateValue()
	{
		return As<QuestStateValueT>();
	}

	public static TVarValueUnion FromQuestStateValue(QuestStateValueT _queststatevalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.QuestStateValue,
			Value = _queststatevalue
		};
	}

	public EntityValueT AsEntityValue()
	{
		return As<EntityValueT>();
	}

	public static TVarValueUnion FromEntityValue(EntityValueT _entityvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.EntityValue,
			Value = _entityvalue
		};
	}

	public QuestValueT AsQuestValue()
	{
		return As<QuestValueT>();
	}

	public static TVarValueUnion FromQuestValue(QuestValueT _questvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.QuestValue,
			Value = _questvalue
		};
	}

	public PrefabValueT AsPrefabValue()
	{
		return As<PrefabValueT>();
	}

	public static TVarValueUnion FromPrefabValue(PrefabValueT _prefabvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.PrefabValue,
			Value = _prefabvalue
		};
	}

	public TransformValueT AsTransformValue()
	{
		return As<TransformValueT>();
	}

	public static TVarValueUnion FromTransformValue(TransformValueT _transformvalue)
	{
		return new TVarValueUnion
		{
			Type = TVarValue.TransformValue,
			Value = _transformvalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVarValueUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVarValue.BooleanValue => BooleanValue.Pack(builder, _o.AsBooleanValue()).Value, 
			TVarValue.IntValue => IntValue.Pack(builder, _o.AsIntValue()).Value, 
			TVarValue.FloatValue => FloatValue.Pack(builder, _o.AsFloatValue()).Value, 
			TVarValue.StringValue => StringValue.Pack(builder, _o.AsStringValue()).Value, 
			TVarValue.QuestStateValue => QuestStateValue.Pack(builder, _o.AsQuestStateValue()).Value, 
			TVarValue.EntityValue => EntityValue.Pack(builder, _o.AsEntityValue()).Value, 
			TVarValue.QuestValue => QuestValue.Pack(builder, _o.AsQuestValue()).Value, 
			TVarValue.PrefabValue => PrefabValue.Pack(builder, _o.AsPrefabValue()).Value, 
			TVarValue.TransformValue => TransformValue.Pack(builder, _o.AsTransformValue()).Value, 
			_ => 0, 
		};
	}
}
