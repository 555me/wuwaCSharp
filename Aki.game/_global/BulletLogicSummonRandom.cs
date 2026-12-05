using UnrealEngine;

public class BulletLogicSummonRandom : BulletLogicController<LogicDataSummonRandom, object>
{
	public BulletLogicSummonRandom(LogicDataSummonRandom logicController, Entity bullet)
		: base(logicController, bullet)
	{
	}

	public override void BulletLogicAction(object? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		BulletInfo bulletInfo = Bullet.GetBulletInfo();
		Entity attacker = bulletInfo.Attacker;
		FRotator val = bulletInfo.GetActorRotation().ToUeRotator();
		FVectorDouble val2 = bulletInfo.GetActorLocation().ToUeVector(false);
		FTransformDouble transform = new FTransformDouble(ref val, ref val2, ref FVector.OneVector);
		CreatureController.Instance.SummonRandomRequest(((ObjectBase)attacker).Id, LogicController.SummonIndex, transform, LogicController.SkillId, LogicController.IsVisible);
	}

	public override void OnBulletDestroy()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (LogicController.DestroySummonOnDestroy)
		{
			Entity attacker = Bullet.GetBulletInfo().Attacker;
			long summonRandomEntityId = attacker.GetComponent<CreatureDataComponent>().GetSummonRandomEntityId(LogicController.SummonIndex);
			if (summonRandomEntityId != 0L)
			{
				CreatureController.Instance.RemoveSummonEntityByServerIdRequest(LogicController.SkillId, ((ObjectBase)attacker).Id, (int)summonRandomEntityId);
			}
		}
	}
}
