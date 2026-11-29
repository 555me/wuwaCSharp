using System;
using System.Collections.Generic;
using UnrealEngine;

public class BulletActionSummonBullet : BulletActionBase
{
	public BulletChildInfo? ChildInfo;

	private BulletDataChild[]? ChildBulletData;

	public BulletActionSummonBullet(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		ChildInfo = BulletInfo.ChildInfo;
		if (ChildInfo != null)
		{
			ChildBulletData = BulletInfo.BulletDataMain.Children;
			BulletActionInfoSummonBullet bulletActionInfoSummonBullet = (BulletActionInfoSummonBullet)ActionInfo;
			if (bulletActionInfoSummonBullet.IsStayInCharacter)
			{
				SummonBulletOnCharacterStayBullet(bulletActionInfoSummonBullet);
			}
			else
			{
				SummonBulletOnHit(bulletActionInfoSummonBullet);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		ChildInfo = null;
		ChildBulletData = null;
	}

	private void SummonBulletOnHit(BulletActionInfoSummonBullet actionInfo)
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		BulletDataChild[] childBulletData = ChildBulletData;
		int num = childBulletData.Length;
		Nullable val = null;
		for (int i = 0; i < num; i++)
		{
			if (childBulletData[i].Condition != actionInfo.ChildrenType)
			{
				continue;
			}
			BulletDataChild bulletDataChild = childBulletData[i];
			if ((bulletDataChild.Num > 0 && ChildInfo.HaveSummonedBulletNumber[i] >= bulletDataChild.Num) || bulletDataChild.RowName == 0L)
			{
				continue;
			}
			if (!val.HasValue && actionInfo.ParentImpactPoint != null && actionInfo.ParentLastPosition != null)
			{
				Vector val2 = BulletPool.CreateVector();
				Vector val3 = BulletPool.CreateVector();
				val2.FromUeVector(actionInfo.ParentImpactPoint);
				val2.SubtractionEqual(actionInfo.ParentLastPosition);
				val3.FromUeVector(BulletInfo.MoveInfo.BulletSpeedDir);
				val3.Normalize(9.99999993922529E-09);
				double num2 = val2.DotProduct(val3);
				val3.Multiply(num2, val2);
				actionInfo.ParentLastPosition.Addition(val2, val3);
				FTransformDouble actorTransform = BulletInfo.ActorComponent.ActorTransform;
				ref FQuat rotation = ref actorTransform.Rotation;
				FVectorDouble val4 = val3.ToUeVector(false);
				val = new FTransformDouble(ref rotation, ref val4, ref actorTransform.Scale3D);
				BulletPool.RecycleVector(val3);
				BulletPool.RecycleVector(val2);
			}
			ChildInfo.HaveSummonedBulletNumber[i]++;
			HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(BulletInfo.Attacker, bulletDataChild.RowName.ToString(), val ?? BulletInfo.ActorComponent.ActorTransform, new BulletController.BulletCreateParams
			{
				SkillId = BulletInfo.BulletInitParams.SkillId,
				SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
				ParentVictimId = ((ObjectBase)(actionInfo.Victim?)).Id,
				ParentTargetId = ((ObjectBase)(BulletInfo.Target?)).Id,
				ParentId = ((ObjectBase)BulletInfo.Entity).Id,
				CreateOnAuthority = actionInfo.CreateOnAuthority,
				BattleContext = BulletInfo.BulletInitParams.BattleContext,
				ParentIds = parentIds
			}, BulletInfo.ContextId);
			if (bulletEntity == null)
			{
				if (bulletDataChild.BreakOnFail)
				{
					break;
				}
			}
			else
			{
				BulletUtil.ProcessHandOverEffectToSon(BulletInfo, (Entity?)(object)bulletEntity);
			}
		}
	}

	private void SummonBulletOnCharacterStayBullet(BulletActionInfoSummonBullet actionInfo)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		int num = ChildBulletData.Length;
		for (int i = 0; i < num; i++)
		{
			BulletDataChild bulletDataChild = ChildBulletData[i];
			int index = i;
			if (bulletDataChild.Condition != EBulletChildrenType.OnHitVictim || (bulletDataChild.Num > 0 && ChildInfo.HaveSummonedBulletNumber[index] >= bulletDataChild.Num) || BulletInfo.LiveTime < (float)ChildInfo.HaveSummonedBulletNumber[index] * bulletDataChild.Interval * (float)TimeUtil.Instance.InverseMillisecond)
			{
				continue;
			}
			ChildInfo.HaveSummonedBulletNumber[index]++;
			HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(BulletInfo.Attacker, bulletDataChild.RowName.ToString(), BulletInfo.ActorComponent.ActorTransform, new BulletController.BulletCreateParams
			{
				SkillId = BulletInfo.BulletInitParams.SkillId,
				SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
				ParentVictimId = ((ObjectBase)(actionInfo.Victim?)).Id,
				ParentTargetId = ((ObjectBase)(BulletInfo.Target?)).Id,
				ParentId = ((ObjectBase)BulletInfo.Entity).Id,
				CreateOnAuthority = actionInfo.CreateOnAuthority,
				BattleContext = BulletInfo.BulletInitParams.BattleContext,
				ParentIds = parentIds
			}, BulletInfo.ContextId);
			if (bulletEntity == null)
			{
				if (bulletDataChild.BreakOnFail)
				{
					break;
				}
			}
			else
			{
				BulletUtil.ProcessHandOverEffectToSon(BulletInfo, (Entity?)(object)bulletEntity);
			}
		}
	}
}
