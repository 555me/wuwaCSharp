using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTalkEffectActionUnion
{
	public TTalkEffectAction Type { get; set; }

	public object Value { get; set; }

	public TTalkEffectActionUnion()
	{
		Type = TTalkEffectAction.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkEffectPlayT AsITalkEffectPlay()
	{
		return As<ITalkEffectPlayT>();
	}

	public static TTalkEffectActionUnion FromITalkEffectPlay(ITalkEffectPlayT _italkeffectplay)
	{
		return new TTalkEffectActionUnion
		{
			Type = TTalkEffectAction.ITalkEffectPlay,
			Value = _italkeffectplay
		};
	}

	public ITalkEffectStopT AsITalkEffectStop()
	{
		return As<ITalkEffectStopT>();
	}

	public static TTalkEffectActionUnion FromITalkEffectStop(ITalkEffectStopT _italkeffectstop)
	{
		return new TTalkEffectActionUnion
		{
			Type = TTalkEffectAction.ITalkEffectStop,
			Value = _italkeffectstop
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTalkEffectActionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTalkEffectAction.ITalkEffectPlay => ITalkEffectPlay.Pack(builder, _o.AsITalkEffectPlay()).Value, 
			TTalkEffectAction.ITalkEffectStop => ITalkEffectStop.Pack(builder, _o.AsITalkEffectStop()).Value, 
			_ => 0, 
		};
	}
}
