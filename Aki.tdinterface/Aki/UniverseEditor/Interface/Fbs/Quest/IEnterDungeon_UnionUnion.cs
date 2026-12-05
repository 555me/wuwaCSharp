using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnterDungeon_UnionUnion
{
	public IEnterDungeon_Union Type { get; set; }

	public object Value { get; set; }

	public IEnterDungeon_UnionUnion()
	{
		Type = IEnterDungeon_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnterDungeonT AsIEnterDungeon()
	{
		return As<IEnterDungeonT>();
	}

	public static IEnterDungeon_UnionUnion FromIEnterDungeon(IEnterDungeonT _ienterdungeon)
	{
		return new IEnterDungeon_UnionUnion
		{
			Type = IEnterDungeon_Union.IEnterDungeon,
			Value = _ienterdungeon
		};
	}

	public IEnterDungeonIdConditionT AsIEnterDungeonIdCondition()
	{
		return As<IEnterDungeonIdConditionT>();
	}

	public static IEnterDungeon_UnionUnion FromIEnterDungeonIdCondition(IEnterDungeonIdConditionT _ienterdungeonidcondition)
	{
		return new IEnterDungeon_UnionUnion
		{
			Type = IEnterDungeon_Union.IEnterDungeonIdCondition,
			Value = _ienterdungeonidcondition
		};
	}

	public IEnterDungeonSubTypeConditionT AsIEnterDungeonSubTypeCondition()
	{
		return As<IEnterDungeonSubTypeConditionT>();
	}

	public static IEnterDungeon_UnionUnion FromIEnterDungeonSubTypeCondition(IEnterDungeonSubTypeConditionT _ienterdungeonsubtypecondition)
	{
		return new IEnterDungeon_UnionUnion
		{
			Type = IEnterDungeon_Union.IEnterDungeonSubTypeCondition,
			Value = _ienterdungeonsubtypecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnterDungeon_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnterDungeon_Union.IEnterDungeon => IEnterDungeon.Pack(builder, _o.AsIEnterDungeon()).Value, 
			IEnterDungeon_Union.IEnterDungeonIdCondition => IEnterDungeonIdCondition.Pack(builder, _o.AsIEnterDungeonIdCondition()).Value, 
			IEnterDungeon_Union.IEnterDungeonSubTypeCondition => IEnterDungeonSubTypeCondition.Pack(builder, _o.AsIEnterDungeonSubTypeCondition()).Value, 
			_ => 0, 
		};
	}
}
