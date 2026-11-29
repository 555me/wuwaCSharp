using Aki.Protocol;
using Aki.Protocol.Summon;

public class BulletActionSummonEntity : BulletActionBase
{
	public BulletActionSummonEntity(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		Entity attacker = BulletInfo.Attacker;
		CreatureDataComponent attackerCreatureDataComp = BulletInfo.AttackerCreatureDataComp;
		int num = 0;
		EEntityType entityType = attackerCreatureDataComp.GetEntityType();
		if (GameModeModel.Instance.IsMulti)
		{
			if (((int)entityType == 0 || (int)entityType == 7) && !BulletInfo.AttackerActorComp.IsAutonomousProxy)
			{
				return;
			}
			if ((int)entityType == 2)
			{
				num = attackerCreatureDataComp.GetSummonsVersion();
				if (num == 0)
				{
					if (attackerCreatureDataComp.ComponentDataMap.TryGetValue("SummonsComponentPb", out EntityComponentPb value))
					{
						SummonsComponentPb summonsComponentPb = value.SummonsComponentPb;
						num = ((summonsComponentPb == null) ? 1 : summonsComponentPb.Version);
					}
					else
					{
						num = 1;
					}
				}
			}
		}
		BulletInfo.SummonAttackerId = ((ObjectBase)attacker).Id;
		_ = BulletConstant.Instance.OpenCreateLog;
		long? num2 = CreatureController.Instance.SummonRequest(BulletInfo.BulletInitParams.SkillId, isVisible: true, BulletInfo.ActorComponent.ActorTransform, BulletInfo.SummonAttackerId, BulletInfo.BulletDataMain.Summon.EntityId, num);
		if (num2.HasValue)
		{
			BulletInfo.SummonServerEntityId = num2.Value;
			BulletModel.Instance.SummonerSummon(((ObjectBase)attacker).Id, num2.Value);
		}
		if (num > 0)
		{
			attackerCreatureDataComp.SetSummonsVersion(num + 1);
		}
	}
}
