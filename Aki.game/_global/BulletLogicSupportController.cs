using CSharpScript.Game.Utils;
using UnrealEngine;

public class BulletLogicSupportController : BulletLogicController<LogicDataSupport, Entity>
{
	private const string PROFILE_KEY = "BulletLogicSupportController_GetHitPointTransform";

	private const float DRAW_TIME = 5f;

	private UTraceLineElement? LineTrace;

	private Vector? TempImpactPoint;

	public BulletLogicSupportController(LogicDataSupport logicConfig, Entity bulletEntity)
		: base(logicConfig, bulletEntity)
	{
	}

	public override void OnInit()
	{
		InitTraceInfo();
		Bullet.GetBulletInfo().BulletDataMain.Execution.SupportCamp.Add(LogicController.Camp);
	}

	private void InitTraceInfo()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		TempImpactPoint = Vector.Create(0.0, 0.0, 0.0);
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).bIsSingle = true;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Bullet);
		((UTraceBaseElement)LineTrace).DrawTime = 5f;
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearRed);
	}

	public override void BulletLogicAction(Entity otherBullet)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = (otherBullet as BulletEntity).GetBulletInfo();
		if (bulletInfo.AttackerCamp == LogicController.Camp && !bulletInfo.HasTag(LogicController.Tag))
		{
			bulletInfo.AddTag(LogicController.Tag);
			if (ObjectUtils.SoftObjectReferenceValid<UEffectModelBase>(LogicController.Effect))
			{
				FTransformDouble hitPointTransform = GetHitPointTransform(otherBullet);
				BulletStaticFunction.PlayBulletEffect((UObject)(object)GlobalData.World, ((object)((FSoftObjectPtr)LogicController.Effect).GetAssetPathName()/*cast due to constrained. prefix*/).ToString(), hitPointTransform, Bullet.GetBulletInfo(), "[BulletLogicSupportController.BulletLogicAction] " + bulletInfo.BulletRowName);
			}
		}
	}

	private FTransformDouble GetHitPointTransform(Entity otherBullet)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		BulletActorComponent component = ((Entity)Bullet).GetComponent<BulletActorComponent>();
		AActor owner = otherBullet.GetComponent<BulletActorComponent>().Owner;
		FTransformDouble val = owner.D_GetTransform();
		FVectorDouble val2 = UKismetMathLibrary.D_TransformLocation(ref val, (otherBullet as BulletEntity).Data.Base.CenterOffset.ToUeVector(false));
		val = component.ActorTransform;
		FVectorDouble val3 = UKismetMathLibrary.D_TransformLocation(ref val, Bullet.Data.Base.CenterOffset.ToUeVector(false));
		if (LineTrace == null)
		{
			InitTraceInfo();
		}
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)owner;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)val2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)val3);
		bool flag = TraceElementCommon.Instance.LineTrace(LineTrace, "BulletLogicSupportController_GetHitPointTransform");
		UKuroHitResult hitResult = ((UTraceBaseElement)LineTrace).HitResult;
		FTransformDouble result;
		if (flag && hitResult.bBlockingHit)
		{
			TraceElementCommon.Instance.GetImpactPoint(hitResult, 0, (IVector)(object)TempImpactPoint);
			FRotator actorRotation = component.ActorRotation;
			FQuat val4 = actorRotation.Quaternion();
			FVectorDouble val5 = TempImpactPoint.ToUeVector(false);
			result = new FTransformDouble(ref val4, ref val5);
		}
		else
		{
			result = owner.D_GetTransform();
		}
		((UTraceBaseElement)LineTrace).WorldContextObject = null;
		return result;
	}
}
