using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcSpecialMarkBase_UnionUnion
{
	public INpcSpecialMarkBase_Union Type { get; set; }

	public object Value { get; set; }

	public INpcSpecialMarkBase_UnionUnion()
	{
		Type = INpcSpecialMarkBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcSpecialMarkBaseT AsINpcSpecialMarkBase()
	{
		return As<INpcSpecialMarkBaseT>();
	}

	public static INpcSpecialMarkBase_UnionUnion FromINpcSpecialMarkBase(INpcSpecialMarkBaseT _inpcspecialmarkbase)
	{
		return new INpcSpecialMarkBase_UnionUnion
		{
			Type = INpcSpecialMarkBase_Union.INpcSpecialMarkBase,
			Value = _inpcspecialmarkbase
		};
	}

	public INpcSpecialMarkTrafficLightT AsINpcSpecialMarkTrafficLight()
	{
		return As<INpcSpecialMarkTrafficLightT>();
	}

	public static INpcSpecialMarkBase_UnionUnion FromINpcSpecialMarkTrafficLight(INpcSpecialMarkTrafficLightT _inpcspecialmarktrafficlight)
	{
		return new INpcSpecialMarkBase_UnionUnion
		{
			Type = INpcSpecialMarkBase_Union.INpcSpecialMarkTrafficLight,
			Value = _inpcspecialmarktrafficlight
		};
	}

	public INpcSpecialMarkIgnoreCameraHideNpcT AsINpcSpecialMarkIgnoreCameraHideNpc()
	{
		return As<INpcSpecialMarkIgnoreCameraHideNpcT>();
	}

	public static INpcSpecialMarkBase_UnionUnion FromINpcSpecialMarkIgnoreCameraHideNpc(INpcSpecialMarkIgnoreCameraHideNpcT _inpcspecialmarkignorecamerahidenpc)
	{
		return new INpcSpecialMarkBase_UnionUnion
		{
			Type = INpcSpecialMarkBase_Union.INpcSpecialMarkIgnoreCameraHideNpc,
			Value = _inpcspecialmarkignorecamerahidenpc
		};
	}

	public INpcSpecialMarkTriggerBlueprintFootprintEventT AsINpcSpecialMarkTriggerBlueprintFootprintEvent()
	{
		return As<INpcSpecialMarkTriggerBlueprintFootprintEventT>();
	}

	public static INpcSpecialMarkBase_UnionUnion FromINpcSpecialMarkTriggerBlueprintFootprintEvent(INpcSpecialMarkTriggerBlueprintFootprintEventT _inpcspecialmarktriggerblueprintfootprintevent)
	{
		return new INpcSpecialMarkBase_UnionUnion
		{
			Type = INpcSpecialMarkBase_Union.INpcSpecialMarkTriggerBlueprintFootprintEvent,
			Value = _inpcspecialmarktriggerblueprintfootprintevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcSpecialMarkBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcSpecialMarkBase_Union.INpcSpecialMarkBase => INpcSpecialMarkBase.Pack(builder, _o.AsINpcSpecialMarkBase()).Value, 
			INpcSpecialMarkBase_Union.INpcSpecialMarkTrafficLight => INpcSpecialMarkTrafficLight.Pack(builder, _o.AsINpcSpecialMarkTrafficLight()).Value, 
			INpcSpecialMarkBase_Union.INpcSpecialMarkIgnoreCameraHideNpc => INpcSpecialMarkIgnoreCameraHideNpc.Pack(builder, _o.AsINpcSpecialMarkIgnoreCameraHideNpc()).Value, 
			INpcSpecialMarkBase_Union.INpcSpecialMarkTriggerBlueprintFootprintEvent => INpcSpecialMarkTriggerBlueprintFootprintEvent.Pack(builder, _o.AsINpcSpecialMarkTriggerBlueprintFootprintEvent()).Value, 
			_ => 0, 
		};
	}
}
