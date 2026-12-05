using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TStopNewMoveWithSplineTypeUnion
{
	public TStopNewMoveWithSplineType Type { get; set; }

	public object Value { get; set; }

	public TStopNewMoveWithSplineTypeUnion()
	{
		Type = TStopNewMoveWithSplineType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStopNewMoveWithSplineAtCurrentPosT AsIStopNewMoveWithSplineAtCurrentPos()
	{
		return As<IStopNewMoveWithSplineAtCurrentPosT>();
	}

	public static TStopNewMoveWithSplineTypeUnion FromIStopNewMoveWithSplineAtCurrentPos(IStopNewMoveWithSplineAtCurrentPosT _istopnewmovewithsplineatcurrentpos)
	{
		return new TStopNewMoveWithSplineTypeUnion
		{
			Type = TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtCurrentPos,
			Value = _istopnewmovewithsplineatcurrentpos
		};
	}

	public IStopNewMoveWithSplineAtEndPointT AsIStopNewMoveWithSplineAtEndPoint()
	{
		return As<IStopNewMoveWithSplineAtEndPointT>();
	}

	public static TStopNewMoveWithSplineTypeUnion FromIStopNewMoveWithSplineAtEndPoint(IStopNewMoveWithSplineAtEndPointT _istopnewmovewithsplineatendpoint)
	{
		return new TStopNewMoveWithSplineTypeUnion
		{
			Type = TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtEndPoint,
			Value = _istopnewmovewithsplineatendpoint
		};
	}

	public IStopNewMoveWithSplineAtStartPointT AsIStopNewMoveWithSplineAtStartPoint()
	{
		return As<IStopNewMoveWithSplineAtStartPointT>();
	}

	public static TStopNewMoveWithSplineTypeUnion FromIStopNewMoveWithSplineAtStartPoint(IStopNewMoveWithSplineAtStartPointT _istopnewmovewithsplineatstartpoint)
	{
		return new TStopNewMoveWithSplineTypeUnion
		{
			Type = TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtStartPoint,
			Value = _istopnewmovewithsplineatstartpoint
		};
	}

	public IStopNewMoveWithSplineAtTargetPointT AsIStopNewMoveWithSplineAtTargetPoint()
	{
		return As<IStopNewMoveWithSplineAtTargetPointT>();
	}

	public static TStopNewMoveWithSplineTypeUnion FromIStopNewMoveWithSplineAtTargetPoint(IStopNewMoveWithSplineAtTargetPointT _istopnewmovewithsplineattargetpoint)
	{
		return new TStopNewMoveWithSplineTypeUnion
		{
			Type = TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtTargetPoint,
			Value = _istopnewmovewithsplineattargetpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TStopNewMoveWithSplineTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtCurrentPos => IStopNewMoveWithSplineAtCurrentPos.Pack(builder, _o.AsIStopNewMoveWithSplineAtCurrentPos()).Value, 
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtEndPoint => IStopNewMoveWithSplineAtEndPoint.Pack(builder, _o.AsIStopNewMoveWithSplineAtEndPoint()).Value, 
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtStartPoint => IStopNewMoveWithSplineAtStartPoint.Pack(builder, _o.AsIStopNewMoveWithSplineAtStartPoint()).Value, 
			TStopNewMoveWithSplineType.IStopNewMoveWithSplineAtTargetPoint => IStopNewMoveWithSplineAtTargetPoint.Pack(builder, _o.AsIStopNewMoveWithSplineAtTargetPoint()).Value, 
			_ => 0, 
		};
	}
}
