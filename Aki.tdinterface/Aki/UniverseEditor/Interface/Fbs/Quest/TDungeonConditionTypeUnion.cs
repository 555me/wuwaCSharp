using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TDungeonConditionTypeUnion
{
	public TDungeonConditionType Type { get; set; }

	public object Value { get; set; }

	public TDungeonConditionTypeUnion()
	{
		Type = TDungeonConditionType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDungeonIdConditionT AsIDungeonIdCondition()
	{
		return As<IDungeonIdConditionT>();
	}

	public static TDungeonConditionTypeUnion FromIDungeonIdCondition(IDungeonIdConditionT _idungeonidcondition)
	{
		return new TDungeonConditionTypeUnion
		{
			Type = TDungeonConditionType.IDungeonIdCondition,
			Value = _idungeonidcondition
		};
	}

	public IDungeonSubTypeConditionT AsIDungeonSubTypeCondition()
	{
		return As<IDungeonSubTypeConditionT>();
	}

	public static TDungeonConditionTypeUnion FromIDungeonSubTypeCondition(IDungeonSubTypeConditionT _idungeonsubtypecondition)
	{
		return new TDungeonConditionTypeUnion
		{
			Type = TDungeonConditionType.IDungeonSubTypeCondition,
			Value = _idungeonsubtypecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDungeonConditionTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDungeonConditionType.IDungeonIdCondition => IDungeonIdCondition.Pack(builder, _o.AsIDungeonIdCondition()).Value, 
			TDungeonConditionType.IDungeonSubTypeCondition => IDungeonSubTypeCondition.Pack(builder, _o.AsIDungeonSubTypeCondition()).Value, 
			_ => 0, 
		};
	}
}
