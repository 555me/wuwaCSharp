using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TWaySplinePointTypeUnion
{
	public TWaySplinePointType Type { get; set; }

	public object Value { get; set; }

	public TWaySplinePointTypeUnion()
	{
		Type = TWaySplinePointType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWaySplineCommonPointT AsIWaySplineCommonPoint()
	{
		return As<IWaySplineCommonPointT>();
	}

	public static TWaySplinePointTypeUnion FromIWaySplineCommonPoint(IWaySplineCommonPointT _iwaysplinecommonpoint)
	{
		return new TWaySplinePointTypeUnion
		{
			Type = TWaySplinePointType.IWaySplineCommonPoint,
			Value = _iwaysplinecommonpoint
		};
	}

	public IWaySplineStartPointT AsIWaySplineStartPoint()
	{
		return As<IWaySplineStartPointT>();
	}

	public static TWaySplinePointTypeUnion FromIWaySplineStartPoint(IWaySplineStartPointT _iwaysplinestartpoint)
	{
		return new TWaySplinePointTypeUnion
		{
			Type = TWaySplinePointType.IWaySplineStartPoint,
			Value = _iwaysplinestartpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TWaySplinePointTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TWaySplinePointType.IWaySplineCommonPoint => IWaySplineCommonPoint.Pack(builder, _o.AsIWaySplineCommonPoint()).Value, 
			TWaySplinePointType.IWaySplineStartPoint => IWaySplineStartPoint.Pack(builder, _o.AsIWaySplineStartPoint()).Value, 
			_ => 0, 
		};
	}
}
