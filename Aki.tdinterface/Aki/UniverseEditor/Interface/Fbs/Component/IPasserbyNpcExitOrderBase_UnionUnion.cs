using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcExitOrderBase_UnionUnion
{
	public IPasserbyNpcExitOrderBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcExitOrderBase_UnionUnion()
	{
		Type = IPasserbyNpcExitOrderBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcExitOrderBaseT AsIPasserbyNpcExitOrderBase()
	{
		return As<IPasserbyNpcExitOrderBaseT>();
	}

	public static IPasserbyNpcExitOrderBase_UnionUnion FromIPasserbyNpcExitOrderBase(IPasserbyNpcExitOrderBaseT _ipasserbynpcexitorderbase)
	{
		return new IPasserbyNpcExitOrderBase_UnionUnion
		{
			Type = IPasserbyNpcExitOrderBase_Union.IPasserbyNpcExitOrderBase,
			Value = _ipasserbynpcexitorderbase
		};
	}

	public IPasserbyNpcNearSplineStartFirstExitOrderT AsIPasserbyNpcNearSplineStartFirstExitOrder()
	{
		return As<IPasserbyNpcNearSplineStartFirstExitOrderT>();
	}

	public static IPasserbyNpcExitOrderBase_UnionUnion FromIPasserbyNpcNearSplineStartFirstExitOrder(IPasserbyNpcNearSplineStartFirstExitOrderT _ipasserbynpcnearsplinestartfirstexitorder)
	{
		return new IPasserbyNpcExitOrderBase_UnionUnion
		{
			Type = IPasserbyNpcExitOrderBase_Union.IPasserbyNpcNearSplineStartFirstExitOrder,
			Value = _ipasserbynpcnearsplinestartfirstexitorder
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcExitOrderBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcExitOrderBase_Union.IPasserbyNpcExitOrderBase => IPasserbyNpcExitOrderBase.Pack(builder, _o.AsIPasserbyNpcExitOrderBase()).Value, 
			IPasserbyNpcExitOrderBase_Union.IPasserbyNpcNearSplineStartFirstExitOrder => IPasserbyNpcNearSplineStartFirstExitOrder.Pack(builder, _o.AsIPasserbyNpcNearSplineStartFirstExitOrder()).Value, 
			_ => 0, 
		};
	}
}
