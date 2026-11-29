using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IConditionDebugData_UnionUnion
{
	public IConditionDebugData_Union Type { get; set; }

	public object Value { get; set; }

	public IConditionDebugData_UnionUnion()
	{
		Type = IConditionDebugData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConditionDebugDataT AsIConditionDebugData()
	{
		return As<IConditionDebugDataT>();
	}

	public static IConditionDebugData_UnionUnion FromIConditionDebugData(IConditionDebugDataT _iconditiondebugdata)
	{
		return new IConditionDebugData_UnionUnion
		{
			Type = IConditionDebugData_Union.IConditionDebugData,
			Value = _iconditiondebugdata
		};
	}

	public IBaseAccessQuestDebugDataT AsIBaseAccessQuestDebugData()
	{
		return As<IBaseAccessQuestDebugDataT>();
	}

	public static IConditionDebugData_UnionUnion FromIBaseAccessQuestDebugData(IBaseAccessQuestDebugDataT _ibaseaccessquestdebugdata)
	{
		return new IConditionDebugData_UnionUnion
		{
			Type = IConditionDebugData_Union.IBaseAccessQuestDebugData,
			Value = _ibaseaccessquestdebugdata
		};
	}

	public ICondition2DebugDataT AsICondition2DebugData()
	{
		return As<ICondition2DebugDataT>();
	}

	public static IConditionDebugData_UnionUnion FromICondition2DebugData(ICondition2DebugDataT _icondition2debugdata)
	{
		return new IConditionDebugData_UnionUnion
		{
			Type = IConditionDebugData_Union.ICondition2DebugData,
			Value = _icondition2debugdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IConditionDebugData_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IConditionDebugData_Union.IConditionDebugData => IConditionDebugData.Pack(builder, _o.AsIConditionDebugData()).Value, 
			IConditionDebugData_Union.IBaseAccessQuestDebugData => IBaseAccessQuestDebugData.Pack(builder, _o.AsIBaseAccessQuestDebugData()).Value, 
			IConditionDebugData_Union.ICondition2DebugData => ICondition2DebugData.Pack(builder, _o.AsICondition2DebugData()).Value, 
			_ => 0, 
		};
	}
}
