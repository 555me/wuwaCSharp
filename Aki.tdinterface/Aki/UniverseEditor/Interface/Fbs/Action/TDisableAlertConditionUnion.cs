using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TDisableAlertConditionUnion
{
	public TDisableAlertCondition Type { get; set; }

	public object Value { get; set; }

	public TDisableAlertConditionUnion()
	{
		Type = TDisableAlertCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableAlertAreaDungeonConditionT AsIDisableAlertAreaDungeonCondition()
	{
		return As<IDisableAlertAreaDungeonConditionT>();
	}

	public static TDisableAlertConditionUnion FromIDisableAlertAreaDungeonCondition(IDisableAlertAreaDungeonConditionT _idisablealertareadungeoncondition)
	{
		return new TDisableAlertConditionUnion
		{
			Type = TDisableAlertCondition.IDisableAlertAreaDungeonCondition,
			Value = _idisablealertareadungeoncondition
		};
	}

	public IDisableAlertAreaQuestConditionT AsIDisableAlertAreaQuestCondition()
	{
		return As<IDisableAlertAreaQuestConditionT>();
	}

	public static TDisableAlertConditionUnion FromIDisableAlertAreaQuestCondition(IDisableAlertAreaQuestConditionT _idisablealertareaquestcondition)
	{
		return new TDisableAlertConditionUnion
		{
			Type = TDisableAlertCondition.IDisableAlertAreaQuestCondition,
			Value = _idisablealertareaquestcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDisableAlertConditionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDisableAlertCondition.IDisableAlertAreaDungeonCondition => IDisableAlertAreaDungeonCondition.Pack(builder, _o.AsIDisableAlertAreaDungeonCondition()).Value, 
			TDisableAlertCondition.IDisableAlertAreaQuestCondition => IDisableAlertAreaQuestCondition.Pack(builder, _o.AsIDisableAlertAreaQuestCondition()).Value, 
			_ => 0, 
		};
	}
}
