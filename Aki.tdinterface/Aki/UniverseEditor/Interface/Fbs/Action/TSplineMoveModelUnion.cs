using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSplineMoveModelUnion
{
	public TSplineMoveModel Type { get; set; }

	public object Value { get; set; }

	public TSplineMoveModelUnion()
	{
		Type = TSplineMoveModel.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICloseSplineMoveT AsICloseSplineMove()
	{
		return As<ICloseSplineMoveT>();
	}

	public static TSplineMoveModelUnion FromICloseSplineMove(ICloseSplineMoveT _iclosesplinemove)
	{
		return new TSplineMoveModelUnion
		{
			Type = TSplineMoveModel.ICloseSplineMove,
			Value = _iclosesplinemove
		};
	}

	public IOpenSplineMoveT AsIOpenSplineMove()
	{
		return As<IOpenSplineMoveT>();
	}

	public static TSplineMoveModelUnion FromIOpenSplineMove(IOpenSplineMoveT _iopensplinemove)
	{
		return new TSplineMoveModelUnion
		{
			Type = TSplineMoveModel.IOpenSplineMove,
			Value = _iopensplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSplineMoveModelUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSplineMoveModel.ICloseSplineMove => ICloseSplineMove.Pack(builder, _o.AsICloseSplineMove()).Value, 
			TSplineMoveModel.IOpenSplineMove => IOpenSplineMove.Pack(builder, _o.AsIOpenSplineMove()).Value, 
			_ => 0, 
		};
	}
}
