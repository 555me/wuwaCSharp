using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTransitionPopupStyleUnion
{
	public TTransitionPopupStyle Type { get; set; }

	public object Value { get; set; }

	public TTransitionPopupStyleUnion()
	{
		Type = TTransitionPopupStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITransitionPopupArtTextT AsITransitionPopupArtText()
	{
		return As<ITransitionPopupArtTextT>();
	}

	public static TTransitionPopupStyleUnion FromITransitionPopupArtText(ITransitionPopupArtTextT _itransitionpopuparttext)
	{
		return new TTransitionPopupStyleUnion
		{
			Type = TTransitionPopupStyle.ITransitionPopupArtText,
			Value = _itransitionpopuparttext
		};
	}

	public ITransitionPopupLeftBottomTransitionT AsITransitionPopupLeftBottomTransition()
	{
		return As<ITransitionPopupLeftBottomTransitionT>();
	}

	public static TTransitionPopupStyleUnion FromITransitionPopupLeftBottomTransition(ITransitionPopupLeftBottomTransitionT _itransitionpopupleftbottomtransition)
	{
		return new TTransitionPopupStyleUnion
		{
			Type = TTransitionPopupStyle.ITransitionPopupLeftBottomTransition,
			Value = _itransitionpopupleftbottomtransition
		};
	}

	public ITransitionPopupLeftTopTipT AsITransitionPopupLeftTopTip()
	{
		return As<ITransitionPopupLeftTopTipT>();
	}

	public static TTransitionPopupStyleUnion FromITransitionPopupLeftTopTip(ITransitionPopupLeftTopTipT _itransitionpopuplefttoptip)
	{
		return new TTransitionPopupStyleUnion
		{
			Type = TTransitionPopupStyle.ITransitionPopupLeftTopTip,
			Value = _itransitionpopuplefttoptip
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTransitionPopupStyleUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTransitionPopupStyle.ITransitionPopupArtText => ITransitionPopupArtText.Pack(builder, _o.AsITransitionPopupArtText()).Value, 
			TTransitionPopupStyle.ITransitionPopupLeftBottomTransition => ITransitionPopupLeftBottomTransition.Pack(builder, _o.AsITransitionPopupLeftBottomTransition()).Value, 
			TTransitionPopupStyle.ITransitionPopupLeftTopTip => ITransitionPopupLeftTopTip.Pack(builder, _o.AsITransitionPopupLeftTopTip()).Value, 
			_ => 0, 
		};
	}
}
