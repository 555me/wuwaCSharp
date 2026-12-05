using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BulletStaticFunction
{
	[StaticVariableRuleIgnore]
	private static readonly FLinearColor collisionColor = new FLinearColor(255f, 80f, 77f, 1f);

	private const int DRAW_SECTOR_ANGLE_PERIOD = 30;

	[StaticVariableRuleIgnore]
	private static readonly Vector UpOffset = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector DownOffset = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector1 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector4 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector5 = Vector.Create();

	public static UPrimitiveComponent CreateMultipleBoxToFan(AActor bullet, double radius, double angle, FVector vector, FName profileName, HashSet<UPrimitiveComponent> boxArray)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!(angle < 180.0)) ? BulletConstant.Instance.FactorBoxTwelve : BulletConstant.Instance.FactorBoxSix);
		FTransform val = new FTransform();
		FRotator val2 = new FRotator(0f, 0f, 0f);
		double num2 = angle / (double)num;
		Vector val3 = Vector.Create(radius / 2.0, 0.0, 0.0);
		val3.AdditionEqual(Vector.Create((IVector)(object)vector));
		FVector val4 = val3.ToUeVectorOld();
		val.SetLocation(ref val4);
		UActorComponent val5 = bullet.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref val, false, default(FName));
		UBoxComponent val6 = (UBoxComponent)(object)((val5 is UBoxComponent) ? val5 : null);
		val6.LineThickness = 5f;
		val6.D_SetBoxExtent(Vector.OneVectorDouble, false);
		((UPrimitiveComponent)val6).SetCollisionProfileName(profileName, true);
		boxArray.Add((UPrimitiveComponent)(object)val6);
		Vector val7 = Vector.Create(0.0, 0.0, 0.0);
		for (int i = 0; i < num / 2; i++)
		{
			val7.FromUeVector(Vector.ForwardVectorProxy);
			val7.RotateAngleAxis(num2, Vector.UpVectorProxy, val7);
			val7.MultiplyEqual(radius / 2.0);
			val7.AdditionEqual(Vector.Create((IVector)(object)vector));
			val4 = val7.ToUeVectorOld();
			val.SetLocation(ref val4);
			val7.Reset();
			val2.Yaw = (float)num2;
			FQuat val8 = val2.Quaternion();
			val.SetRotation(ref val8);
			UActorComponent val9 = bullet.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref val, false, default(FName));
			UBoxComponent val10 = (UBoxComponent)(object)((val9 is UBoxComponent) ? val9 : null);
			val10.LineThickness = 5f;
			val10.D_SetBoxExtent(Vector.OneVectorDouble, false);
			((UPrimitiveComponent)val10).SetCollisionProfileName(profileName, true);
			num2 += angle / (double)num;
			boxArray.Add((UPrimitiveComponent)(object)val10);
		}
		num2 = (0.0 - angle) / (double)num;
		for (int j = 0; j < num / 2; j++)
		{
			val7.FromUeVector(Vector.ForwardVectorProxy);
			val7.RotateAngleAxis(num2, Vector.UpVectorProxy, val7);
			val7.MultiplyEqual(radius / 2.0);
			val7.AdditionEqual(Vector.Create((IVector)(object)vector));
			val4 = val7.ToUeVectorOld();
			val.SetLocation(ref val4);
			val7.Reset();
			val2.Yaw = (float)num2;
			FQuat val8 = val2.Quaternion();
			val.SetRotation(ref val8);
			UActorComponent val11 = bullet.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref val, false, default(FName));
			UBoxComponent val12 = (UBoxComponent)(object)((val11 is UBoxComponent) ? val11 : null);
			val12.LineThickness = 5f;
			val12.D_SetBoxExtent(Vector.OneVectorDouble, false);
			((UPrimitiveComponent)val12).SetCollisionProfileName(profileName, true);
			num2 -= angle / (double)num;
			boxArray.Add((UPrimitiveComponent)(object)val12);
		}
		return (UPrimitiveComponent)(object)val6;
	}

	public static FVector CompCurveVector(double haveTime, double allTime, UCurveVector curve)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float num2 = 0f;
		((UCurveBase)curve).GetTimeRange(ref num2, ref num);
		double num3 = (MathUtils.Instance.IsNearlyZero(allTime, (double?)0.0001) ? 0.0001 : allTime);
		return curve.GetVectorValue((float)MathUtils.Instance.RangeClamp(haveTime / num3, 0.0, 1.0, (double)num2, (double)num));
	}

	public static float CompCurveFloat(float haveTime, float allTime, UCurveFloat curve)
	{
		float num = 0f;
		float num2 = 0f;
		((UCurveBase)curve).GetTimeRange(ref num2, ref num);
		float num3 = (MathUtils.Instance.IsNearlyZero((double)allTime, (double?)0.0001) ? 0.0001f : allTime);
		return curve.GetFloatValue((float)MathUtils.Instance.RangeClamp((double)(haveTime / num3), 0.0, 1.0, (double)num2, (double)num));
	}

	public static void DebugDrawRing(double halfHeight, double radiusMin, double radiusMax, Vector location, Vector upVector)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (!(radiusMax <= 0.0))
		{
			FVectorDouble val = new FVectorDouble(location.X + upVector.X * halfHeight, location.Y + upVector.Y * halfHeight, location.Z + upVector.Z * halfHeight);
			FVectorDouble val2 = new FVectorDouble(location.X - upVector.X * halfHeight, location.Y - upVector.Y * halfHeight, location.Z - upVector.Z * halfHeight);
			if (radiusMin > 0.0)
			{
				UKismetSystemLibrary.D_DrawDebugCylinder((UObject)(object)GlobalData.GameInstance, val, val2, (float)radiusMin, 32, (Nullable)collisionColor, 0f, 0f);
			}
			UKismetSystemLibrary.D_DrawDebugCylinder((UObject)(object)GlobalData.GameInstance, val, val2, (float)radiusMax, 32, (Nullable)collisionColor, 0f, 0f);
		}
	}

	public static void DebugDrawRingWithRotation(double halfHeight, double radiusMin, double radiusMax, Vector location, FQuat rotation)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (!(radiusMax <= 0.0))
		{
			Quat val = Quat.Create(rotation);
			Vector val2 = Vector.Create(0.0, 0.0, halfHeight);
			val.RotateVector(val2, val2);
			val2.AdditionEqual(location);
			Vector val3 = Vector.Create(0.0, 0.0, 0.0 - halfHeight);
			val.RotateVector(val3, val3);
			val3.AdditionEqual(location);
			if (radiusMin > 0.0)
			{
				UKismetSystemLibrary.D_DrawDebugCylinder((UObject)(object)GlobalData.GameInstance, val2.ToUeVector(false), val3.ToUeVector(false), (float)radiusMin, 32, (Nullable)collisionColor, 0f, 0f);
			}
			UKismetSystemLibrary.D_DrawDebugCylinder((UObject)(object)GlobalData.GameInstance, val2.ToUeVector(false), val3.ToUeVector(false), (float)radiusMax, 32, (Nullable)collisionColor, 0f, 0f);
		}
	}

	public static void DebugDrawSector(double halfHeight, double radius, double angle, Quat quat, Vector location, Vector upVector, Nullable color = null, float? duration = null)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		quat.RotateVector(upVector, TmpVector1);
		TmpVector1.Multiply(halfHeight, UpOffset);
		TmpVector1.Multiply(0.0 - halfHeight, DownOffset);
		location.Addition(UpOffset, TmpVector1);
		location.Addition(DownOffset, TmpVector2);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector1.ToUeVector(false), TmpVector2.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		double num = angle * 0.01745329238474369 * 0.5;
		TmpVector3.Set(Math.Cos(num) * radius, Math.Sin(num) * radius, 0.0);
		quat.RotateVector(TmpVector3, TmpVector4);
		TmpVector4.AdditionEqual(location);
		TmpVector5.FromUeVector(TmpVector4);
		TmpVector4.AdditionEqual(UpOffset);
		TmpVector5.AdditionEqual(DownOffset);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector1.ToUeVector(false), TmpVector4.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector2.ToUeVector(false), TmpVector5.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		TmpVector3.Set(Math.Cos(0.0 - num) * radius, Math.Sin(0.0 - num) * radius, 0.0);
		quat.RotateVector(TmpVector3, TmpVector4);
		TmpVector4.AdditionEqual(location);
		TmpVector5.FromUeVector(TmpVector4);
		TmpVector4.AdditionEqual(UpOffset);
		TmpVector5.AdditionEqual(DownOffset);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector4.ToUeVector(false), TmpVector5.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector1.ToUeVector(false), TmpVector4.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector2.ToUeVector(false), TmpVector5.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		int num2 = Math.Max((int)Math.Ceiling(angle / 30.0), 2);
		double num3 = angle / (double)num2 * 0.01745329238474369;
		for (int i = 1; i <= num2; i++)
		{
			TmpVector1.FromUeVector(TmpVector4);
			TmpVector2.FromUeVector(TmpVector5);
			double num4 = 0.0 - num + num3 * (double)i;
			TmpVector3.Set(Math.Cos(num4) * radius, Math.Sin(num4) * radius, 0.0);
			quat.RotateVector(TmpVector3, TmpVector4);
			TmpVector4.AdditionEqual(location);
			TmpVector5.FromUeVector(TmpVector4);
			TmpVector4.AdditionEqual(UpOffset);
			TmpVector5.AdditionEqual(DownOffset);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector4.ToUeVector(false), TmpVector5.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector1.ToUeVector(false), TmpVector4.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.GameInstance, TmpVector2.ToUeVector(false), TmpVector5.ToUeVector(false), color ?? collisionColor, duration.GetValueOrDefault(), 0f);
		}
	}

	public static void SpawnHitEffect(BulletInfo bulletInfo, EBulletHitEffect effectType, string reason)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!bulletInfo.EffectInfo.HandOver)
		{
			Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EBulletHitEffect, FName>((IReadOnlyDictionary<EBulletHitEffect, FName>)bulletInfo.EffectInfo.EffectData.EffectOnHit, effectType);
			if (valueOrNull.HasValue)
			{
				PlayBulletEffect((UObject)(object)bulletInfo.Actor, ((object)valueOrNull.Value/*cast due to constrained. prefix*/).ToString(), bulletInfo.ActorComponent.ActorTransform, bulletInfo, reason);
			}
		}
	}

	public static void BulletHitEffect(BulletInfo bulletInfo, FVectorDouble position)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EBulletHitEffect, FName>((IReadOnlyDictionary<EBulletHitEffect, FName>)bulletInfo.EffectInfo.EffectData.EffectOnHit, EBulletHitEffect.碰撞障碍物触发);
		if (valueOrNull.HasValue)
		{
			FVector val = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
			FTransformDouble transform = new FTransformDouble(ref Rotator.ZeroRotator, ref position, ref val);
			PlayBulletEffect((UObject)(object)bulletInfo.Actor, ((object)valueOrNull.Value/*cast due to constrained. prefix*/).ToString(), transform, bulletInfo, "[BulletStaticFunction.BulletHitEffect]");
		}
	}

	public static int PlayBulletEffect(UObject worldContextObject, string path, FTransformDouble transform, BulletInfo bulletInfo, string reason)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		EffectContext effectContext = null;
		BaseActorComponent? attackerActorComp = bulletInfo.AttackerActorComp;
		if (attackerActorComp != null && ((EntityComponent)attackerActorComp).Valid)
		{
			effectContext = ((bulletInfo.AttackerAudioComponent == null) ? new EffectContext() : new EffectAudioContext
			{
				FromPrimaryRole = (bulletInfo.AttackerAudioComponent.CurrentPriority == ERoleAudioPriorityType.PlayerControl)
			});
			effectContext.EntityId = ((bulletInfo.Attacker != null) ? new int?(((ObjectBase)bulletInfo.Attacker).Id) : ((int?)null));
			effectContext.SourceObject = (UObject?)(object)bulletInfo.AttackerActorComp.Owner;
			effectContext.DisablePostProcess = bulletInfo.EffectInfo.DisablePostProcess;
		}
		string text = null;
		BaseActorComponent component = bulletInfo.BulletInitParams.Owner.GetComponent<BaseActorComponent>();
		if (component != null)
		{
			text = component.GetReplaceEffect(path);
		}
		int num = EffectSystem.Instance.SpawnEffect(worldContextObject, new Nullable(transform), (!string.IsNullOrEmpty(text)) ? text : path, reason, effectContext, EEffectType.Fight);
		EffectSystem instance = EffectSystem.Instance;
		Entity? attacker = bulletInfo.Attacker;
		instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, num, ((attacker == null) ? ((float?)null) : attacker.GetComponent<PawnTimeScaleComponent>()?.GetTopForeverTimeScale(ESourceEffectGroup.LogicAndView)) ?? CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(num);
		BaseActorComponent? attackerActorComp2 = bulletInfo.AttackerActorComp;
		if (attackerActorComp2 != null && ((EntityComponent)attackerActorComp2).Valid)
		{
			AActor owner = bulletInfo.AttackerActorComp.Owner;
			int? num2 = ((bulletInfo.Attacker != null) ? new int?(((ObjectBase)bulletInfo.Attacker).Id) : ((int?)null));
			if (owner != null && num2.HasValue)
			{
				UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
				UKuroEnviInteractionComponent val = (UKuroEnviInteractionComponent)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
				if (val != null && ((UnrealObject)val).IsValid() && val.bUseSPModelShiftColor)
				{
					if (niagaraComponent.IsT2)
					{
						val.SetNiagaraCompShiftColor(niagaraComponent.AsT2);
					}
					else if (niagaraComponent.IsT1)
					{
						niagaraComponent.AsT1.SetEnviInteractionComp(val);
					}
				}
			}
		}
		return num;
	}

	public static void DestroyEffect(BulletInfo bulletInfo, bool resetTimeScale = true)
	{
		BulletEffectInfo effectInfo = bulletInfo.EffectInfo;
		if (effectInfo.HandOver || effectInfo.IsEffectDestroy)
		{
			return;
		}
		effectInfo.IsEffectDestroy = true;
		if (!EffectSystem.Instance.IsValid(effectInfo.Effect))
		{
			return;
		}
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(effectInfo.Effect);
		if (sureEffectActor != null && ((UnrealObject)sureEffectActor).IsValid())
		{
			sureEffectActor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
		if (effectInfo.IsFinishAuto)
		{
			if (resetTimeScale)
			{
				EffectSystem.Instance.SetTimeScale(effectInfo.Effect, 1f);
				Entity? attacker = bulletInfo.Attacker;
				float timeScale = ((attacker == null) ? ((float?)null) : attacker.GetComponent<PawnTimeScaleComponent>()?.GetTopForeverTimeScale(ESourceEffectGroup.LogicAndView)) ?? CharacterModel.Instance.InverseSelfCenteredTimeDilation;
				EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, effectInfo.Effect, timeScale);
			}
			EffectSystem.Instance.StopEffectById(effectInfo.Effect, "[BulletStaticFunction.DestroyEffect] IsFinishAuto=true", immediately: false);
		}
		else
		{
			EffectSystem.Instance.StopEffectById(effectInfo.Effect, "[BulletStaticFunction.DestroyEffect] IsFinishAuto=false", immediately: true);
		}
	}

	public static void SetBulletEffectTimeScale(BulletEffectInfo effectInfo, double newScale, bool ignoreGlobalTimeScale = false)
	{
		if (EffectSystem.Instance.IsValid(effectInfo.Effect))
		{
			EffectSystem.Instance.SetTimeScale(effectInfo.Effect, (float)newScale, ignoreGlobalTimeScale);
		}
	}

	public static void HandOverEffects(BulletInfo oldBulletInfo, BulletInfo newBulletInfo)
	{
		BulletEffectInfo effectInfo = oldBulletInfo.EffectInfo;
		BulletEffectInfo effectInfo2 = newBulletInfo.EffectInfo;
		DestroyEffect(newBulletInfo);
		effectInfo2.EffectData = effectInfo.EffectData;
		effectInfo2.Effect = effectInfo.Effect;
		effectInfo2.IsEffectDestroy = false;
		effectInfo.HandOver = true;
		effectInfo.Effect = 0;
	}

	public static void HandOverEffectsAfterInitTransform(BulletInfo bulletInfo)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		BulletEffectInfo effectInfo = bulletInfo.EffectInfo;
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(effectInfo.Effect);
		if (effectActor.IsValid())
		{
			effectActor.K2_AttachToActor(bulletInfo.Actor, new Nullable(FNameUtil.NONE), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: true);
		}
	}

	public static int GetNiagaraQualityLevel(double configValue)
	{
		int num = (int)Math.Min(GameSettingsManager.Instance.GetCurrentValue(EFunction.NIAGARAQUALITY).GetValueOrDefault(), configValue);
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			return (num > 0) ? 1 : 0;
		}
		return (num <= 0) ? 1 : 2;
	}

	public static void UpdateEffectQualityLevel(BulletInfo bulletInfo)
	{
		BulletEffectInfo effectInfo = bulletInfo.EffectInfo;
		if (EffectSystem.Instance.IsValid(effectInfo.Effect))
		{
			string valueOrDefault = bulletInfo.BulletDataMain.Render.EffectBulletParams.GetValueOrDefault(5);
			if (valueOrDefault != null && double.TryParse(valueOrDefault, out var result))
			{
				int niagaraQualityLevel = GetNiagaraQualityLevel(result);
				EffectSystem.Instance.SetEffectQualityLevel(effectInfo.Effect, niagaraQualityLevel);
			}
		}
	}

	static BulletStaticFunction()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
