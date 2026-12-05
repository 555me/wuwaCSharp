using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class TAreaConflictCheckTriggerShapeUnion
{
	public TAreaConflictCheckTriggerShape Type { get; set; }

	public object Value { get; set; }

	public TAreaConflictCheckTriggerShapeUnion()
	{
		Type = TAreaConflictCheckTriggerShape.NONE;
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

	public static TAreaConflictCheckTriggerShapeUnion FromAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape(IBoxTriggerShapeT _aki_universeeditor_interface_fbs_shape_iboxtriggershape)
	{
		return new TAreaConflictCheckTriggerShapeUnion
		{
			Type = TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape,
			Value = _aki_universeeditor_interface_fbs_shape_iboxtriggershape
		};
	}

	public ICylinderTriggerShapeT AsAki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape()
	{
		return As<ICylinderTriggerShapeT>();
	}

	public static TAreaConflictCheckTriggerShapeUnion FromAki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape(ICylinderTriggerShapeT _aki_universeeditor_interface_fbs_shape_icylindertriggershape)
	{
		return new TAreaConflictCheckTriggerShapeUnion
		{
			Type = TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape,
			Value = _aki_universeeditor_interface_fbs_shape_icylindertriggershape
		};
	}

	public ISphereTriggerShapeT AsAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape()
	{
		return As<ISphereTriggerShapeT>();
	}

	public static TAreaConflictCheckTriggerShapeUnion FromAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape(ISphereTriggerShapeT _aki_universeeditor_interface_fbs_shape_ispheretriggershape)
	{
		return new TAreaConflictCheckTriggerShapeUnion
		{
			Type = TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape,
			Value = _aki_universeeditor_interface_fbs_shape_ispheretriggershape
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAreaConflictCheckTriggerShapeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape => IBoxTriggerShape.Pack(builder, _o.AsAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape()).Value, 
			TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape => ICylinderTriggerShape.Pack(builder, _o.AsAki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape()).Value, 
			TAreaConflictCheckTriggerShape.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape => ISphereTriggerShape.Pack(builder, _o.AsAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape()).Value, 
			_ => 0, 
		};
	}
}
