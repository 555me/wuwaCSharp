using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TConstraintValueUnion
{
	public TConstraintValue Type { get; set; }

	public object Value { get; set; }

	public TConstraintValueUnion()
	{
		Type = TConstraintValue.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConstraintValueClampT AsIConstraintValueClamp()
	{
		return As<IConstraintValueClampT>();
	}

	public static TConstraintValueUnion FromIConstraintValueClamp(IConstraintValueClampT _iconstraintvalueclamp)
	{
		return new TConstraintValueUnion
		{
			Type = TConstraintValue.IConstraintValueClamp,
			Value = _iconstraintvalueclamp
		};
	}

	public IConstraintValueMaxT AsIConstraintValueMax()
	{
		return As<IConstraintValueMaxT>();
	}

	public static TConstraintValueUnion FromIConstraintValueMax(IConstraintValueMaxT _iconstraintvaluemax)
	{
		return new TConstraintValueUnion
		{
			Type = TConstraintValue.IConstraintValueMax,
			Value = _iconstraintvaluemax
		};
	}

	public IConstraintValueMinT AsIConstraintValueMin()
	{
		return As<IConstraintValueMinT>();
	}

	public static TConstraintValueUnion FromIConstraintValueMin(IConstraintValueMinT _iconstraintvaluemin)
	{
		return new TConstraintValueUnion
		{
			Type = TConstraintValue.IConstraintValueMin,
			Value = _iconstraintvaluemin
		};
	}

	public static int Pack(FlatBufferBuilder builder, TConstraintValueUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TConstraintValue.IConstraintValueClamp => IConstraintValueClamp.Pack(builder, _o.AsIConstraintValueClamp()).Value, 
			TConstraintValue.IConstraintValueMax => IConstraintValueMax.Pack(builder, _o.AsIConstraintValueMax()).Value, 
			TConstraintValue.IConstraintValueMin => IConstraintValueMin.Pack(builder, _o.AsIConstraintValueMin()).Value, 
			_ => 0, 
		};
	}
}
