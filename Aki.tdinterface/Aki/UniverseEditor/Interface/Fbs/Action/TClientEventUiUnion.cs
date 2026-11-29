using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientEventUiUnion
{
	public TClientEventUi Type { get; set; }

	public object Value { get; set; }

	public TClientEventUiUnion()
	{
		Type = TClientEventUi.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientEventUiFlyingFlowerT AsIClientEventUiFlyingFlower()
	{
		return As<IClientEventUiFlyingFlowerT>();
	}

	public static TClientEventUiUnion FromIClientEventUiFlyingFlower(IClientEventUiFlyingFlowerT _iclienteventuiflyingflower)
	{
		return new TClientEventUiUnion
		{
			Type = TClientEventUi.IClientEventUiFlyingFlower,
			Value = _iclienteventuiflyingflower
		};
	}

	public IClientEventUiPlayPianoT AsIClientEventUiPlayPiano()
	{
		return As<IClientEventUiPlayPianoT>();
	}

	public static TClientEventUiUnion FromIClientEventUiPlayPiano(IClientEventUiPlayPianoT _iclienteventuiplaypiano)
	{
		return new TClientEventUiUnion
		{
			Type = TClientEventUi.IClientEventUiPlayPiano,
			Value = _iclienteventuiplaypiano
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientEventUiUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientEventUi.IClientEventUiFlyingFlower => IClientEventUiFlyingFlower.Pack(builder, _o.AsIClientEventUiFlyingFlower()).Value, 
			TClientEventUi.IClientEventUiPlayPiano => IClientEventUiPlayPiano.Pack(builder, _o.AsIClientEventUiPlayPiano()).Value, 
			_ => 0, 
		};
	}
}
