using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TEnterDungeonUnion
{
	public TEnterDungeon Type { get; set; }

	public object Value { get; set; }

	public TEnterDungeonUnion()
	{
		Type = TEnterDungeon.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnterDungeonIdConditionT AsIEnterDungeonIdCondition()
	{
		return As<IEnterDungeonIdConditionT>();
	}

	public static TEnterDungeonUnion FromIEnterDungeonIdCondition(IEnterDungeonIdConditionT _ienterdungeonidcondition)
	{
		return new TEnterDungeonUnion
		{
			Type = TEnterDungeon.IEnterDungeonIdCondition,
			Value = _ienterdungeonidcondition
		};
	}

	public IEnterDungeonSubTypeConditionT AsIEnterDungeonSubTypeCondition()
	{
		return As<IEnterDungeonSubTypeConditionT>();
	}

	public static TEnterDungeonUnion FromIEnterDungeonSubTypeCondition(IEnterDungeonSubTypeConditionT _ienterdungeonsubtypecondition)
	{
		return new TEnterDungeonUnion
		{
			Type = TEnterDungeon.IEnterDungeonSubTypeCondition,
			Value = _ienterdungeonsubtypecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEnterDungeonUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEnterDungeon.IEnterDungeonIdCondition => IEnterDungeonIdCondition.Pack(builder, _o.AsIEnterDungeonIdCondition()).Value, 
			TEnterDungeon.IEnterDungeonSubTypeCondition => IEnterDungeonSubTypeCondition.Pack(builder, _o.AsIEnterDungeonSubTypeCondition()).Value, 
			_ => 0, 
		};
	}
}
