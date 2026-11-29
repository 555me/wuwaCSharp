using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcMoveBase_UnionUnion
{
	public IPasserbyNpcMoveBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcMoveBase_UnionUnion()
	{
		Type = IPasserbyNpcMoveBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcMoveBaseT AsIPasserbyNpcMoveBase()
	{
		return As<IPasserbyNpcMoveBaseT>();
	}

	public static IPasserbyNpcMoveBase_UnionUnion FromIPasserbyNpcMoveBase(IPasserbyNpcMoveBaseT _ipasserbynpcmovebase)
	{
		return new IPasserbyNpcMoveBase_UnionUnion
		{
			Type = IPasserbyNpcMoveBase_Union.IPasserbyNpcMoveBase,
			Value = _ipasserbynpcmovebase
		};
	}

	public IPasserbyNpcSplineMoveT AsIPasserbyNpcSplineMove()
	{
		return As<IPasserbyNpcSplineMoveT>();
	}

	public static IPasserbyNpcMoveBase_UnionUnion FromIPasserbyNpcSplineMove(IPasserbyNpcSplineMoveT _ipasserbynpcsplinemove)
	{
		return new IPasserbyNpcMoveBase_UnionUnion
		{
			Type = IPasserbyNpcMoveBase_Union.IPasserbyNpcSplineMove,
			Value = _ipasserbynpcsplinemove
		};
	}

	public IPasserbyNpcLiftMoveT AsIPasserbyNpcLiftMove()
	{
		return As<IPasserbyNpcLiftMoveT>();
	}

	public static IPasserbyNpcMoveBase_UnionUnion FromIPasserbyNpcLiftMove(IPasserbyNpcLiftMoveT _ipasserbynpcliftmove)
	{
		return new IPasserbyNpcMoveBase_UnionUnion
		{
			Type = IPasserbyNpcMoveBase_Union.IPasserbyNpcLiftMove,
			Value = _ipasserbynpcliftmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcMoveBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcMoveBase_Union.IPasserbyNpcMoveBase => IPasserbyNpcMoveBase.Pack(builder, _o.AsIPasserbyNpcMoveBase()).Value, 
			IPasserbyNpcMoveBase_Union.IPasserbyNpcSplineMove => IPasserbyNpcSplineMove.Pack(builder, _o.AsIPasserbyNpcSplineMove()).Value, 
			IPasserbyNpcMoveBase_Union.IPasserbyNpcLiftMove => IPasserbyNpcLiftMove.Pack(builder, _o.AsIPasserbyNpcLiftMove()).Value, 
			_ => 0, 
		};
	}
}
