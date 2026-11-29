using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TInteractOptionConfirmBoxOptionUnion
{
	public TInteractOptionConfirmBoxOption Type { get; set; }

	public object Value { get; set; }

	public TInteractOptionConfirmBoxOptionUnion()
	{
		Type = TInteractOptionConfirmBoxOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonConfirmBoxT AsICommonConfirmBox()
	{
		return As<ICommonConfirmBoxT>();
	}

	public static TInteractOptionConfirmBoxOptionUnion FromICommonConfirmBox(ICommonConfirmBoxT _icommonconfirmbox)
	{
		return new TInteractOptionConfirmBoxOptionUnion
		{
			Type = TInteractOptionConfirmBoxOption.ICommonConfirmBox,
			Value = _icommonconfirmbox
		};
	}

	public IHonamiStoryCorruptedChestConfirmBoxT AsIHonamiStoryCorruptedChestConfirmBox()
	{
		return As<IHonamiStoryCorruptedChestConfirmBoxT>();
	}

	public static TInteractOptionConfirmBoxOptionUnion FromIHonamiStoryCorruptedChestConfirmBox(IHonamiStoryCorruptedChestConfirmBoxT _ihonamistorycorruptedchestconfirmbox)
	{
		return new TInteractOptionConfirmBoxOptionUnion
		{
			Type = TInteractOptionConfirmBoxOption.IHonamiStoryCorruptedChestConfirmBox,
			Value = _ihonamistorycorruptedchestconfirmbox
		};
	}

	public IHonamiStoryEvacuateConfirmBoxT AsIHonamiStoryEvacuateConfirmBox()
	{
		return As<IHonamiStoryEvacuateConfirmBoxT>();
	}

	public static TInteractOptionConfirmBoxOptionUnion FromIHonamiStoryEvacuateConfirmBox(IHonamiStoryEvacuateConfirmBoxT _ihonamistoryevacuateconfirmbox)
	{
		return new TInteractOptionConfirmBoxOptionUnion
		{
			Type = TInteractOptionConfirmBoxOption.IHonamiStoryEvacuateConfirmBox,
			Value = _ihonamistoryevacuateconfirmbox
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInteractOptionConfirmBoxOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInteractOptionConfirmBoxOption.ICommonConfirmBox => ICommonConfirmBox.Pack(builder, _o.AsICommonConfirmBox()).Value, 
			TInteractOptionConfirmBoxOption.IHonamiStoryCorruptedChestConfirmBox => IHonamiStoryCorruptedChestConfirmBox.Pack(builder, _o.AsIHonamiStoryCorruptedChestConfirmBox()).Value, 
			TInteractOptionConfirmBoxOption.IHonamiStoryEvacuateConfirmBox => IHonamiStoryEvacuateConfirmBox.Pack(builder, _o.AsIHonamiStoryEvacuateConfirmBox()).Value, 
			_ => 0, 
		};
	}
}
