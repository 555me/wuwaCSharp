using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TProcessedValueUnion
{
	public TProcessedValue Type { get; set; }

	public object Value { get; set; }

	public TProcessedValueUnion()
	{
		Type = TProcessedValue.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProcessedValueConstantT AsIProcessedValueConstant()
	{
		return As<IProcessedValueConstantT>();
	}

	public static TProcessedValueUnion FromIProcessedValueConstant(IProcessedValueConstantT _iprocessedvalueconstant)
	{
		return new TProcessedValueUnion
		{
			Type = TProcessedValue.IProcessedValueConstant,
			Value = _iprocessedvalueconstant
		};
	}

	public IProcessedValueConstraintT AsIProcessedValueConstraint()
	{
		return As<IProcessedValueConstraintT>();
	}

	public static TProcessedValueUnion FromIProcessedValueConstraint(IProcessedValueConstraintT _iprocessedvalueconstraint)
	{
		return new TProcessedValueUnion
		{
			Type = TProcessedValue.IProcessedValueConstraint,
			Value = _iprocessedvalueconstraint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TProcessedValueUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TProcessedValue.IProcessedValueConstant => IProcessedValueConstant.Pack(builder, _o.AsIProcessedValueConstant()).Value, 
			TProcessedValue.IProcessedValueConstraint => IProcessedValueConstraint.Pack(builder, _o.AsIProcessedValueConstraint()).Value, 
			_ => 0, 
		};
	}
}
