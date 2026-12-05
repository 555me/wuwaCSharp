using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcLiftMoveBase_UnionUnion
{
	public IPasserbyNpcLiftMoveBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcLiftMoveBase_UnionUnion()
	{
		Type = IPasserbyNpcLiftMoveBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcLiftMoveBaseT AsIPasserbyNpcLiftMoveBase()
	{
		return As<IPasserbyNpcLiftMoveBaseT>();
	}

	public static IPasserbyNpcLiftMoveBase_UnionUnion FromIPasserbyNpcLiftMoveBase(IPasserbyNpcLiftMoveBaseT _ipasserbynpcliftmovebase)
	{
		return new IPasserbyNpcLiftMoveBase_UnionUnion
		{
			Type = IPasserbyNpcLiftMoveBase_Union.IPasserbyNpcLiftMoveBase,
			Value = _ipasserbynpcliftmovebase
		};
	}

	public IPasserbyNpcRideLiftLeaveOnArrivalMoveT AsIPasserbyNpcRideLiftLeaveOnArrivalMove()
	{
		return As<IPasserbyNpcRideLiftLeaveOnArrivalMoveT>();
	}

	public static IPasserbyNpcLiftMoveBase_UnionUnion FromIPasserbyNpcRideLiftLeaveOnArrivalMove(IPasserbyNpcRideLiftLeaveOnArrivalMoveT _ipasserbynpcrideliftleaveonarrivalmove)
	{
		return new IPasserbyNpcLiftMoveBase_UnionUnion
		{
			Type = IPasserbyNpcLiftMoveBase_Union.IPasserbyNpcRideLiftLeaveOnArrivalMove,
			Value = _ipasserbynpcrideliftleaveonarrivalmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcLiftMoveBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcLiftMoveBase_Union.IPasserbyNpcLiftMoveBase => IPasserbyNpcLiftMoveBase.Pack(builder, _o.AsIPasserbyNpcLiftMoveBase()).Value, 
			IPasserbyNpcLiftMoveBase_Union.IPasserbyNpcRideLiftLeaveOnArrivalMove => IPasserbyNpcRideLiftLeaveOnArrivalMove.Pack(builder, _o.AsIPasserbyNpcRideLiftLeaveOnArrivalMove()).Value, 
			_ => 0, 
		};
	}
}
