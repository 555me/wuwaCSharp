using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewSplineMoveType_UnionUnion
{
	public INewSplineMoveType_Union Type { get; set; }

	public object Value { get; set; }

	public INewSplineMoveType_UnionUnion()
	{
		Type = INewSplineMoveType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INewSplineMoveTypeT AsINewSplineMoveType()
	{
		return As<INewSplineMoveTypeT>();
	}

	public static INewSplineMoveType_UnionUnion FromINewSplineMoveType(INewSplineMoveTypeT _inewsplinemovetype)
	{
		return new INewSplineMoveType_UnionUnion
		{
			Type = INewSplineMoveType_Union.INewSplineMoveType,
			Value = _inewsplinemovetype
		};
	}

	public IFrontAxleTrackingSplineMoveT AsIFrontAxleTrackingSplineMove()
	{
		return As<IFrontAxleTrackingSplineMoveT>();
	}

	public static INewSplineMoveType_UnionUnion FromIFrontAxleTrackingSplineMove(IFrontAxleTrackingSplineMoveT _ifrontaxletrackingsplinemove)
	{
		return new INewSplineMoveType_UnionUnion
		{
			Type = INewSplineMoveType_Union.IFrontAxleTrackingSplineMove,
			Value = _ifrontaxletrackingsplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, INewSplineMoveType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INewSplineMoveType_Union.INewSplineMoveType => INewSplineMoveType.Pack(builder, _o.AsINewSplineMoveType()).Value, 
			INewSplineMoveType_Union.IFrontAxleTrackingSplineMove => IFrontAxleTrackingSplineMove.Pack(builder, _o.AsIFrontAxleTrackingSplineMove()).Value, 
			_ => 0, 
		};
	}
}
