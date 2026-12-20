using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class BulletActionUpdateEffect : BulletActionBase
{
	public BulletActionUpdateEffect(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		BulletEffectInfo effectInfo = BulletInfo.EffectInfo;
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		effectInfo.EffectData = bulletDataMain.Render;
		effectInfo.IsFinishAuto = effectInfo.EffectData.EffectStopInsteadDestroy;
		Dictionary<EBulletSpecificEffect, FName> specialEffect = effectInfo.EffectData.SpecialEffect;
		effectInfo.DisablePostProcess = !CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(BulletInfo.AttackerHandle);
		SpawnBulletEffectOnBegin();
		if (bulletDataMain.Base.Shape == EBulletShape.Ray)
		{
			float num = (effectInfo.EffectData.EffectBulletParams.TryGetValue(1, out string value) ? float.Parse(value) : 1f);
			effectInfo.EffectOriginSize = 1f / (float.IsNaN(num) ? 1f : num);
			if (specialEffect.TryGetValue(EBulletSpecificEffect.激光末端, out var value2) && value2 != FName.NAME_None)
			{
				effectInfo.EffectExtremity = BulletStaticFunction.PlayBulletEffect((UObject)(object)BulletInfo.Actor, ((object)value2/*cast due to constrained. prefix*/).ToString(), BulletInfo.ActorComponent.ActorTransform, BulletInfo, "[BulletActionUpdateEffect.OnExecute] 1");
				EffectSystem.Instance.SetEffectHidden(effectInfo.EffectExtremity, bHidden: true);
			}
			if (specialEffect.TryGetValue(EBulletSpecificEffect.激光阻碍, out value2) && value2 != FName.NAME_None)
			{
				AActor actor = BulletInfo.Actor;
				effectInfo.EffectBlock = BulletStaticFunction.PlayBulletEffect((UObject)(object)actor, ((object)value2/*cast due to constrained. prefix*/).ToString(), actor.D_GetTransform(), BulletInfo, "[BulletActionUpdateEffect.OnExecute] 2");
				EffectSystem.Instance.SetEffectHidden(effectInfo.EffectBlock, bHidden: true);
			}
		}
		else
		{
			IsFinish = true;
		}
	}

	private void SpawnBulletEffectOnBegin()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		BulletActorComponent actorComponent = BulletInfo.ActorComponent;
		if (actorComponent == null)
		{
			return;
		}
		if (BulletInfo.BulletDataMain.Render.HandOverParentEffect)
		{
			BulletStaticFunction.HandOverEffectsAfterInitTransform(BulletInfo);
			return;
		}
		BulletEffectInfo effectInfo = BulletInfo.EffectInfo;
		BulletDataRender effectData = effectInfo.EffectData;
		if (effectData.EffectBullet == FName.NAME_None)
		{
			return;
		}
		Rotator val = BulletPool.CreateRotator();
		if (BulletInfo.IsCollisionRelativeRotationModify)
		{
			MathUtils.Instance.ComposeRotator(BulletConstant.Instance.RotateToRight, BulletInfo.BulletDataMain.Base.Rotator, (object)val);
		}
		else
		{
			val.FromUeRotator(BulletConstant.Instance.RotateToRight);
		}
		FTransformDouble actorTransform = actorComponent.ActorTransform;
		FRotator val2 = UKismetMathLibrary.D_TransformRotation(ref actorTransform, val.ToUeRotator());
		FVectorDouble actorLocation = actorComponent.ActorLocation;
		FVectorDouble actorScale = actorComponent.ActorScale;
		FVector val3 = FVectorDouble.op_Implicit(ref actorScale);
		FTransformDouble transform = new FTransformDouble(ref val2, ref actorLocation, ref val3);
		BulletPool.RecycleRotator(val);
		effectInfo.Effect = BulletStaticFunction.PlayBulletEffect((UObject)(object)actorComponent.Owner, GetPlatformEffectPath(), transform, BulletInfo, "[BulletActionUpdateEffect.SpawnBulletEffectOnBegin]");
		if (!EffectSystem.Instance.IsValid(effectInfo.Effect))
		{
			return;
		}
		if (BulletInfo.BulletDataMain.Render.EffectBulletParams.TryGetValue(5, out string value))
		{
			int niagaraQualityLevel = BulletStaticFunction.GetNiagaraQualityLevel(int.Parse(value));
			EffectSystem.Instance.SetEffectQualityLevel(effectInfo.Effect, niagaraQualityLevel);
		}
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(effectInfo.Effect);
		if (effectActor.HasValue)
		{
			effectActor.K2_AttachToActor(actorComponent.Owner, new Nullable(FNameUtil.NONE), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: true);
			if (effectData.EffectBulletParams.TryGetValue(3, out string value2))
			{
				string[] array = value2.Split(',');
				int num = array.Length;
				float num2 = ((num > 1) ? float.Parse(array[1]) : 0f);
				float num3 = ((num > 2) ? float.Parse(array[2]) : 0f);
				float num4 = ((num > 0) ? float.Parse(array[0]) : 0f);
				Rotator val4 = BulletPool.CreateRotator();
				val4.Set(num2, num3, num4);
				effectActor.K2_SetActorRelativeRotation(val4.ToUeRotator(), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				BulletPool.RecycleRotator(val4);
			}
			if (effectData.EffectBulletParams.TryGetValue(2, out value2))
			{
				string[] array2 = value2.Split(',');
				int num5 = array2.Length;
				float num6 = ((num5 > 0) ? float.Parse(array2[0]) : 0f);
				float num7 = ((num5 > 1) ? float.Parse(array2[1]) : 0f);
				float num8 = ((num5 > 2) ? float.Parse(array2[2]) : 0f);
				Vector val5 = BulletPool.CreateVector();
				val5.Set((double)num6, (double)num7, (double)num8);
				effectActor.D_K2_SetActorRelativeLocation(val5.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				BulletPool.RecycleVector(val5);
			}
			Vector val6 = BulletPool.CreateVector(needReset: true);
			if (effectData.EffectBulletParams.TryGetValue(4, out value2))
			{
				string[] array3 = value2.Split(',');
				int num9 = array3.Length;
				float num10 = ((num9 > 1) ? float.Parse(array3[1]) : 0f);
				float num11 = ((num9 > 0) ? float.Parse(array3[0]) : 0f);
				float num12 = ((num9 > 2) ? float.Parse(array3[2]) : 0f);
				val6.Set((double)num10, (double)num11, (double)num12);
			}
			BulletAdditionInfo additionInfo = BulletInfo.AdditionInfo;
			if (additionInfo != null && additionInfo.Valid && !additionInfo.SizeScale.IsZero())
			{
				if (val6.IsZero())
				{
					val6.FromUeVector(additionInfo.SizeScale);
				}
				else
				{
					val6.MultiplyEqual(additionInfo.SizeScale);
				}
			}
			if (!val6.IsZero())
			{
				effectActor.D_SetActorScale3D(val6.ToUeVector(false));
			}
			BulletPool.RecycleVector(val6);
		}
		BaseActorComponent attackerActorComp = BulletInfo.AttackerActorComp;
		if (attackerActorComp != null && ((EntityComponent)attackerActorComp).Valid)
		{
			EffectCrossSectionPlane.SetupSpawnPlaneTowardsLauncher(effectInfo.Effect, (UObject)(object)actorComponent.Owner, attackerActorComp.ActorLocation);
		}
	}

	private string GetPlatformEffectPath()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		BulletDataRender effectData = BulletInfo.EffectInfo.EffectData;
		AActor owner = BulletInfo.ActorComponent.Owner;
		if (effectData.EffectBulletParams.TryGetValue(6, out string value) && !string.IsNullOrWhiteSpace(value) && !string.Equals(value.Trim(), "None", StringComparison.Ordinal) && owner != null && ((UnrealObject)owner).IsValid() && (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)owner) == 0)
		{
			return value.Trim();
		}
		return ((object)effectData.EffectBullet/*cast due to constrained. prefix*/).ToString();
	}

	protected override void OnTick(float delta)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		if (!BulletInfo.NeedDestroy)
		{
			BulletEffectInfo effectInfo = BulletInfo.EffectInfo;
			Vector val = BulletPool.CreateVector();
			val.X = 1.0;
			val.Y = BulletInfo.RayInfo.Length * (double)effectInfo.EffectOriginSize;
			val.Z = 1.0;
			EffectSystem.Instance.GetEffectActor(effectInfo.Effect).D_SetActorScale3D(val.ToUeVector(false));
			BulletPool.RecycleVector(val);
			EffectSystem.Instance.SetEffectHidden(effectInfo.EffectExtremity, BulletInfo.RayInfo.IsBlock);
			EffectSystem.Instance.SetEffectHidden(effectInfo.EffectBlock, !BulletInfo.RayInfo.IsBlock);
			if (BulletInfo.RayInfo.IsBlock)
			{
				EffectSystem.Instance.GetEffectActor(effectInfo.EffectBlock).D_K2_SetActorLocation(BulletInfo.RayInfo.EndPoint.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				EffectSystem.Instance.GetEffectActor(effectInfo.EffectBlock).K2_SetActorRotation(BulletInfo.ActorComponent.ActorRotation, bTeleportPhysics: false);
			}
			else
			{
				EffectSystem.Instance.GetEffectActor(effectInfo.EffectExtremity).D_K2_SetActorLocation(BulletInfo.RayInfo.EndPoint.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
				EffectSystem.Instance.GetEffectActor(effectInfo.EffectExtremity).K2_SetActorRotation(BulletInfo.ActorComponent.ActorRotation, bTeleportPhysics: false);
			}
		}
	}
}
