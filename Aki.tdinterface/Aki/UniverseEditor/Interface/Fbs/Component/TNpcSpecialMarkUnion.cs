using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNpcSpecialMarkUnion
{
	public TNpcSpecialMark Type { get; set; }

	public object Value { get; set; }

	public TNpcSpecialMarkUnion()
	{
		Type = TNpcSpecialMark.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcSpecialMarkIgnoreCameraHideNpcT AsINpcSpecialMarkIgnoreCameraHideNpc()
	{
		return As<INpcSpecialMarkIgnoreCameraHideNpcT>();
	}

	public static TNpcSpecialMarkUnion FromINpcSpecialMarkIgnoreCameraHideNpc(INpcSpecialMarkIgnoreCameraHideNpcT _inpcspecialmarkignorecamerahidenpc)
	{
		return new TNpcSpecialMarkUnion
		{
			Type = TNpcSpecialMark.INpcSpecialMarkIgnoreCameraHideNpc,
			Value = _inpcspecialmarkignorecamerahidenpc
		};
	}

	public INpcSpecialMarkTrafficLightT AsINpcSpecialMarkTrafficLight()
	{
		return As<INpcSpecialMarkTrafficLightT>();
	}

	public static TNpcSpecialMarkUnion FromINpcSpecialMarkTrafficLight(INpcSpecialMarkTrafficLightT _inpcspecialmarktrafficlight)
	{
		return new TNpcSpecialMarkUnion
		{
			Type = TNpcSpecialMark.INpcSpecialMarkTrafficLight,
			Value = _inpcspecialmarktrafficlight
		};
	}

	public INpcSpecialMarkTriggerBlueprintFootprintEventT AsINpcSpecialMarkTriggerBlueprintFootprintEvent()
	{
		return As<INpcSpecialMarkTriggerBlueprintFootprintEventT>();
	}

	public static TNpcSpecialMarkUnion FromINpcSpecialMarkTriggerBlueprintFootprintEvent(INpcSpecialMarkTriggerBlueprintFootprintEventT _inpcspecialmarktriggerblueprintfootprintevent)
	{
		return new TNpcSpecialMarkUnion
		{
			Type = TNpcSpecialMark.INpcSpecialMarkTriggerBlueprintFootprintEvent,
			Value = _inpcspecialmarktriggerblueprintfootprintevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcSpecialMarkUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcSpecialMark.INpcSpecialMarkIgnoreCameraHideNpc => INpcSpecialMarkIgnoreCameraHideNpc.Pack(builder, _o.AsINpcSpecialMarkIgnoreCameraHideNpc()).Value, 
			TNpcSpecialMark.INpcSpecialMarkTrafficLight => INpcSpecialMarkTrafficLight.Pack(builder, _o.AsINpcSpecialMarkTrafficLight()).Value, 
			TNpcSpecialMark.INpcSpecialMarkTriggerBlueprintFootprintEvent => INpcSpecialMarkTriggerBlueprintFootprintEvent.Pack(builder, _o.AsINpcSpecialMarkTriggerBlueprintFootprintEvent()).Value, 
			_ => 0, 
		};
	}
}
