using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableAlertAreaCondition_UnionUnion
{
	public IDisableAlertAreaCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IDisableAlertAreaCondition_UnionUnion()
	{
		Type = IDisableAlertAreaCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableAlertAreaConditionT AsIDisableAlertAreaCondition()
	{
		return As<IDisableAlertAreaConditionT>();
	}

	public static IDisableAlertAreaCondition_UnionUnion FromIDisableAlertAreaCondition(IDisableAlertAreaConditionT _idisablealertareacondition)
	{
		return new IDisableAlertAreaCondition_UnionUnion
		{
			Type = IDisableAlertAreaCondition_Union.IDisableAlertAreaCondition,
			Value = _idisablealertareacondition
		};
	}

	public IDisableAlertAreaDungeonConditionT AsIDisableAlertAreaDungeonCondition()
	{
		return As<IDisableAlertAreaDungeonConditionT>();
	}

	public static IDisableAlertAreaCondition_UnionUnion FromIDisableAlertAreaDungeonCondition(IDisableAlertAreaDungeonConditionT _idisablealertareadungeoncondition)
	{
		return new IDisableAlertAreaCondition_UnionUnion
		{
			Type = IDisableAlertAreaCondition_Union.IDisableAlertAreaDungeonCondition,
			Value = _idisablealertareadungeoncondition
		};
	}

	public IDisableAlertAreaQuestConditionT AsIDisableAlertAreaQuestCondition()
	{
		return As<IDisableAlertAreaQuestConditionT>();
	}

	public static IDisableAlertAreaCondition_UnionUnion FromIDisableAlertAreaQuestCondition(IDisableAlertAreaQuestConditionT _idisablealertareaquestcondition)
	{
		return new IDisableAlertAreaCondition_UnionUnion
		{
			Type = IDisableAlertAreaCondition_Union.IDisableAlertAreaQuestCondition,
			Value = _idisablealertareaquestcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDisableAlertAreaCondition_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDisableAlertAreaCondition_Union.IDisableAlertAreaCondition => IDisableAlertAreaCondition.Pack(builder, _o.AsIDisableAlertAreaCondition()).Value, 
			IDisableAlertAreaCondition_Union.IDisableAlertAreaDungeonCondition => IDisableAlertAreaDungeonCondition.Pack(builder, _o.AsIDisableAlertAreaDungeonCondition()).Value, 
			IDisableAlertAreaCondition_Union.IDisableAlertAreaQuestCondition => IDisableAlertAreaQuestCondition.Pack(builder, _o.AsIDisableAlertAreaQuestCondition()).Value, 
			_ => 0, 
		};
	}
}
