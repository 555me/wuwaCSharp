using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFocusOnMapMarkTypeConfigUnion
{
	public TFocusOnMapMarkTypeConfig Type { get; set; }

	public object Value { get; set; }

	public TFocusOnMapMarkTypeConfigUnion()
	{
		Type = TFocusOnMapMarkTypeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFocusOnCustomMapMarkT AsIFocusOnCustomMapMark()
	{
		return As<IFocusOnCustomMapMarkT>();
	}

	public static TFocusOnMapMarkTypeConfigUnion FromIFocusOnCustomMapMark(IFocusOnCustomMapMarkT _ifocusoncustommapmark)
	{
		return new TFocusOnMapMarkTypeConfigUnion
		{
			Type = TFocusOnMapMarkTypeConfig.IFocusOnCustomMapMark,
			Value = _ifocusoncustommapmark
		};
	}

	public IFocusOnQuestMapMarkT AsIFocusOnQuestMapMark()
	{
		return As<IFocusOnQuestMapMarkT>();
	}

	public static TFocusOnMapMarkTypeConfigUnion FromIFocusOnQuestMapMark(IFocusOnQuestMapMarkT _ifocusonquestmapmark)
	{
		return new TFocusOnMapMarkTypeConfigUnion
		{
			Type = TFocusOnMapMarkTypeConfig.IFocusOnQuestMapMark,
			Value = _ifocusonquestmapmark
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFocusOnMapMarkTypeConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFocusOnMapMarkTypeConfig.IFocusOnCustomMapMark => IFocusOnCustomMapMark.Pack(builder, _o.AsIFocusOnCustomMapMark()).Value, 
			TFocusOnMapMarkTypeConfig.IFocusOnQuestMapMark => IFocusOnQuestMapMark.Pack(builder, _o.AsIFocusOnQuestMapMark()).Value, 
			_ => 0, 
		};
	}
}
