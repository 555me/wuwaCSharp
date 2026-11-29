using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineType_UnionUnion
{
	public IStopNewMoveWithSplineType_Union Type { get; set; }

	public object Value { get; set; }

	public IStopNewMoveWithSplineType_UnionUnion()
	{
		Type = IStopNewMoveWithSplineType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStopNewMoveWithSplineTypeT AsIStopNewMoveWithSplineType()
	{
		return As<IStopNewMoveWithSplineTypeT>();
	}

	public static IStopNewMoveWithSplineType_UnionUnion FromIStopNewMoveWithSplineType(IStopNewMoveWithSplineTypeT _istopnewmovewithsplinetype)
	{
		return new IStopNewMoveWithSplineType_UnionUnion
		{
			Type = IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineType,
			Value = _istopnewmovewithsplinetype
		};
	}

	public IStopNewMoveWithSplineAtCurrentPosT AsIStopNewMoveWithSplineAtCurrentPos()
	{
		return As<IStopNewMoveWithSplineAtCurrentPosT>();
	}

	public static IStopNewMoveWithSplineType_UnionUnion FromIStopNewMoveWithSplineAtCurrentPos(IStopNewMoveWithSplineAtCurrentPosT _istopnewmovewithsplineatcurrentpos)
	{
		return new IStopNewMoveWithSplineType_UnionUnion
		{
			Type = IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtCurrentPos,
			Value = _istopnewmovewithsplineatcurrentpos
		};
	}

	public IStopNewMoveWithSplineAtStartPointT AsIStopNewMoveWithSplineAtStartPoint()
	{
		return As<IStopNewMoveWithSplineAtStartPointT>();
	}

	public static IStopNewMoveWithSplineType_UnionUnion FromIStopNewMoveWithSplineAtStartPoint(IStopNewMoveWithSplineAtStartPointT _istopnewmovewithsplineatstartpoint)
	{
		return new IStopNewMoveWithSplineType_UnionUnion
		{
			Type = IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtStartPoint,
			Value = _istopnewmovewithsplineatstartpoint
		};
	}

	public IStopNewMoveWithSplineAtEndPointT AsIStopNewMoveWithSplineAtEndPoint()
	{
		return As<IStopNewMoveWithSplineAtEndPointT>();
	}

	public static IStopNewMoveWithSplineType_UnionUnion FromIStopNewMoveWithSplineAtEndPoint(IStopNewMoveWithSplineAtEndPointT _istopnewmovewithsplineatendpoint)
	{
		return new IStopNewMoveWithSplineType_UnionUnion
		{
			Type = IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtEndPoint,
			Value = _istopnewmovewithsplineatendpoint
		};
	}

	public IStopNewMoveWithSplineAtTargetPointT AsIStopNewMoveWithSplineAtTargetPoint()
	{
		return As<IStopNewMoveWithSplineAtTargetPointT>();
	}

	public static IStopNewMoveWithSplineType_UnionUnion FromIStopNewMoveWithSplineAtTargetPoint(IStopNewMoveWithSplineAtTargetPointT _istopnewmovewithsplineattargetpoint)
	{
		return new IStopNewMoveWithSplineType_UnionUnion
		{
			Type = IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtTargetPoint,
			Value = _istopnewmovewithsplineattargetpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IStopNewMoveWithSplineType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineType => IStopNewMoveWithSplineType.Pack(builder, _o.AsIStopNewMoveWithSplineType()).Value, 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtCurrentPos => IStopNewMoveWithSplineAtCurrentPos.Pack(builder, _o.AsIStopNewMoveWithSplineAtCurrentPos()).Value, 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtStartPoint => IStopNewMoveWithSplineAtStartPoint.Pack(builder, _o.AsIStopNewMoveWithSplineAtStartPoint()).Value, 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtEndPoint => IStopNewMoveWithSplineAtEndPoint.Pack(builder, _o.AsIStopNewMoveWithSplineAtEndPoint()).Value, 
			IStopNewMoveWithSplineType_Union.IStopNewMoveWithSplineAtTargetPoint => IStopNewMoveWithSplineAtTargetPoint.Pack(builder, _o.AsIStopNewMoveWithSplineAtTargetPoint()).Value, 
			_ => 0, 
		};
	}
}
