using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRangeCheck_UnionUnion
{
	public IRangeCheck_Union Type { get; set; }

	public object Value { get; set; }

	public IRangeCheck_UnionUnion()
	{
		Type = IRangeCheck_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRangeCheckT AsIRangeCheck()
	{
		return As<IRangeCheckT>();
	}

	public static IRangeCheck_UnionUnion FromIRangeCheck(IRangeCheckT _irangecheck)
	{
		return new IRangeCheck_UnionUnion
		{
			Type = IRangeCheck_Union.IRangeCheck,
			Value = _irangecheck
		};
	}

	public IConeRangeCheckT AsIConeRangeCheck()
	{
		return As<IConeRangeCheckT>();
	}

	public static IRangeCheck_UnionUnion FromIConeRangeCheck(IConeRangeCheckT _iconerangecheck)
	{
		return new IRangeCheck_UnionUnion
		{
			Type = IRangeCheck_Union.IConeRangeCheck,
			Value = _iconerangecheck
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRangeCheck_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRangeCheck_Union.IRangeCheck => IRangeCheck.Pack(builder, _o.AsIRangeCheck()).Value, 
			IRangeCheck_Union.IConeRangeCheck => IConeRangeCheck.Pack(builder, _o.AsIConeRangeCheck()).Value, 
			_ => 0, 
		};
	}
}
