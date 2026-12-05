using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantTriggerType_UnionUnion
{
	public IGiantTriggerType_Union Type { get; set; }

	public object Value { get; set; }

	public IGiantTriggerType_UnionUnion()
	{
		Type = IGiantTriggerType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantTriggerTypeT AsIGiantTriggerType()
	{
		return As<IGiantTriggerTypeT>();
	}

	public static IGiantTriggerType_UnionUnion FromIGiantTriggerType(IGiantTriggerTypeT _igianttriggertype)
	{
		return new IGiantTriggerType_UnionUnion
		{
			Type = IGiantTriggerType_Union.IGiantTriggerType,
			Value = _igianttriggertype
		};
	}

	public IGiantTriggerRoleStateT AsIGiantTriggerRoleState()
	{
		return As<IGiantTriggerRoleStateT>();
	}

	public static IGiantTriggerType_UnionUnion FromIGiantTriggerRoleState(IGiantTriggerRoleStateT _igianttriggerrolestate)
	{
		return new IGiantTriggerType_UnionUnion
		{
			Type = IGiantTriggerType_Union.IGiantTriggerRoleState,
			Value = _igianttriggerrolestate
		};
	}

	public IGiantTriggerStableValueT AsIGiantTriggerStableValue()
	{
		return As<IGiantTriggerStableValueT>();
	}

	public static IGiantTriggerType_UnionUnion FromIGiantTriggerStableValue(IGiantTriggerStableValueT _igianttriggerstablevalue)
	{
		return new IGiantTriggerType_UnionUnion
		{
			Type = IGiantTriggerType_Union.IGiantTriggerStableValue,
			Value = _igianttriggerstablevalue
		};
	}

	public IGiantTriggerEnterAreaT AsIGiantTriggerEnterArea()
	{
		return As<IGiantTriggerEnterAreaT>();
	}

	public static IGiantTriggerType_UnionUnion FromIGiantTriggerEnterArea(IGiantTriggerEnterAreaT _igianttriggerenterarea)
	{
		return new IGiantTriggerType_UnionUnion
		{
			Type = IGiantTriggerType_Union.IGiantTriggerEnterArea,
			Value = _igianttriggerenterarea
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGiantTriggerType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGiantTriggerType_Union.IGiantTriggerType => IGiantTriggerType.Pack(builder, _o.AsIGiantTriggerType()).Value, 
			IGiantTriggerType_Union.IGiantTriggerRoleState => IGiantTriggerRoleState.Pack(builder, _o.AsIGiantTriggerRoleState()).Value, 
			IGiantTriggerType_Union.IGiantTriggerStableValue => IGiantTriggerStableValue.Pack(builder, _o.AsIGiantTriggerStableValue()).Value, 
			IGiantTriggerType_Union.IGiantTriggerEnterArea => IGiantTriggerEnterArea.Pack(builder, _o.AsIGiantTriggerEnterArea()).Value, 
			_ => 0, 
		};
	}
}
