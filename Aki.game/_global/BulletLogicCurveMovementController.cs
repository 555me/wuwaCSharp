using System;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Data.PathLine.PathLine_Bullet;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletLogicCurveMovementController : BulletLogicController<LogicDataSplineMovement, float>
{
	private const string PROFILE_KEY = "BulletLogicCurveMovementController_GetDestLocation";

	private const float HEIGHT_DETECT = 500f;

	private const float DRAW_DURATION = 5f;

	private USplineComponent? SplineComp;

	private readonly BulletActorComponent ActorComp;

	private readonly BulletInfo BulletInfo;

	private float MovingTimeMs;

	private float ScaleSpline;

	private float Duration;

	private UTraceLineElement? LineTrace;

	public BulletLogicCurveMovementController(LogicDataSplineMovement param, Entity bullet)
		: base(param, bullet)
	{
		MovingTimeMs = 0f;
		ScaleSpline = 1f;
		ActorComp = ((Entity)Bullet).GetComponent<BulletActorComponent>();
		BulletInfo = Bullet.GetBulletInfo();
	}

	public override void OnInit()
	{
		ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)LogicController.SplineTrace).ToAssetPathName(), (Action<UClass, string>)((UClass? splineTrace, string path) =>
		{
			SpawnCurve(splineTrace);
		}), 100, "js_undefined");
		BulletInfo.BulletDataMain.Execution.MovementReplaced = true;
	}

	public override void OnBulletDestroy()
	{
		if (SplineComp != null)
		{
			ActorSystem.Instance.Put("BulletLogicCurveMovementController.OnBulletDestroy", ((UActorComponent)SplineComp).GetOwner(), (TClearFunction)null);
			SplineComp = null;
		}
	}

	private void SpawnCurve(UClass splineTrace)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		BulletEntity bullet = Bullet;
		if (bullet == null || !((ObjectBase)bullet).Valid || !(LogicController.SplineTrace != (TSoftClassPtr<BP_BasePathLineBullet_C>)null))
		{
			return;
		}
		Nullable destLocation = GetDestLocation();
		Nullable val;
		if (!destLocation.HasValue)
		{
			val = null;
		}
		else
		{
			FVectorDouble actorLocation = ActorComp.ActorLocation;
			FVectorDouble value = destLocation.Value;
			val = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref value);
		}
		Nullable val2 = val;
		FTransformDouble val3 = UKismetMathLibrary.MakeTransformDouble(ActorComp.ActorLocation, destLocation.HasValue ? val2.Value : ActorComp.ActorRotation, Vector.OneVector);
		AActor val4 = ActorSystem.Instance.Get(splineTrace.ClassStackOnlyPtr, val3, (AActor)null, true);
		if (!ObjectUtils.IsValid((UObject)(object)val4))
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "加载的Spline为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(val4 is BP_BasePathLineBullet_C bP_BasePathLineBullet_C))
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "加载的Spline不是BP_BasePathLineBullet_C类型", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SplineComp = bP_BasePathLineBullet_C.Spline;
		int numberOfSplinePoints = SplineComp.GetNumberOfSplinePoints();
		FVectorDouble val5 = SplineComp.D_GetLocationAtSplinePoint(numberOfSplinePoints - 1, (ESplineCoordinateSpace)1);
		FVectorDouble val6 = SplineComp.D_GetLocationAtSplinePoint(0, (ESplineCoordinateSpace)1);
		double num = FVectorDouble.DistSquared(ref val6, ref val5);
		double num2;
		if (!destLocation.HasValue)
		{
			num2 = SplineComp.GetSplineLength();
		}
		else
		{
			FVectorDouble actorLocation = ActorComp.ActorLocation;
			FVectorDouble value = destLocation.Value;
			num2 = FVectorDouble.DistSquared(ref actorLocation, ref value);
		}
		double num3 = num2;
		if (destLocation.HasValue)
		{
			ScaleSpline = (float)Math.Sqrt(num3 / num);
			((UActorComponent)SplineComp).GetOwner().D_SetActorScale3D((ref Vector.OneVectorDouble) * (double)ScaleSpline);
		}
		Duration = CalculateDuration();
		SplineComp.Duration = Duration;
	}

	public override void BulletLogicAction(float deltaTime)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (SplineComp == null)
		{
			return;
		}
		float movingTimeMs = MovingTimeMs;
		if (!BulletInfo.NeedDestroy)
		{
			FVectorDouble value = SplineComp.D_GetLocationAtTime(movingTimeMs, (ESplineCoordinateSpace)1, true);
			ActorComp.SetActorLocation(value);
			if (LogicController.IsForwardTangent)
			{
				FRotator rotationAtTime = SplineComp.GetRotationAtTime(movingTimeMs, (ESplineCoordinateSpace)1, true);
				ActorComp.SetActorRotation(rotationAtTime);
			}
			MovingTimeMs += deltaTime * ((EntityComponent)ActorComp).TimeDilation;
		}
		if (movingTimeMs >= Duration)
		{
			if (ObjectUtils.SoftObjectReferenceValid<UEffectModelBase>(LogicController.EffectOnReach))
			{
				AActor owner = ActorComp.Owner;
				int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)owner, new Nullable(owner.D_GetTransform()), ((FSoftObjectPtr)LogicController.EffectOnReach).ToAssetPathName(), "[BulletLogicCurveMovementController.BulletLogicAction]", new EffectContext(((ObjectBase)(BulletInfo.Attacker?)).Id));
				EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, id, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
			}
			if (LogicController.IsDestroyReach)
			{
				BulletController.Instance.DestroyBullet(((ObjectBase)Bullet).Id, LogicController.IsSummonOnReach);
			}
		}
	}

	private void InitTraceInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)LineTrace).bIsSingle = true;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)LineTrace).DrawTime = 5f;
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearRed);
	}

	private Nullable GetDestLocation()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		Entity? target = BulletInfo.Target;
		BaseActorComponent baseActorComponent = ((target != null && ((ObjectBase)target).Valid) ? BulletInfo.TargetActorComp : null);
		if (LogicController.UseTargetLocation)
		{
			return BulletUtil.GetTargetLocation(baseActorComponent, FNameUtil.NONE, BulletInfo);
		}
		if (LineTrace == null)
		{
			InitTraceInfo();
		}
		bool flag = baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid;
		FVectorDouble 坐标点 = new FVectorDouble();
		BPL_Fight_C.获取Actor周围坐标点(flag ? baseActorComponent.Owner : BulletInfo.AttackerActorComp.Owner, flag ? LogicController.Rotate : LogicController.SelfRotate, 0f, flag ? LogicController.Length : LogicController.SelfLength, (UObject?)(object)ActorComp.Owner, ref 坐标点);
		坐标点.Z += (flag ? LogicController.Height : LogicController.SelfHeight);
		((UTraceBaseElement)LineTrace).SetStartLocation(坐标点.X, 坐标点.Y, 坐标点.Z + 500.0);
		((UTraceBaseElement)LineTrace).SetEndLocation(坐标点.X, 坐标点.Y, 坐标点.Z - 500.0);
		IVector val = (IVector)(object)坐标点;
		bool flag2 = TraceElementCommon.Instance.LineTrace(LineTrace, "BulletLogicCurveMovementController_GetDestLocation");
		UKuroHitResult hitResult = ((UTraceBaseElement)LineTrace).HitResult;
		if (flag2 && hitResult.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, val);
			val.Z += (double)(flag ? LogicController.Height : LogicController.SelfHeight);
		}
		return (FVectorDouble)(object)val;
	}

	private float CalculateDuration()
	{
		float duration = LogicController.Duration;
		float maxSpeed = LogicController.MaxSpeed;
		float minSpeed = LogicController.MinSpeed;
		float num = SplineComp.GetSplineLength() * ScaleSpline;
		double num2 = ((minSpeed > 0f) ? ((double)(num / minSpeed)) : 3.402823466E+38);
		float num3 = ((maxSpeed > 0f) ? (num / maxSpeed) : 0f);
		return (float)(MathUtils.Instance.Clamp((double)duration, (double)num3, num2) * (double)TimeUtil.Instance.InverseMillisecond);
	}
}
