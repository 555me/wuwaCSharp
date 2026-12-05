using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TConditionDebugDataUnion
{
	public TConditionDebugData Type { get; set; }

	public object Value { get; set; }

	public TConditionDebugDataUnion()
	{
		Type = TConditionDebugData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBaseAccessQuestDebugDataT AsIBaseAccessQuestDebugData()
	{
		return As<IBaseAccessQuestDebugDataT>();
	}

	public static TConditionDebugDataUnion FromIBaseAccessQuestDebugData(IBaseAccessQuestDebugDataT _ibaseaccessquestdebugdata)
	{
		return new TConditionDebugDataUnion
		{
			Type = TConditionDebugData.IBaseAccessQuestDebugData,
			Value = _ibaseaccessquestdebugdata
		};
	}

	public ICondition2DebugDataT AsICondition2DebugData()
	{
		return As<ICondition2DebugDataT>();
	}

	public static TConditionDebugDataUnion FromICondition2DebugData(ICondition2DebugDataT _icondition2debugdata)
	{
		return new TConditionDebugDataUnion
		{
			Type = TConditionDebugData.ICondition2DebugData,
			Value = _icondition2debugdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TConditionDebugDataUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TConditionDebugData.IBaseAccessQuestDebugData => IBaseAccessQuestDebugData.Pack(builder, _o.AsIBaseAccessQuestDebugData()).Value, 
			TConditionDebugData.ICondition2DebugData => ICondition2DebugData.Pack(builder, _o.AsICondition2DebugData()).Value, 
			_ => 0, 
		};
	}
}
