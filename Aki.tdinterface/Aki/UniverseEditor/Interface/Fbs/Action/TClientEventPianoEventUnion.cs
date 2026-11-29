using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientEventPianoEventUnion
{
	public TClientEventPianoEvent Type { get; set; }

	public object Value { get; set; }

	public TClientEventPianoEventUnion()
	{
		Type = TClientEventPianoEvent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientEventPianoSwitchPhaseT AsIClientEventPianoSwitchPhase()
	{
		return As<IClientEventPianoSwitchPhaseT>();
	}

	public static TClientEventPianoEventUnion FromIClientEventPianoSwitchPhase(IClientEventPianoSwitchPhaseT _iclienteventpianoswitchphase)
	{
		return new TClientEventPianoEventUnion
		{
			Type = TClientEventPianoEvent.IClientEventPianoSwitchPhase,
			Value = _iclienteventpianoswitchphase
		};
	}

	public IClientEventPianoUpdateSubtitleT AsIClientEventPianoUpdateSubtitle()
	{
		return As<IClientEventPianoUpdateSubtitleT>();
	}

	public static TClientEventPianoEventUnion FromIClientEventPianoUpdateSubtitle(IClientEventPianoUpdateSubtitleT _iclienteventpianoupdatesubtitle)
	{
		return new TClientEventPianoEventUnion
		{
			Type = TClientEventPianoEvent.IClientEventPianoUpdateSubtitle,
			Value = _iclienteventpianoupdatesubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientEventPianoEventUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientEventPianoEvent.IClientEventPianoSwitchPhase => IClientEventPianoSwitchPhase.Pack(builder, _o.AsIClientEventPianoSwitchPhase()).Value, 
			TClientEventPianoEvent.IClientEventPianoUpdateSubtitle => IClientEventPianoUpdateSubtitle.Pack(builder, _o.AsIClientEventPianoUpdateSubtitle()).Value, 
			_ => 0, 
		};
	}
}
