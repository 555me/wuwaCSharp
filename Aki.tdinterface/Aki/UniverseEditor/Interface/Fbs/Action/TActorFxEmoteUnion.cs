using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TActorFxEmoteUnion
{
	public TActorFxEmote Type { get; set; }

	public object Value { get; set; }

	public TActorFxEmoteUnion()
	{
		Type = TActorFxEmote.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorFxEmotePlayT AsIActorFxEmotePlay()
	{
		return As<IActorFxEmotePlayT>();
	}

	public static TActorFxEmoteUnion FromIActorFxEmotePlay(IActorFxEmotePlayT _iactorfxemoteplay)
	{
		return new TActorFxEmoteUnion
		{
			Type = TActorFxEmote.IActorFxEmotePlay,
			Value = _iactorfxemoteplay
		};
	}

	public IActorFxEmoteStopT AsIActorFxEmoteStop()
	{
		return As<IActorFxEmoteStopT>();
	}

	public static TActorFxEmoteUnion FromIActorFxEmoteStop(IActorFxEmoteStopT _iactorfxemotestop)
	{
		return new TActorFxEmoteUnion
		{
			Type = TActorFxEmote.IActorFxEmoteStop,
			Value = _iactorfxemotestop
		};
	}

	public static int Pack(FlatBufferBuilder builder, TActorFxEmoteUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TActorFxEmote.IActorFxEmotePlay => IActorFxEmotePlay.Pack(builder, _o.AsIActorFxEmotePlay()).Value, 
			TActorFxEmote.IActorFxEmoteStop => IActorFxEmoteStop.Pack(builder, _o.AsIActorFxEmoteStop()).Value, 
			_ => 0, 
		};
	}
}
