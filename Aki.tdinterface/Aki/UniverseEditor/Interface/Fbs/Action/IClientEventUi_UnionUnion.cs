using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventUi_UnionUnion
{
	public IClientEventUi_Union Type { get; set; }

	public object Value { get; set; }

	public IClientEventUi_UnionUnion()
	{
		Type = IClientEventUi_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientEventUiT AsIClientEventUi()
	{
		return As<IClientEventUiT>();
	}

	public static IClientEventUi_UnionUnion FromIClientEventUi(IClientEventUiT _iclienteventui)
	{
		return new IClientEventUi_UnionUnion
		{
			Type = IClientEventUi_Union.IClientEventUi,
			Value = _iclienteventui
		};
	}

	public IClientEventUiPlayPianoT AsIClientEventUiPlayPiano()
	{
		return As<IClientEventUiPlayPianoT>();
	}

	public static IClientEventUi_UnionUnion FromIClientEventUiPlayPiano(IClientEventUiPlayPianoT _iclienteventuiplaypiano)
	{
		return new IClientEventUi_UnionUnion
		{
			Type = IClientEventUi_Union.IClientEventUiPlayPiano,
			Value = _iclienteventuiplaypiano
		};
	}

	public IClientEventUiFlyingFlowerT AsIClientEventUiFlyingFlower()
	{
		return As<IClientEventUiFlyingFlowerT>();
	}

	public static IClientEventUi_UnionUnion FromIClientEventUiFlyingFlower(IClientEventUiFlyingFlowerT _iclienteventuiflyingflower)
	{
		return new IClientEventUi_UnionUnion
		{
			Type = IClientEventUi_Union.IClientEventUiFlyingFlower,
			Value = _iclienteventuiflyingflower
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientEventUi_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientEventUi_Union.IClientEventUi => IClientEventUi.Pack(builder, _o.AsIClientEventUi()).Value, 
			IClientEventUi_Union.IClientEventUiPlayPiano => IClientEventUiPlayPiano.Pack(builder, _o.AsIClientEventUiPlayPiano()).Value, 
			IClientEventUi_Union.IClientEventUiFlyingFlower => IClientEventUiFlyingFlower.Pack(builder, _o.AsIClientEventUiFlyingFlower()).Value, 
			_ => 0, 
		};
	}
}
