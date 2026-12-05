using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaySplinePointType_UnionUnion
{
	public IWaySplinePointType_Union Type { get; set; }

	public object Value { get; set; }

	public IWaySplinePointType_UnionUnion()
	{
		Type = IWaySplinePointType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWaySplinePointTypeT AsIWaySplinePointType()
	{
		return As<IWaySplinePointTypeT>();
	}

	public static IWaySplinePointType_UnionUnion FromIWaySplinePointType(IWaySplinePointTypeT _iwaysplinepointtype)
	{
		return new IWaySplinePointType_UnionUnion
		{
			Type = IWaySplinePointType_Union.IWaySplinePointType,
			Value = _iwaysplinepointtype
		};
	}

	public IWaySplineCommonPointT AsIWaySplineCommonPoint()
	{
		return As<IWaySplineCommonPointT>();
	}

	public static IWaySplinePointType_UnionUnion FromIWaySplineCommonPoint(IWaySplineCommonPointT _iwaysplinecommonpoint)
	{
		return new IWaySplinePointType_UnionUnion
		{
			Type = IWaySplinePointType_Union.IWaySplineCommonPoint,
			Value = _iwaysplinecommonpoint
		};
	}

	public IWaySplineStartPointT AsIWaySplineStartPoint()
	{
		return As<IWaySplineStartPointT>();
	}

	public static IWaySplinePointType_UnionUnion FromIWaySplineStartPoint(IWaySplineStartPointT _iwaysplinestartpoint)
	{
		return new IWaySplinePointType_UnionUnion
		{
			Type = IWaySplinePointType_Union.IWaySplineStartPoint,
			Value = _iwaysplinestartpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWaySplinePointType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWaySplinePointType_Union.IWaySplinePointType => IWaySplinePointType.Pack(builder, _o.AsIWaySplinePointType()).Value, 
			IWaySplinePointType_Union.IWaySplineCommonPoint => IWaySplineCommonPoint.Pack(builder, _o.AsIWaySplineCommonPoint()).Value, 
			IWaySplinePointType_Union.IWaySplineStartPoint => IWaySplineStartPoint.Pack(builder, _o.AsIWaySplineStartPoint()).Value, 
			_ => 0, 
		};
	}
}
