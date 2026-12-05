using System;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowTransitionToSpline : LevelFlowActionBase
{
	private LevelFlowTransitionToSplineParam? Param;

	public float TraceLength = 1000f;

	public float TraceStartOffset = 500f;

	private readonly float MotorcycleOffset;

	public LevelFlowTransitionToSpline Init(LevelFlowTransitionToSplineParam param)
	{
		Param = param;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (Param == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "[LevelFlowTransitionToSpline]Param is undefined", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(Param.EntityId);
		if (entityById == null || !entityById.IsInit || entityById.Entity == null)
		{
			Log.Instance.Warn((ELogModule)275, (ELogAuthor)59, "[MoveWithSpline]实体无效", new ReadOnlySpan<(string, object)>(("PbDataId", (object)Param.EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		WorldEntity entity = entityById.Entity;
		if (((Entity)entity).GetComponent<VehicleMoveComponent>() == null)
		{
			Log.Instance.Warn((ELogModule)275, (ELogAuthor)59, "[MoveWithSpline]实体没有MoveComp", new ReadOnlySpan<(string, object)>(("PbDataId", (object)((ObjectBase)entity).Id)));
			FinishExecute(isSuccess: false);
			return;
		}
		Transform val = Transform.Create((ITransform)(object)GameSplineModel.Instance.LoadAndGetSplineComponent(Param.SplineId, ((ObjectBase)entity).Id, EIdType.EntityId).D_GetTransformAtDistanceAlongSpline(0f, (ESplineCoordinateSpace)1, false));
		if (Param.SnapToWall)
		{
			SnapSplineTransformToWall(val);
		}
		VehiclePathMoveTask vehiclePathMoveTask = VehiclePathMoveController.Instance.CreateMotorcycleMoveToTask((Entity)(object)entity, val, Param.Speed);
		if (vehiclePathMoveTask == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "CreateMotorcycleMoveToTask failed", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		vehiclePathMoveTask.CurveInfo.SplineId = -Param.SplineId;
		vehiclePathMoveTask.NeedSync = false;
		vehiclePathMoveTask.SimulateRotation = Param.SimulateRotation;
		vehiclePathMoveTask.KeepForward = Param.KeepForward;
		vehiclePathMoveTask.OnMoveEndHandle = FinishExecute;
		VehiclePathMoveController.Instance.AddSplineMoveTask(vehiclePathMoveTask);
	}

	private void SnapSplineTransformToWall(Transform outTransform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement val = new UTraceSphereElement();
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		val.Radius = 30f;
		((UTraceBaseElement)val).bTraceComplex = false;
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		float traceStartOffset = TraceStartOffset;
		float traceLength = TraceLength;
		Vector val2 = Vector.Create();
		outTransform.GetRotation().RotateVector(Vector.UpVectorProxy, val2);
		Vector val3 = Vector.Create();
		val2.GetSafeNormal(val3, 9.99999993922529E-09);
		val3.MultiplyEqual((double)traceStartOffset);
		val3.AdditionEqual(outTransform.GetLocation());
		Vector val4 = Vector.Create();
		val2.GetSafeNormal(val4, 9.99999993922529E-09);
		val4.MultiplyEqual((double)(0f - traceLength));
		val4.AdditionEqual(outTransform.GetLocation());
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)val, (IVector)(object)val3);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)val, (IVector)(object)val4);
		if (TraceElementCommon.Instance.SphereTrace(val, "BuildWallSpline") && ((UTraceBaseElement)val).HitResult != null)
		{
			Vector val5 = Vector.Create();
			TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)val).HitResult, 0, (IVector)(object)val5);
			Vector val6 = Vector.Create();
			TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)val).HitResult, 0, (IVector)(object)val6);
			val6.Multiply((double)MotorcycleOffset, val6);
			val5.AdditionEqual(val6);
			outTransform.SetLocation((IVector)(object)val5);
		}
	}
}
