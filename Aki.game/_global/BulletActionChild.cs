using System;
using System.Collections.Generic;

public class BulletActionChild : BulletActionBase
{
	public BulletChildInfo? ChildInfo;

	private BulletDataChild[]? ChildBulletData;

	public BulletActionChild(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		ChildInfo = new BulletChildInfo();
		BulletInfo.ChildInfo = ChildInfo;
		ChildInfo.HaveSummonedBulletNumber = new List<int>();
		ChildBulletData = BulletInfo.BulletDataMain.Children;
		int num = ChildBulletData.Length;
		for (int i = 0; i < num; i++)
		{
			ChildInfo.HaveSummonedBulletNumber.Add(0);
		}
		SetSpecialChildrenBullet();
	}

	public override void Clear()
	{
		base.Clear();
		ChildInfo = null;
		ChildBulletData = null;
	}

	private void SetSpecialChildrenBullet()
	{
		BulletDataChild[] childBulletData = ChildBulletData;
		for (int i = 0; i < childBulletData.Length; i++)
		{
			if (childBulletData[i].Condition == EBulletChildrenType.OnHitObstacle)
			{
				ChildInfo.HaveSpecialChildrenBullet = true;
				break;
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (!BulletInfo.NeedDestroy)
		{
			UpdateSummonChildBullet();
		}
	}

	private void UpdateSummonChildBullet()
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		int num = ChildBulletData.Length;
		for (int i = 0; i < num; i++)
		{
			BulletDataChild bulletDataChild = ChildBulletData[i];
			int index = i;
			if ((float)bulletDataChild.RowName <= 0.0001f || bulletDataChild.Condition != EBulletChildrenType.Normal || (bulletDataChild.Num > 0 && ChildInfo.HaveSummonedBulletNumber[index] >= bulletDataChild.Num))
			{
				continue;
			}
			if (bulletDataChild.Delay < 0f)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "子弹Delay为负数！", new ReadOnlySpan<(string, object)>(("Bullet", (object)BulletInfo.BulletRowName)));
			}
			if (BulletInfo.LiveTime < bulletDataChild.Delay * (float)TimeUtil.Instance.InverseMillisecond + (float)ChildInfo.HaveSummonedBulletNumber[index] * bulletDataChild.Interval * (float)TimeUtil.Instance.InverseMillisecond)
			{
				continue;
			}
			ChildInfo.HaveSummonedBulletNumber[index]++;
			HashSet<string> parentIds = BulletUtil.CollectParentsId(BulletInfo);
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget(BulletInfo.Attacker, bulletDataChild.RowName.ToString(), BulletInfo.ActorComponent.ActorTransform, new BulletController.BulletCreateParams
			{
				SkillId = BulletInfo.BulletInitParams.SkillId,
				SkillContextId = BulletInfo.BulletInitParams.SkillContextId,
				ParentTargetId = ((ObjectBase)(BulletInfo.Target?)).Id,
				ParentId = ((ObjectBase)BulletInfo.Entity).Id,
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
