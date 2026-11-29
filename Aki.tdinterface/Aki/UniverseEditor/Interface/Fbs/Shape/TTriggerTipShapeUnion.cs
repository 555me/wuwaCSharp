using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TTriggerTipShapeUnion
{
	public TTriggerTipShape Type { get; set; }

	public object Value { get; set; }

	public TTriggerTipShapeUnion()
	{
		Type = TTriggerTipShape.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBoxTriggerTipShapeT AsIBoxTriggerTipShape()
	{
		return As<IBoxTriggerTipShapeT>();
	}

	public static TTriggerTipShapeUnion FromIBoxTriggerTipShape(IBoxTriggerTipShapeT _iboxtriggertipshape)
	{
		return new TTriggerTipShapeUnion
		{
			Type = TTriggerTipShape.IBoxTriggerTipShape,
			Value = _iboxtriggertipshape
		};
	}

	public ISphereTriggerTipShapeT AsISphereTriggerTipShape()
	{
		return As<ISphereTriggerTipShapeT>();
	}

	public static TTriggerTipShapeUnion FromISphereTriggerTipShape(ISphereTriggerTipShapeT _ispheretriggertipshape)
	{
		return new TTriggerTipShapeUnion
		{
			Type = TTriggerTipShape.ISphereTriggerTipShape,
			Value = _ispheretriggertipshape
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTriggerTipShapeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTriggerTipShape.IBoxTriggerTipShape => IBoxTriggerTipShape.Pack(builder, _o.AsIBoxTriggerTipShape()).Value, 
			TTriggerTipShape.ISphereTriggerTipShape => ISphereTriggerTipShape.Pack(builder, _o.AsISphereTriggerTipShape()).Value, 
			_ => 0, 
		};
	}
}
