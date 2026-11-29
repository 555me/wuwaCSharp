using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventPianoEvent_UnionUnion
{
	public IClientEventPianoEvent_Union Type { get; set; }

	public object Value { get; set; }

	public IClientEventPianoEvent_UnionUnion()
	{
		Type = IClientEventPianoEvent_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientEventPianoEventT AsIClientEventPianoEvent()
	{
		return As<IClientEventPianoEventT>();
	}

	public static IClientEventPianoEvent_UnionUnion FromIClientEventPianoEvent(IClientEventPianoEventT _iclienteventpianoevent)
	{
		return new IClientEventPianoEvent_UnionUnion
		{
			Type = IClientEventPianoEvent_Union.IClientEventPianoEvent,
			Value = _iclienteventpianoevent
		};
	}

	public IClientEventPianoUpdateSubtitleT AsIClientEventPianoUpdateSubtitle()
	{
		return As<IClientEventPianoUpdateSubtitleT>();
	}

	public static IClientEventPianoEvent_UnionUnion FromIClientEventPianoUpdateSubtitle(IClientEventPianoUpdateSubtitleT _iclienteventpianoupdatesubtitle)
	{
		return new IClientEventPianoEvent_UnionUnion
		{
			Type = IClientEventPianoEvent_Union.IClientEventPianoUpdateSubtitle,
			Value = _iclienteventpianoupdatesubtitle
		};
	}

	public IClientEventPianoSwitchPhaseT AsIClientEventPianoSwitchPhase()
	{
		return As<IClientEventPianoSwitchPhaseT>();
	}

	public static IClientEventPianoEvent_UnionUnion FromIClientEventPianoSwitchPhase(IClientEventPianoSwitchPhaseT _iclienteventpianoswitchphase)
	{
		return new IClientEventPianoEvent_UnionUnion
		{
			Type = IClientEventPianoEvent_Union.IClientEventPianoSwitchPhase,
			Value = _iclienteventpianoswitchphase
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientEventPianoEvent_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientEventPianoEvent_Union.IClientEventPianoEvent => IClientEventPianoEvent.Pack(builder, _o.AsIClientEventPianoEvent()).Value, 
			IClientEventPianoEvent_Union.IClientEventPianoUpdateSubtitle => IClientEventPianoUpdateSubtitle.Pack(builder, _o.AsIClientEventPianoUpdateSubtitle()).Value, 
			IClientEventPianoEvent_Union.IClientEventPianoSwitchPhase => IClientEventPianoSwitchPhase.Pack(builder, _o.AsIClientEventPianoSwitchPhase()).Value, 
			_ => 0, 
		};
	}
}
