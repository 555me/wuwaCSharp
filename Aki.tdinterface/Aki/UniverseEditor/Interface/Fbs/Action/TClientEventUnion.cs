using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientEventUnion
{
	public TClientEvent Type { get; set; }

	public object Value { get; set; }

	public TClientEventUnion()
	{
		Type = TClientEvent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientUiEventT AsIClientUiEvent()
	{
		return As<IClientUiEventT>();
	}

	public static TClientEventUnion FromIClientUiEvent(IClientUiEventT _iclientuievent)
	{
		return new TClientEventUnion
		{
			Type = TClientEvent.IClientUiEvent,
			Value = _iclientuievent
		};
	}

	public ISelfClientEventT AsISelfClientEvent()
	{
		return As<ISelfClientEventT>();
	}

	public static TClientEventUnion FromISelfClientEvent(ISelfClientEventT _iselfclientevent)
	{
		return new TClientEventUnion
		{
			Type = TClientEvent.ISelfClientEvent,
			Value = _iselfclientevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientEventUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientEvent.IClientUiEvent => IClientUiEvent.Pack(builder, _o.AsIClientUiEvent()).Value, 
			TClientEvent.ISelfClientEvent => ISelfClientEvent.Pack(builder, _o.AsISelfClientEvent()).Value, 
			_ => 0, 
		};
	}
}
