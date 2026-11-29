using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TRangeUnion
{
	public TRange Type { get; set; }

	public object Value { get; set; }

	public TRangeUnion()
	{
		Type = TRange.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBoxRangeT AsIBoxRange()
	{
		return As<IBoxRangeT>();
	}

	public static TRangeUnion FromIBoxRange(IBoxRangeT _iboxrange)
	{
		return new TRangeUnion
		{
			Type = TRange.IBoxRange,
			Value = _iboxrange
		};
	}

	public ICircleRangeT AsICircleRange()
	{
		return As<ICircleRangeT>();
	}

	public static TRangeUnion FromICircleRange(ICircleRangeT _icirclerange)
	{
		return new TRangeUnion
		{
			Type = TRange.ICircleRange,
			Value = _icirclerange
		};
	}

	public ICylinderT AsICylinder()
	{
		return As<ICylinderT>();
	}

	public static TRangeUnion FromICylinder(ICylinderT _icylinder)
	{
		return new TRangeUnion
		{
			Type = TRange.ICylinder,
			Value = _icylinder
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRangeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRange.IBoxRange => IBoxRange.Pack(builder, _o.AsIBoxRange()).Value, 
			TRange.ICircleRange => ICircleRange.Pack(builder, _o.AsICircleRange()).Value, 
			TRange.ICylinder => ICylinder.Pack(builder, _o.AsICylinder()).Value, 
			_ => 0, 
		};
	}
}
