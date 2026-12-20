using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Module.CombatMessage;
using UnrealEngine;

public class BulletActionInitBullet : BulletActionBase
{
	private const string BULLET_TAG_PREFIX = "子弹.";

	public BulletActionInitBullet(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = BulletInfo;
		BulletInitParams bulletInitParams = bulletInfo.BulletInitParams;
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		bulletInfo.GenerateTime = (float)Time.Instance.WorldTime;
		long? num = (bulletInitParams.FromRemote ? bulletInitParams.ContextId : new long?(CombatMessageModel.Instance.GenMessageId()));
		bulletInfo.PreContextId = (bulletInitParams.FromRemote ? new long?(0L) : bulletInitParams.ContextId);
		bulletInfo.ContextId = num;
		CombatMessageModel.Instance.OnBulletAdded(bulletInitParams.SkillContextId, num, bulletInfo.BulletRowName);
		int targetId = bulletInitParams.TargetId;
		bulletInfo.SetTargetById(targetId);
		CreatureDataComponent attackerCreatureDataComp = bulletInfo.AttackerCreatureDataComp;
		if (attackerCreatureDataComp == null)
		{
			BulletController.Instance.DestroyBullet(bulletInfo.BulletEntityId, summonChild: false);
			return;
		}
		if ((int)attackerCreatureDataComp.GetEntityType() != 0)
		{
			bulletInfo.AttackerCamp = attackerCreatureDataComp.GetEntityCamp();
		}
		else
		{
			bulletInfo.AttackerCamp = ECamp.Player;
		}
		bulletInfo.IsAutonomousProxy = bulletInfo.AttackerActorComp.IsAutonomousProxy;
		bulletInfo.AttackerPlayerId = attackerCreatureDataComp.GetPlayerId();
		bulletInfo.SkillLevel = bulletInfo.AttackerSkillComp?.GetSkillLevelBySkillInfoId(bulletInitParams.SkillId) ?? 0;
		BulletDataMove move = bulletDataMain.Move;
		if (move.UpDownAngleLimit > 0f)
		{
			Nullable targetLocation = BulletUtil.GetTargetLocation(bulletInfo.TargetActorComp, FNameUtil.GetDynamicFName(move.InitVelocityDirParam) ?? FName.NAME_None, bulletInfo);
			if (targetLocation.HasValue)
			{
				Vector val = BulletPool.CreateVector();
				FVectorDouble value = targetLocation.Value;
				val.FromUeVector(ref value);
				BaseActorComponent attackerActorComp = bulletInfo.AttackerActorComp;
				Vector val2 = BulletPool.CreateVector();
				val2.FromUeVector(attackerActorComp.ActorLocationProxy);
				val2.SubtractionEqual(val);
				double num2 = val2.Size();
				if (num2 > 0.0)
				{
					bool flag = false;
					CharacterMoveComponent? attackerMoveComp = bulletInfo.AttackerMoveComp;
					if (attackerMoveComp == null || attackerMoveComp.IsStandardGravity)
					{
						double z = val2.Z;
						z = ((z > 0.0) ? z : (z * -1.0));
						if ((double)move.UpDownAngleLimit < MathUtils.Instance.ClampedAsin(z / num2) * 57.295780181884766)
						{
							flag = true;
						}
					}
					else
					{
						double num3 = val2.DotProduct(bulletInfo.AttackerMoveComp?.GravityUp ?? Vector.UpVectorProxy);
						if ((double)move.UpDownAngleLimit < MathUtils.Instance.ClampedAsin(num3 / num2) * 57.295780181884766)
						{
							flag = true;
						}
					}
					if (flag)
					{
						bulletInfo.SetTargetById(0);
					}
				}
				BulletPool.RecycleVector(val2);
				BulletPool.RecycleVector(val);
			}
		}
		int tagId = bulletDataMain.Base.TagId;
		if (tagId > 0)
		{
			bulletInfo.AddTagId(tagId);
		}
		int[] presentTagIds = bulletDataMain.Logic.PresentTagIds;
		int[] array = presentTagIds;
		foreach (int tagId2 in array)
		{
			bulletInfo.AddTagId(tagId2);
		}
		if (GlobalData.IsPlayInEditor)
		{
			if (tagId > 0)
			{
				CheckBulletTag(tagId, bulletInitParams.BulletRowName, "子弹的'基础设置.子弹标签'中的值必须是以[子弹.]开头的");
			}
			array = presentTagIds;
			foreach (int num4 in array)
			{
				if (num4 > 0)
				{
					CheckBulletTag(num4, bulletInitParams.BulletRowName, "子弹的'逻辑设置.预设.预设标签'中的值必须是以[子弹.]开头的");
				}
			}
		}
		EBulletShape shape = bulletDataMain.Base.Shape;
		Vector size = bulletInfo.Size;
		Vector size2 = bulletInitParams.Size;
		if (size2 != null)
		{
			if (shape == EBulletShape.Cylinder)
			{
				size.Set(size2.X, 0.0, size2.Z);
			}
			else
			{
				size.FromUeVector(size2);
			}
		}
		else
		{
			size.FromUeVector(bulletDataMain.Base.Size);
		}
		bulletInfo.Duration = bulletDataMain.Base.Duration;
		BulletAdditionInfo additionInfo = bulletInfo.AdditionInfo;
		if (additionInfo != null && additionInfo.Valid)
		{
			Vector sizeScale = additionInfo.SizeScale;
			if (!sizeScale.IsZero())
			{
				size.MultiplyEqual(sizeScale);
			}
			bulletInfo.Duration += additionInfo.DurationAddition;
		}
		bulletInfo.BaseSize.FromUeVector(size);
		if (bulletDataMain.Children.Length != 0)
		{
			BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.Child);
		}
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.InitHit);
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.InitMove);
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.InitCollision);
		if (bulletDataMain.Summon.EntityId > 0)
		{
			BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.SummonEntity);
		}
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.InitRender);
		if (bulletDataMain.Logic.DestroyOnFrozen)
		{
			Entity? attacker = bulletInfo.Attacker;
			if (((attacker != null) ? attacker.GetComponent<BaseFrozenComponent>() : null) != null)
			{
				BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.UpdateAttackerFrozen);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("BulletId", bulletInitParams.BulletRowName);
				buffer[1] = ("AttackerId", bulletInfo.AttackerId);
				instance.Error((ELogModule)74, (ELogAuthor)17, "子弹勾选了'冰冻时销毁'，但攻击者没有冰冻组件", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (NeedDestroyOnReachDest(bulletDataMain))
		{
			BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.DestroyOnReachDest);
		}
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.UpdateEffect);
		if (bulletDataMain.Interact.IsSceneInteract)
		{
			BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.SceneInteract);
		}
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.UpdateLiveTime);
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.TimeScale);
		BulletController.Instance.AddSimpleAction(bulletInfo, EBulletAction.AfterInit);
	}

	private static bool NeedDestroyOnReachDest(BulletDataMain data)
	{
		BulletDataMove move = data.Move;
		if (move.Trajectory == EMoveTrajectory.角度限制抛物线子弹 || move.Trajectory == EMoveTrajectory.时间限制抛物线子弹)
		{
			return false;
		}
		if (!move.DestroyOnReachDest)
		{
			return move.TrackTarget == EBulletTarget.外部传入坐标;
		}
		return true;
	}

	private void CheckBulletTag(int tagId, string bulletConfigId, string msg)
	{
		string nameByTagId = GameplayTagUtils.GetNameByTagId(tagId);
		if (nameByTagId == null || !nameByTagId.StartsWith("子弹."))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BulletId", bulletConfigId);
			buffer[1] = ("Tag", nameByTagId);
			instance.Error((ELogModule)74, (ELogAuthor)17, msg, (ReadOnlySpan<(string, object)>)buffer);
		}
	}
}
