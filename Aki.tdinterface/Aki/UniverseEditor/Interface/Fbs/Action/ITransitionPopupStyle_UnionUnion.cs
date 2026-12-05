using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupStyle_UnionUnion
{
	public ITransitionPopupStyle_Union Type { get; set; }

	public object Value { get; set; }

	public ITransitionPopupStyle_UnionUnion()
	{
		Type = ITransitionPopupStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITransitionPopupStyleT AsITransitionPopupStyle()
	{
		return As<ITransitionPopupStyleT>();
	}

	public static ITransitionPopupStyle_UnionUnion FromITransitionPopupStyle(ITransitionPopupStyleT _itransitionpopupstyle)
	{
		return new ITransitionPopupStyle_UnionUnion
		{
			Type = ITransitionPopupStyle_Union.ITransitionPopupStyle,
			Value = _itransitionpopupstyle
		};
	}

	public ITransitionPopupLeftTopTipT AsITransitionPopupLeftTopTip()
	{
		return As<ITransitionPopupLeftTopTipT>();
	}

	public static ITransitionPopupStyle_UnionUnion FromITransitionPopupLeftTopTip(ITransitionPopupLeftTopTipT _itransitionpopuplefttoptip)
	{
		return new ITransitionPopupStyle_UnionUnion
		{
			Type = ITransitionPopupStyle_Union.ITransitionPopupLeftTopTip,
			Value = _itransitionpopuplefttoptip
		};
	}

	public ITransitionPopupLeftBottomTransitionT AsITransitionPopupLeftBottomTransition()
	{
		return As<ITransitionPopupLeftBottomTransitionT>();
	}

	public static ITransitionPopupStyle_UnionUnion FromITransitionPopupLeftBottomTransition(ITransitionPopupLeftBottomTransitionT _itransitionpopupleftbottomtransition)
	{
		return new ITransitionPopupStyle_UnionUnion
		{
			Type = ITransitionPopupStyle_Union.ITransitionPopupLeftBottomTransition,
			Value = _itransitionpopupleftbottomtransition
		};
	}

	public ITransitionPopupArtTextT AsITransitionPopupArtText()
	{
		return As<ITransitionPopupArtTextT>();
	}

	public static ITransitionPopupStyle_UnionUnion FromITransitionPopupArtText(ITransitionPopupArtTextT _itransitionpopuparttext)
	{
		return new ITransitionPopupStyle_UnionUnion
		{
			Type = ITransitionPopupStyle_Union.ITransitionPopupArtText,
			Value = _itransitionpopuparttext
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITransitionPopupStyle_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITransitionPopupStyle_Union.ITransitionPopupStyle => ITransitionPopupStyle.Pack(builder, _o.AsITransitionPopupStyle()).Value, 
			ITransitionPopupStyle_Union.ITransitionPopupLeftTopTip => ITransitionPopupLeftTopTip.Pack(builder, _o.AsITransitionPopupLeftTopTip()).Value, 
			ITransitionPopupStyle_Union.ITransitionPopupLeftBottomTransition => ITransitionPopupLeftBottomTransition.Pack(builder, _o.AsITransitionPopupLeftBottomTransition()).Value, 
			ITransitionPopupStyle_Union.ITransitionPopupArtText => ITransitionPopupArtText.Pack(builder, _o.AsITransitionPopupArtText()).Value, 
			_ => 0, 
		};
	}
}
