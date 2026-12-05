using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDungeonCondition_UnionUnion
{
	public IDungeonCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IDungeonCondition_UnionUnion()
	{
		Type = IDungeonCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDungeonConditionT AsIDungeonCondition()
	{
		return As<IDungeonConditionT>();
	}

	public static IDungeonCondition_UnionUnion FromIDungeonCondition(IDungeonConditionT _idungeoncondition)
	{
		return new IDungeonCondition_UnionUnion
		{
			Type = IDungeonCondition_Union.IDungeonCondition,
			Value = _idungeoncondition
		};
	}

	public IDungeonIdConditionT AsIDungeonIdCondition()
	{
		return As<IDungeonIdConditionT>();
	}

	public static IDungeonCondition_UnionUnion FromIDungeonIdCondition(IDungeonIdConditionT _idungeonidcondition)
	{
		return new IDungeonCondition_UnionUnion
		{
			Type = IDungeonCondition_Union.IDungeonIdCondition,
			Value = _idungeonidcondition
		};
	}

	public IDungeonSubTypeConditionT AsIDungeonSubTypeCondition()
	{
		return As<IDungeonSubTypeConditionT>();
	}

	public static IDungeonCondition_UnionUnion FromIDungeonSubTypeCondition(IDungeonSubTypeConditionT _idungeonsubtypecondition)
	{
		return new IDungeonCondition_UnionUnion
		{
			Type = IDungeonCondition_Union.IDungeonSubTypeCondition,
			Value = _idungeonsubtypecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDungeonCondition_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDungeonCondition_Union.IDungeonCondition => IDungeonCondition.Pack(builder, _o.AsIDungeonCondition()).Value, 
			IDungeonCondition_Union.IDungeonIdCondition => IDungeonIdCondition.Pack(builder, _o.AsIDungeonIdCondition()).Value, 
			IDungeonCondition_Union.IDungeonSubTypeCondition => IDungeonSubTypeCondition.Pack(builder, _o.AsIDungeonSubTypeCondition()).Value, 
			_ => 0, 
		};
	}
}
