using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractScreenDetectShapeBase_UnionUnion
{
	public IInteractScreenDetectShapeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractScreenDetectShapeBase_UnionUnion()
	{
		Type = IInteractScreenDetectShapeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractScreenDetectShapeBaseT AsIInteractScreenDetectShapeBase()
	{
		return As<IInteractScreenDetectShapeBaseT>();
	}

	public static IInteractScreenDetectShapeBase_UnionUnion FromIInteractScreenDetectShapeBase(IInteractScreenDetectShapeBaseT _iinteractscreendetectshapebase)
	{
		return new IInteractScreenDetectShapeBase_UnionUnion
		{
			Type = IInteractScreenDetectShapeBase_Union.IInteractScreenDetectShapeBase,
			Value = _iinteractscreendetectshapebase
		};
	}

	public IInteractScreenDetectShapeCircleT AsIInteractScreenDetectShapeCircle()
	{
		return As<IInteractScreenDetectShapeCircleT>();
	}

	public static IInteractScreenDetectShapeBase_UnionUnion FromIInteractScreenDetectShapeCircle(IInteractScreenDetectShapeCircleT _iinteractscreendetectshapecircle)
	{
		return new IInteractScreenDetectShapeBase_UnionUnion
		{
			Type = IInteractScreenDetectShapeBase_Union.IInteractScreenDetectShapeCircle,
			Value = _iinteractscreendetectshapecircle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractScreenDetectShapeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractScreenDetectShapeBase_Union.IInteractScreenDetectShapeBase => IInteractScreenDetectShapeBase.Pack(builder, _o.AsIInteractScreenDetectShapeBase()).Value, 
			IInteractScreenDetectShapeBase_Union.IInteractScreenDetectShapeCircle => IInteractScreenDetectShapeCircle.Pack(builder, _o.AsIInteractScreenDetectShapeCircle()).Value, 
			_ => 0, 
		};
	}
}
