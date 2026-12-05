using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusOnMapMark_UnionUnion
{
	public IFocusOnMapMark_Union Type { get; set; }

	public object Value { get; set; }

	public IFocusOnMapMark_UnionUnion()
	{
		Type = IFocusOnMapMark_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFocusOnMapMarkT AsIFocusOnMapMark()
	{
		return As<IFocusOnMapMarkT>();
	}

	public static IFocusOnMapMark_UnionUnion FromIFocusOnMapMark(IFocusOnMapMarkT _ifocusonmapmark)
	{
		return new IFocusOnMapMark_UnionUnion
		{
			Type = IFocusOnMapMark_Union.IFocusOnMapMark,
			Value = _ifocusonmapmark
		};
	}

	public IFocusOnCustomMapMarkT AsIFocusOnCustomMapMark()
	{
		return As<IFocusOnCustomMapMarkT>();
	}

	public static IFocusOnMapMark_UnionUnion FromIFocusOnCustomMapMark(IFocusOnCustomMapMarkT _ifocusoncustommapmark)
	{
		return new IFocusOnMapMark_UnionUnion
		{
			Type = IFocusOnMapMark_Union.IFocusOnCustomMapMark,
			Value = _ifocusoncustommapmark
		};
	}

	public IFocusOnQuestMapMarkT AsIFocusOnQuestMapMark()
	{
		return As<IFocusOnQuestMapMarkT>();
	}

	public static IFocusOnMapMark_UnionUnion FromIFocusOnQuestMapMark(IFocusOnQuestMapMarkT _ifocusonquestmapmark)
	{
		return new IFocusOnMapMark_UnionUnion
		{
			Type = IFocusOnMapMark_Union.IFocusOnQuestMapMark,
			Value = _ifocusonquestmapmark
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFocusOnMapMark_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFocusOnMapMark_Union.IFocusOnMapMark => IFocusOnMapMark.Pack(builder, _o.AsIFocusOnMapMark()).Value, 
			IFocusOnMapMark_Union.IFocusOnCustomMapMark => IFocusOnCustomMapMark.Pack(builder, _o.AsIFocusOnCustomMapMark()).Value, 
			IFocusOnMapMark_Union.IFocusOnQuestMapMark => IFocusOnQuestMapMark.Pack(builder, _o.AsIFocusOnQuestMapMark()).Value, 
			_ => 0, 
		};
	}
}
