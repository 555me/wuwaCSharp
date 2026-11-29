using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITriggerTipShape_UnionUnion
{
	public ITriggerTipShape_Union Type { get; set; }

	public object Value { get; set; }

	public ITriggerTipShape_UnionUnion()
	{
		Type = ITriggerTipShape_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITriggerTipShapeT AsITriggerTipShape()
	{
		return As<ITriggerTipShapeT>();
	}

	public static ITriggerTipShape_UnionUnion FromITriggerTipShape(ITriggerTipShapeT _itriggertipshape)
	{
		return new ITriggerTipShape_UnionUnion
		{
			Type = ITriggerTipShape_Union.ITriggerTipShape,
			Value = _itriggertipshape
		};
	}

	public IBoxTriggerTipShapeT AsIBoxTriggerTipShape()
	{
		return As<IBoxTriggerTipShapeT>();
	}

	public static ITriggerTipShape_UnionUnion FromIBoxTriggerTipShape(IBoxTriggerTipShapeT _iboxtriggertipshape)
	{
		return new ITriggerTipShape_UnionUnion
		{
			Type = ITriggerTipShape_Union.IBoxTriggerTipShape,
			Value = _iboxtriggertipshape
		};
	}

	public ISphereTriggerTipShapeT AsISphereTriggerTipShape()
	{
		return As<ISphereTriggerTipShapeT>();
	}

	public static ITriggerTipShape_UnionUnion FromISphereTriggerTipShape(ISphereTriggerTipShapeT _ispheretriggertipshape)
	{
		return new ITriggerTipShape_UnionUnion
		{
			Type = ITriggerTipShape_Union.ISphereTriggerTipShape,
			Value = _ispheretriggertipshape
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITriggerTipShape_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITriggerTipShape_Union.ITriggerTipShape => ITriggerTipShape.Pack(builder, _o.AsITriggerTipShape()).Value, 
			ITriggerTipShape_Union.IBoxTriggerTipShape => IBoxTriggerTipShape.Pack(builder, _o.AsIBoxTriggerTipShape()).Value, 
			ITriggerTipShape_Union.ISphereTriggerTipShape => ISphereTriggerTipShape.Pack(builder, _o.AsISphereTriggerTipShape()).Value, 
			_ => 0, 
		};
	}
}
