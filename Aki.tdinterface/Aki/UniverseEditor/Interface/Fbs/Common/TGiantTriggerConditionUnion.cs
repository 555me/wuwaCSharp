using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TGiantTriggerConditionUnion
{
	public TGiantTriggerCondition Type { get; set; }

	public object Value { get; set; }

	public TGiantTriggerConditionUnion()
	{
		Type = TGiantTriggerCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantTriggerEnterAreaT AsIGiantTriggerEnterArea()
	{
		return As<IGiantTriggerEnterAreaT>();
	}

	public static TGiantTriggerConditionUnion FromIGiantTriggerEnterArea(IGiantTriggerEnterAreaT _igianttriggerenterarea)
	{
		return new TGiantTriggerConditionUnion
		{
			Type = TGiantTriggerCondition.IGiantTriggerEnterArea,
			Value = _igianttriggerenterarea
		};
	}

	public IGiantTriggerRoleStateT AsIGiantTriggerRoleState()
	{
		return As<IGiantTriggerRoleStateT>();
	}

	public static TGiantTriggerConditionUnion FromIGiantTriggerRoleState(IGiantTriggerRoleStateT _igianttriggerrolestate)
	{
		return new TGiantTriggerConditionUnion
		{
			Type = TGiantTriggerCondition.IGiantTriggerRoleState,
			Value = _igianttriggerrolestate
		};
	}

	public IGiantTriggerStableValueT AsIGiantTriggerStableValue()
	{
		return As<IGiantTriggerStableValueT>();
	}

	public static TGiantTriggerConditionUnion FromIGiantTriggerStableValue(IGiantTriggerStableValueT _igianttriggerstablevalue)
	{
		return new TGiantTriggerConditionUnion
		{
			Type = TGiantTriggerCondition.IGiantTriggerStableValue,
			Value = _igianttriggerstablevalue
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGiantTriggerConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGiantTriggerCondition.IGiantTriggerEnterArea => IGiantTriggerEnterArea.Pack(builder, _o.AsIGiantTriggerEnterArea()).Value, 
			TGiantTriggerCondition.IGiantTriggerRoleState => IGiantTriggerRoleState.Pack(builder, _o.AsIGiantTriggerRoleState()).Value, 
			TGiantTriggerCondition.IGiantTriggerStableValue => IGiantTriggerStableValue.Pack(builder, _o.AsIGiantTriggerStableValue()).Value, 
			_ => 0, 
		};
	}
}
