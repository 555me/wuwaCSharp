using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveSceneItemType_UnionUnion
{
	public IMoveSceneItemType_Union Type { get; set; }

	public object Value { get; set; }

	public IMoveSceneItemType_UnionUnion()
	{
		Type = IMoveSceneItemType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMoveSceneItemTypeT AsIMoveSceneItemType()
	{
		return As<IMoveSceneItemTypeT>();
	}

	public static IMoveSceneItemType_UnionUnion FromIMoveSceneItemType(IMoveSceneItemTypeT _imovesceneitemtype)
	{
		return new IMoveSceneItemType_UnionUnion
		{
			Type = IMoveSceneItemType_Union.IMoveSceneItemType,
			Value = _imovesceneitemtype
		};
	}

	public IMoveToPointT AsIMoveToPoint()
	{
		return As<IMoveToPointT>();
	}

	public static IMoveSceneItemType_UnionUnion FromIMoveToPoint(IMoveToPointT _imovetopoint)
	{
		return new IMoveSceneItemType_UnionUnion
		{
			Type = IMoveSceneItemType_Union.IMoveToPoint,
			Value = _imovetopoint
		};
	}

	public ICycleMoveToPointsT AsICycleMoveToPoints()
	{
		return As<ICycleMoveToPointsT>();
	}

	public static IMoveSceneItemType_UnionUnion FromICycleMoveToPoints(ICycleMoveToPointsT _icyclemovetopoints)
	{
		return new IMoveSceneItemType_UnionUnion
		{
			Type = IMoveSceneItemType_Union.ICycleMoveToPoints,
			Value = _icyclemovetopoints
		};
	}

	public IMoveToRelativePositionT AsIMoveToRelativePosition()
	{
		return As<IMoveToRelativePositionT>();
	}

	public static IMoveSceneItemType_UnionUnion FromIMoveToRelativePosition(IMoveToRelativePositionT _imovetorelativeposition)
	{
		return new IMoveSceneItemType_UnionUnion
		{
			Type = IMoveSceneItemType_Union.IMoveToRelativePosition,
			Value = _imovetorelativeposition
		};
	}

	public IMoveToEntityT AsIMoveToEntity()
	{
		return As<IMoveToEntityT>();
	}

	public static IMoveSceneItemType_UnionUnion FromIMoveToEntity(IMoveToEntityT _imovetoentity)
	{
		return new IMoveSceneItemType_UnionUnion
		{
			Type = IMoveSceneItemType_Union.IMoveToEntity,
			Value = _imovetoentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMoveSceneItemType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMoveSceneItemType_Union.IMoveSceneItemType => IMoveSceneItemType.Pack(builder, _o.AsIMoveSceneItemType()).Value, 
			IMoveSceneItemType_Union.IMoveToPoint => IMoveToPoint.Pack(builder, _o.AsIMoveToPoint()).Value, 
			IMoveSceneItemType_Union.ICycleMoveToPoints => ICycleMoveToPoints.Pack(builder, _o.AsICycleMoveToPoints()).Value, 
			IMoveSceneItemType_Union.IMoveToRelativePosition => IMoveToRelativePosition.Pack(builder, _o.AsIMoveToRelativePosition()).Value, 
			IMoveSceneItemType_Union.IMoveToEntity => IMoveToEntity.Pack(builder, _o.AsIMoveToEntity()).Value, 
			_ => 0, 
		};
	}
}
