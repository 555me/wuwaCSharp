using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventFlyingFlowerEvent_UnionUnion
{
	public IClientEventFlyingFlowerEvent_Union Type { get; set; }

	public object Value { get; set; }

	public IClientEventFlyingFlowerEvent_UnionUnion()
	{
		Type = IClientEventFlyingFlowerEvent_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientEventFlyingFlowerEventT AsIClientEventFlyingFlowerEvent()
	{
		return As<IClientEventFlyingFlowerEventT>();
	}

	public static IClientEventFlyingFlowerEvent_UnionUnion FromIClientEventFlyingFlowerEvent(IClientEventFlyingFlowerEventT _iclienteventflyingflowerevent)
	{
		return new IClientEventFlyingFlowerEvent_UnionUnion
		{
			Type = IClientEventFlyingFlowerEvent_Union.IClientEventFlyingFlowerEvent,
			Value = _iclienteventflyingflowerevent
		};
	}

	public IClientEventFlyingFlowerUpdateSubtitleT AsIClientEventFlyingFlowerUpdateSubtitle()
	{
		return As<IClientEventFlyingFlowerUpdateSubtitleT>();
	}

	public static IClientEventFlyingFlowerEvent_UnionUnion FromIClientEventFlyingFlowerUpdateSubtitle(IClientEventFlyingFlowerUpdateSubtitleT _iclienteventflyingflowerupdatesubtitle)
	{
		return new IClientEventFlyingFlowerEvent_UnionUnion
		{
			Type = IClientEventFlyingFlowerEvent_Union.IClientEventFlyingFlowerUpdateSubtitle,
			Value = _iclienteventflyingflowerupdatesubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientEventFlyingFlowerEvent_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientEventFlyingFlowerEvent_Union.IClientEventFlyingFlowerEvent => IClientEventFlyingFlowerEvent.Pack(builder, _o.AsIClientEventFlyingFlowerEvent()).Value, 
			IClientEventFlyingFlowerEvent_Union.IClientEventFlyingFlowerUpdateSubtitle => IClientEventFlyingFlowerUpdateSubtitle.Pack(builder, _o.AsIClientEventFlyingFlowerUpdateSubtitle()).Value, 
			_ => 0, 
		};
	}
}
