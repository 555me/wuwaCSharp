using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRangeConstraint_UnionUnion
{
	public IRangeConstraint_Union Type { get; set; }

	public object Value { get; set; }

	public IRangeConstraint_UnionUnion()
	{
		Type = IRangeConstraint_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRangeConstraintT AsIRangeConstraint()
	{
		return As<IRangeConstraintT>();
	}

	public static IRangeConstraint_UnionUnion FromIRangeConstraint(IRangeConstraintT _irangeconstraint)
	{
		return new IRangeConstraint_UnionUnion
		{
			Type = IRangeConstraint_Union.IRangeConstraint,
			Value = _irangeconstraint
		};
	}

	public ISearchSpawnMonsterPointT AsISearchSpawnMonsterPoint()
	{
		return As<ISearchSpawnMonsterPointT>();
	}

	public static IRangeConstraint_UnionUnion FromISearchSpawnMonsterPoint(ISearchSpawnMonsterPointT _isearchspawnmonsterpoint)
	{
		return new IRangeConstraint_UnionUnion
		{
			Type = IRangeConstraint_Union.ISearchSpawnMonsterPoint,
			Value = _isearchspawnmonsterpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRangeConstraint_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRangeConstraint_Union.IRangeConstraint => IRangeConstraint.Pack(builder, _o.AsIRangeConstraint()).Value, 
			IRangeConstraint_Union.ISearchSpawnMonsterPoint => ISearchSpawnMonsterPoint.Pack(builder, _o.AsISearchSpawnMonsterPoint()).Value, 
			_ => 0, 
		};
	}
}
