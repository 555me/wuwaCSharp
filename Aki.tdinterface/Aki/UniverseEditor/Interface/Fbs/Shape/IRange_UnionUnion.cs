using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IRange_UnionUnion
{
	public IRange_Union Type { get; set; }

	public object Value { get; set; }

	public IRange_UnionUnion()
	{
		Type = IRange_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRangeT AsIRange()
	{
		return As<IRangeT>();
	}

	public static IRange_UnionUnion FromIRange(IRangeT _irange)
	{
		return new IRange_UnionUnion
		{
			Type = IRange_Union.IRange,
			Value = _irange
		};
	}

	public ICircleRangeT AsICircleRange()
	{
		return As<ICircleRangeT>();
	}

	public static IRange_UnionUnion FromICircleRange(ICircleRangeT _icirclerange)
	{
		return new IRange_UnionUnion
		{
			Type = IRange_Union.ICircleRange,
			Value = _icirclerange
		};
	}

	public IBoxRangeT AsIBoxRange()
	{
		return As<IBoxRangeT>();
	}

	public static IRange_UnionUnion FromIBoxRange(IBoxRangeT _iboxrange)
	{
		return new IRange_UnionUnion
		{
			Type = IRange_Union.IBoxRange,
			Value = _iboxrange
		};
	}

	public ICylinderT AsICylinder()
	{
		return As<ICylinderT>();
	}

	public static IRange_UnionUnion FromICylinder(ICylinderT _icylinder)
	{
		return new IRange_UnionUnion
		{
			Type = IRange_Union.ICylinder,
			Value = _icylinder
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRange_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRange_Union.IRange => IRange.Pack(builder, _o.AsIRange()).Value, 
			IRange_Union.ICircleRange => ICircleRange.Pack(builder, _o.AsICircleRange()).Value, 
			IRange_Union.IBoxRange => IBoxRange.Pack(builder, _o.AsIBoxRange()).Value, 
			IRange_Union.ICylinder => ICylinder.Pack(builder, _o.AsICylinder()).Value, 
			_ => 0, 
		};
	}
}
