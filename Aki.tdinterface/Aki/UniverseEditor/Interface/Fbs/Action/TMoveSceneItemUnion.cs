using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMoveSceneItemUnion
{
	public TMoveSceneItem Type { get; set; }

	public object Value { get; set; }

	public TMoveSceneItemUnion()
	{
		Type = TMoveSceneItem.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICycleMoveToPointsT AsICycleMoveToPoints()
	{
		return As<ICycleMoveToPointsT>();
	}

	public static TMoveSceneItemUnion FromICycleMoveToPoints(ICycleMoveToPointsT _icyclemovetopoints)
	{
		return new TMoveSceneItemUnion
		{
			Type = TMoveSceneItem.ICycleMoveToPoints,
			Value = _icyclemovetopoints
		};
	}

	public IMoveToEntityT AsIMoveToEntity()
	{
		return As<IMoveToEntityT>();
	}

	public static TMoveSceneItemUnion FromIMoveToEntity(IMoveToEntityT _imovetoentity)
	{
		return new TMoveSceneItemUnion
		{
			Type = TMoveSceneItem.IMoveToEntity,
			Value = _imovetoentity
		};
	}

	public IMoveToPointT AsIMoveToPoint()
	{
		return As<IMoveToPointT>();
	}

	public static TMoveSceneItemUnion FromIMoveToPoint(IMoveToPointT _imovetopoint)
	{
		return new TMoveSceneItemUnion
		{
			Type = TMoveSceneItem.IMoveToPoint,
			Value = _imovetopoint
		};
	}

	public IMoveToRelativePositionT AsIMoveToRelativePosition()
	{
		return As<IMoveToRelativePositionT>();
	}

	public static TMoveSceneItemUnion FromIMoveToRelativePosition(IMoveToRelativePositionT _imovetorelativeposition)
	{
		return new TMoveSceneItemUnion
		{
			Type = TMoveSceneItem.IMoveToRelativePosition,
			Value = _imovetorelativeposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMoveSceneItemUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMoveSceneItem.ICycleMoveToPoints => ICycleMoveToPoints.Pack(builder, _o.AsICycleMoveToPoints()).Value, 
			TMoveSceneItem.IMoveToEntity => IMoveToEntity.Pack(builder, _o.AsIMoveToEntity()).Value, 
			TMoveSceneItem.IMoveToPoint => IMoveToPoint.Pack(builder, _o.AsIMoveToPoint()).Value, 
			TMoveSceneItem.IMoveToRelativePosition => IMoveToRelativePosition.Pack(builder, _o.AsIMoveToRelativePosition()).Value, 
			_ => 0, 
		};
	}
}
