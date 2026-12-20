using System;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;

public class BulletActionAfterInit : BulletActionBase
{
	public BulletActionAfterInit(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletDataMain? bulletDataMain = bulletInfo.BulletDataMain;
		Entity attacker = bulletInfo.Attacker;
		FGameplayTag sendGameplayEventTagToAttackerOnStart = bulletDataMain.Execution.SendGameplayEventTagToAttackerOnStart;
		if (!sendGameplayEventTagToAttackerOnStart.TagName.IsNone())
		{
			AActor val = bulletInfo.AttackerActorComp?.Owner;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				FGameplayEventData val2 = new FGameplayEventData();
				val2.OptionalObject = (UObject)(object)bulletInfo.Actor;
				UAbilitySystemBlueprintLibrary.SendGameplayEventToActor(val, sendGameplayEventTagToAttackerOnStart, val2);
			}
		}
		bulletInfo.IsInit = true;
		if (!bulletInfo.BulletInitParams.FromRemote)
		{
			ActiveBulletHandle val3 = ActiveBulletHandle.Create();
			val3.HandleId = bulletInfo.BulletEntityId;
			val3.PlayerId = CreatureModel.Instance.GetPlayerId();
			BulletModel.Instance.RegisterBullet(val3, bulletInfo.BulletEntityId);
			bool flag = bulletInfo.BulletInitParams.SyncType != EBulletSyncType.SyncCreate;
			long? creatureDataId = GetCreatureDataId(bulletInfo.TargetId);
			Vector actorLocation = bulletInfo.GetActorLocation();
			Rotator beginSpeedRotator = bulletInfo.MoveInfo.BeginSpeedRotator;
			CreateBulletPush val4 = new CreateBulletPush();
			val4.Handle = val3;
			val4.BulletId = MathUtils.Instance.NumberToLong(long.Parse(bulletInfo.BulletRowName));
			val4.SkillId = bulletInfo.BulletInitParams.SkillId;
			val4.Location = actorLocation.ToProtocolVector();
			val4.Rotation = beginSpeedRotator.ToProtocolRotator();
			val4.ParentHandle = BulletModel.Instance.GetBulletHandleById(bulletInfo.BulletInitParams.ParentId);
			long? creatureDataId2 = GetCreatureDataId(bulletInfo.BulletInitParams.BaseTransformId);
			if (creatureDataId2.HasValue)
			{
				val4.SpawnEntityId = MathUtils.Instance.NumberToLong(creatureDataId2.Value);
			}
			long? creatureDataId3 = GetCreatureDataId(bulletInfo.BulletInitParams.BaseVelocityId);
			if (creatureDataId3.HasValue)
			{
				val4.SpawnVelocityEntityId = MathUtils.Instance.NumberToLong(creatureDataId3.Value);
			}
			if (creatureDataId.HasValue)
			{
				val4.TargetId = MathUtils.Instance.NumberToLong(creatureDataId.Value);
			}
			val4.IsLocal = flag;
			val4.RandomInitPosOffset = bulletInfo.RandomPosOffset.ToProtocolVector();
			val4.RandomInitSpeed = bulletInfo.RandomInitSpeedOffset.ToProtocolVector();
			CompressData(val4);
			bulletInfo.ContextIdSubmitted = true;
			CombatNet.Instance.Send((EPushMessageId)23793, attacker, (IMessage)(object)val4, bulletInfo.PreContextId, bulletInfo.ContextId);
			if (BulletConstant.Instance.OpenCreateLog)
			{
				if (!flag)
				{
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("skillId", bulletInfo.BulletInitParams.SkillId);
					buffer[1] = ("Location", actorLocation);
					buffer[2] = ("Rotation", beginSpeedRotator);
					buffer[3] = ("TargetId", creatureDataId);
					BulletLog.Debug(gasDebug: true, (ELogAuthor)21, attacker, "创建同步子弹", bulletInfo, buffer);
				}
				else
				{
					BulletLog.Debug(true, (ELogAuthor)21, attacker, "创建本地子弹", bulletInfo, default(ReadOnlySpan<(string, object)>));
				}
			}
		}
		else
		{
			bulletInfo.ContextIdSubmitted = true;
			if (BulletConstant.Instance.OpenCreateLog)
			{
				BulletLog.Debug(true, (ELogAuthor)21, attacker, "创建被同步子弹", bulletInfo, default(ReadOnlySpan<(string, object)>));
			}
		}
		bulletInfo.ActionLogicComponent.OnAfterInit();
	}

	private static long? GetCreatureDataId(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId)?.GetCreatureDataId();
	}

	private void CompressData(CreateBulletPush data)
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			data.Location = null;
			data.Rotation = null;
			data.ParentHandle = null;
			data.SpawnVelocityEntityId = 0L;
			data.RandomInitPosOffset = null;
			data.RandomInitSpeed = null;
		}
	}
}
