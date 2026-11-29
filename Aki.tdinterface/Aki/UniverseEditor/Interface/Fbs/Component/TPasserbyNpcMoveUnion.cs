using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPasserbyNpcMoveUnion
{
	public TPasserbyNpcMove Type { get; set; }

	public object Value { get; set; }

	public TPasserbyNpcMoveUnion()
	{
		Type = TPasserbyNpcMove.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcLiftMoveT AsIPasserbyNpcLiftMove()
	{
		return As<IPasserbyNpcLiftMoveT>();
	}

	public static TPasserbyNpcMoveUnion FromIPasserbyNpcLiftMove(IPasserbyNpcLiftMoveT _ipasserbynpcliftmove)
	{
		return new TPasserbyNpcMoveUnion
		{
			Type = TPasserbyNpcMove.IPasserbyNpcLiftMove,
			Value = _ipasserbynpcliftmove
		};
	}

	public IPasserbyNpcSplineMoveT AsIPasserbyNpcSplineMove()
	{
		return As<IPasserbyNpcSplineMoveT>();
	}

	public static TPasserbyNpcMoveUnion FromIPasserbyNpcSplineMove(IPasserbyNpcSplineMoveT _ipasserbynpcsplinemove)
	{
		return new TPasserbyNpcMoveUnion
		{
			Type = TPasserbyNpcMove.IPasserbyNpcSplineMove,
			Value = _ipasserbynpcsplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPasserbyNpcMoveUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPasserbyNpcMove.IPasserbyNpcLiftMove => IPasserbyNpcLiftMove.Pack(builder, _o.AsIPasserbyNpcLiftMove()).Value, 
			TPasserbyNpcMove.IPasserbyNpcSplineMove => IPasserbyNpcSplineMove.Pack(builder, _o.AsIPasserbyNpcSplineMove()).Value, 
			_ => 0, 
		};
	}
}
