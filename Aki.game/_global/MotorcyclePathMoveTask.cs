using System;
using UnrealEngine;

public class MotorcyclePathMoveTask(Entity entity, PathCurveInfo curveInfo, MoveStateInfo stateInfo) : VehiclePathMoveTask(entity, curveInfo, stateInfo)
{
	private const int MaxDegreePreSecond = 180;

	public float TraceLength = 1000f;

	public float TraceStartOffset = 500f;

	private const int MotorcycleOffset = 50;

	private UTraceSphereElement? TraceElement;

	private readonly Vector UpDirection = Vector.Create();

	protected Vector TmpVector1 = Vector.Create();

	protected Vector TmpVector3 = Vector.Create();

	protected Rotator TmpRotator = Rotator.Create();

	public override bool Update(float delta)
	{
		if (CurveInfo == null || StateInfo == null)
		{
			return false;
		}
		if (VehicleEntity == null || !((ObjectBase)VehicleEntity).Valid)
		{
			return false;
		}
		float timeDilation = VehicleEntity.TimeDilation;
		UpdateRatio(delta * timeDilation);
		UpdateTransform(delta * timeDilation);
		return true;
	}

	protected override void UpdateTransform(float delta)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (StateInfo != null && CurveInfo != null)
		{
			GetRawUpdateTransform(TmpTrans);
			if (SimulateRotation)
			{
				AdjustSplineTransform(TmpTrans);
			}
			else if (KeepForward)
			{
				AdjustKeepForwardSplineTransform(TmpTrans);
			}
			Quat actorQuatProxy = ActorComp.ActorQuatProxy;
			float num = 180f * delta;
			float num2 = MathCommon.RadianToDegree((float)Quat.AngularDistance(actorQuatProxy, TmpTrans.GetRotation()));
			MathUtils instance = MathUtils.Instance;
			float num3 = ((instance != null) ? instance.Clamp(num / num2, 0f, 1f) : 1f);
			Quat.Slerp(actorQuatProxy, TmpTrans.GetRotation(), num3, TmpQuat);
			FRotator targetRotation = TmpQuat.Rotator((Rotator)null).ToUeRotator();
			string context = $"VehiclePathMoveController.Update(SplineId:{CurveInfo.SplineId})";
			AnimComp.Value.Switch((Action<CharacterAnimationComponent>)((CharacterAnimationComponent t1) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				t1.SetLocationAndRotatorWithKeepingModelBuffer(TmpTrans.GetLocation().ToUeVector(false), targetRotation, 0f, context);
			}), (Action<VehicleAnimationComponent>)((VehicleAnimationComponent t2) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				t2.SetLocationAndRotatorWithKeepingModelBuffer(TmpTrans.GetLocation().ToUeVector(false), targetRotation, 0f, context);
			}));
		}
	}

	private UTraceSphereElement CreateTraceElement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		UTraceSphereElement val = new UTraceSphereElement
		{
			bIsSingle = true,
			bIgnoreSelf = true,
			WorldContextObject = (UObject)(object)ActorComp.Owner,
			Radius = 30f,
			bTraceComplex = false
		};
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		return val;
	}

	public override void GetTransformAtSplineIndex(int index, Transform outTransform)
	{
		CurveInfo.SplineCurve.GetTransformAtSplineIndex(index, (ESplineCoordinateSpace)1, outTransform);
		if (SimulateRotation)
		{
			AdjustSplineTransform(outTransform);
		}
		else if (KeepForward)
		{
			AdjustKeepForwardSplineTransform(TmpTrans);
		}
	}

	private void AdjustSplineTransform(Transform outTransform)
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		if (StateInfo == null || CurveInfo == null)
		{
			return;
		}
		if (TraceElement == null)
		{
			TraceElement = CreateTraceElement();
		}
		float traceStartOffset = TraceStartOffset;
		float traceLength = TraceLength;
		outTransform.GetRotation().RotateVector(Vector.UpVectorProxy, UpDirection);
		Vector tmpVector = TmpVector;
		UpDirection.GetSafeNormal(tmpVector, 9.99999993922529E-09);
		tmpVector.MultiplyEqual((double)traceStartOffset);
		tmpVector.AdditionEqual(outTransform.GetLocation());
		Vector tmpVector2 = TmpVector2;
		UpDirection.GetSafeNormal(tmpVector2, 9.99999993922529E-09);
		tmpVector2.MultiplyEqual((double)(0f - traceLength));
		tmpVector2.AdditionEqual(outTransform.GetLocation());
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)tmpVector);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)tmpVector2);
		if (TraceElementCommon.Instance.SphereTrace(TraceElement, "BuildWallSpline") && ((UTraceBaseElement)TraceElement).HitResult != null)
		{
			Vector tmpVector3 = TmpVector;
			TraceElementCommon instance = TraceElementCommon.Instance;
			if (instance != null)
			{
				instance.GetImpactPoint(((UTraceBaseElement)TraceElement).HitResult, 0, (IVector)(object)tmpVector3);
			}
			Vector tmpVector4 = TmpVector1;
			TraceElementCommon instance2 = TraceElementCommon.Instance;
			if (instance2 != null)
			{
				instance2.GetImpactNormal(((UTraceBaseElement)TraceElement).HitResult, 0, (IVector)(object)tmpVector4);
			}
			tmpVector4.Multiply(50.0, TmpVector2);
			tmpVector3.AdditionEqual(TmpVector2);
			Vector tmpVector5 = TmpVector2;
			CurveInfo.SplineCurve.GetDirectionAtRateAlongSpline((float)StateInfo.PathRatio, (ESplineCoordinateSpace)1, tmpVector5);
			tmpVector5.Normalize(9.99999993922529E-09);
			Vector val = tmpVector4;
			val.Normalize(9.99999993922529E-09);
			Vector tmpVector6 = TmpVector3;
			Vector.CrossProduct(val, tmpVector5, tmpVector6);
			tmpVector6.Normalize(9.99999993922529E-09);
			FRotator val2 = UKismetMathLibrary.MakeRotationFromAxes(tmpVector5.ToUeVectorOld(), tmpVector6.ToUeVectorOld(), val.ToUeVectorOld());
			TmpRotator.DeepCopy(ref val2);
			Quat rotation = TmpRotator.Quaternion((Quat)null);
			outTransform.SetLocation((IVector)(object)tmpVector3);
			outTransform.SetRotation((IQuat)(object)rotation);
		}
	}

	private void AdjustKeepForwardSplineTransform(Transform outTransform)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		outTransform.GetRotation().RotateVector(Vector.UpVectorProxy, TmpVector);
		Vector tmpVector = TmpVector3;
		Vector.CrossProduct(TmpVector, ActorComp.ActorForwardProxy, tmpVector);
		FRotator val = UKismetMathLibrary.MakeRotationFromAxes(ActorComp.ActorForwardProxy.ToUeVectorOld(), tmpVector.ToUeVectorOld(), TmpVector.ToUeVectorOld());
		TmpRotator.DeepCopy(ref val);
		Quat rotation = TmpRotator.Quaternion((Quat)null);
		outTransform.SetRotation((IQuat)(object)rotation);
	}
}
