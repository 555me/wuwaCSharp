using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TFrequencyPaintRangeUnion
{
	public TFrequencyPaintRange Type { get; set; }

	public object Value { get; set; }

	public TFrequencyPaintRangeUnion()
	{
		Type = TFrequencyPaintRange.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBoxTriggerShapeT AsAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape()
	{
		return As<IBoxTriggerShapeT>();
	}

	public static TFrequencyPaintRangeUnion FromAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape(IBoxTriggerShapeT _aki_universeeditor_interface_fbs_shape_iboxtriggershape)
	{
		return new TFrequencyPaintRangeUnion
		{
			Type = TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape,
			Value = _aki_universeeditor_interface_fbs_shape_iboxtriggershape
		};
	}

	public ISphereTriggerShapeT AsAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape()
	{
		return As<ISphereTriggerShapeT>();
	}

	public static TFrequencyPaintRangeUnion FromAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape(ISphereTriggerShapeT _aki_universeeditor_interface_fbs_shape_ispheretriggershape)
	{
		return new TFrequencyPaintRangeUnion
		{
			Type = TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape,
			Value = _aki_universeeditor_interface_fbs_shape_ispheretriggershape
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFrequencyPaintRangeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape => IBoxTriggerShape.Pack(builder, _o.AsAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape()).Value, 
			TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape => ISphereTriggerShape.Pack(builder, _o.AsAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape()).Value, 
			_ => 0, 
		};
	}
}
