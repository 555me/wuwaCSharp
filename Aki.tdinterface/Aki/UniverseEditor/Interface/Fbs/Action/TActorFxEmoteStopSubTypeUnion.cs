using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TActorFxEmoteStopSubTypeUnion
{
	public TActorFxEmoteStopSubType Type { get; set; }

	public object Value { get; set; }

	public TActorFxEmoteStopSubTypeUnion()
	{
		Type = TActorFxEmoteStopSubType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorFxEmoteStopAllT AsIActorFxEmoteStopAll()
	{
		return As<IActorFxEmoteStopAllT>();
	}

	public static TActorFxEmoteStopSubTypeUnion FromIActorFxEmoteStopAll(IActorFxEmoteStopAllT _iactorfxemotestopall)
	{
		return new TActorFxEmoteStopSubTypeUnion
		{
			Type = TActorFxEmoteStopSubType.IActorFxEmoteStopAll,
			Value = _iactorfxemotestopall
		};
	}

	public IActorFxEmoteStopSocketsT AsIActorFxEmoteStopSockets()
	{
		return As<IActorFxEmoteStopSocketsT>();
	}

	public static TActorFxEmoteStopSubTypeUnion FromIActorFxEmoteStopSockets(IActorFxEmoteStopSocketsT _iactorfxemotestopsockets)
	{
		return new TActorFxEmoteStopSubTypeUnion
		{
			Type = TActorFxEmoteStopSubType.IActorFxEmoteStopSockets,
			Value = _iactorfxemotestopsockets
		};
	}

	public static int Pack(FlatBufferBuilder builder, TActorFxEmoteStopSubTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TActorFxEmoteStopSubType.IActorFxEmoteStopAll => IActorFxEmoteStopAll.Pack(builder, _o.AsIActorFxEmoteStopAll()).Value, 
			TActorFxEmoteStopSubType.IActorFxEmoteStopSockets => IActorFxEmoteStopSockets.Pack(builder, _o.AsIActorFxEmoteStopSockets()).Value, 
			_ => 0, 
		};
	}
}
