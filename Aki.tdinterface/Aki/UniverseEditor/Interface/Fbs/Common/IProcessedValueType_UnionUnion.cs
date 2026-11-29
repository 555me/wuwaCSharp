using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IProcessedValueType_UnionUnion
{
	public IProcessedValueType_Union Type { get; set; }

	public object Value { get; set; }

	public IProcessedValueType_UnionUnion()
	{
		Type = IProcessedValueType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProcessedValueTypeT AsIProcessedValueType()
	{
		return As<IProcessedValueTypeT>();
	}

	public static IProcessedValueType_UnionUnion FromIProcessedValueType(IProcessedValueTypeT _iprocessedvaluetype)
	{
		return new IProcessedValueType_UnionUnion
		{
			Type = IProcessedValueType_Union.IProcessedValueType,
			Value = _iprocessedvaluetype
		};
	}

	public IProcessedValueConstantT AsIProcessedValueConstant()
	{
		return As<IProcessedValueConstantT>();
	}

	public static IProcessedValueType_UnionUnion FromIProcessedValueConstant(IProcessedValueConstantT _iprocessedvalueconstant)
	{
		return new IProcessedValueType_UnionUnion
		{
			Type = IProcessedValueType_Union.IProcessedValueConstant,
			Value = _iprocessedvalueconstant
		};
	}

	public IProcessedValueConstraintT AsIProcessedValueConstraint()
	{
		return As<IProcessedValueConstraintT>();
	}

	public static IProcessedValueType_UnionUnion FromIProcessedValueConstraint(IProcessedValueConstraintT _iprocessedvalueconstraint)
	{
		return new IProcessedValueType_UnionUnion
		{
			Type = IProcessedValueType_Union.IProcessedValueConstraint,
			Value = _iprocessedvalueconstraint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IProcessedValueType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IProcessedValueType_Union.IProcessedValueType => IProcessedValueType.Pack(builder, _o.AsIProcessedValueType()).Value, 
			IProcessedValueType_Union.IProcessedValueConstant => IProcessedValueConstant.Pack(builder, _o.AsIProcessedValueConstant()).Value, 
			IProcessedValueType_Union.IProcessedValueConstraint => IProcessedValueConstraint.Pack(builder, _o.AsIProcessedValueConstraint()).Value, 
			_ => 0, 
		};
	}
}
