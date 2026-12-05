using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransitionPopupArtTextTypeBase_UnionUnion
{
	public ITransitionPopupArtTextTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITransitionPopupArtTextTypeBase_UnionUnion()
	{
		Type = ITransitionPopupArtTextTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITransitionPopupArtTextTypeBaseT AsITransitionPopupArtTextTypeBase()
	{
		return As<ITransitionPopupArtTextTypeBaseT>();
	}

	public static ITransitionPopupArtTextTypeBase_UnionUnion FromITransitionPopupArtTextTypeBase(ITransitionPopupArtTextTypeBaseT _itransitionpopuparttexttypebase)
	{
		return new ITransitionPopupArtTextTypeBase_UnionUnion
		{
			Type = ITransitionPopupArtTextTypeBase_Union.ITransitionPopupArtTextTypeBase,
			Value = _itransitionpopuparttexttypebase
		};
	}

	public ITransitionPopupYuanChengArtTextT AsITransitionPopupYuanChengArtText()
	{
		return As<ITransitionPopupYuanChengArtTextT>();
	}

	public static ITransitionPopupArtTextTypeBase_UnionUnion FromITransitionPopupYuanChengArtText(ITransitionPopupYuanChengArtTextT _itransitionpopupyuanchengarttext)
	{
		return new ITransitionPopupArtTextTypeBase_UnionUnion
		{
			Type = ITransitionPopupArtTextTypeBase_Union.ITransitionPopupYuanChengArtText,
			Value = _itransitionpopupyuanchengarttext
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITransitionPopupArtTextTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITransitionPopupArtTextTypeBase_Union.ITransitionPopupArtTextTypeBase => ITransitionPopupArtTextTypeBase.Pack(builder, _o.AsITransitionPopupArtTextTypeBase()).Value, 
			ITransitionPopupArtTextTypeBase_Union.ITransitionPopupYuanChengArtText => ITransitionPopupYuanChengArtText.Pack(builder, _o.AsITransitionPopupYuanChengArtText()).Value, 
			_ => 0, 
		};
	}
}
