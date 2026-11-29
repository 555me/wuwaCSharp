using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventTarget_UnionUnion
{
	public IClientEventTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IClientEventTarget_UnionUnion()
	{
		Type = IClientEventTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientEventTargetT AsIClientEventTarget()
	{
		return As<IClientEventTargetT>();
	}

	public static IClientEventTarget_UnionUnion FromIClientEventTarget(IClientEventTargetT _iclienteventtarget)
	{
		return new IClientEventTarget_UnionUnion
		{
			Type = IClientEventTarget_Union.IClientEventTarget,
			Value = _iclienteventtarget
		};
	}

	public ISelfClientEventT AsISelfClientEvent()
	{
		return As<ISelfClientEventT>();
	}

	public static IClientEventTarget_UnionUnion FromISelfClientEvent(ISelfClientEventT _iselfclientevent)
	{
		return new IClientEventTarget_UnionUnion
		{
			Type = IClientEventTarget_Union.ISelfClientEvent,
			Value = _iselfclientevent
		};
	}

	public IClientUiEventT AsIClientUiEvent()
	{
		return As<IClientUiEventT>();
	}

	public static IClientEventTarget_UnionUnion FromIClientUiEvent(IClientUiEventT _iclientuievent)
	{
		return new IClientEventTarget_UnionUnion
		{
			Type = IClientEventTarget_Union.IClientUiEvent,
			Value = _iclientuievent
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientEventTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientEventTarget_Union.IClientEventTarget => IClientEventTarget.Pack(builder, _o.AsIClientEventTarget()).Value, 
			IClientEventTarget_Union.ISelfClientEvent => ISelfClientEvent.Pack(builder, _o.AsISelfClientEvent()).Value, 
			IClientEventTarget_Union.IClientUiEvent => IClientUiEvent.Pack(builder, _o.AsIClientUiEvent()).Value, 
			_ => 0, 
		};
	}
}
