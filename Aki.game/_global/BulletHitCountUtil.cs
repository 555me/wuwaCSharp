using System.Collections.Generic;

public static class BulletHitCountUtil
{
	public static bool HitCountCondition(BulletInfo bulletInfo, Entity victimEntity)
	{
		if (bulletInfo.CountByParent && bulletInfo.ParentBulletInfo != null)
		{
			return HitCountCondition(bulletInfo.ParentBulletInfo, victimEntity);
		}
		_ = BulletConstant.Instance.OpenHitActorLog;
		Entity val = victimEntity;
		if (val == null)
		{
			return false;
		}
		val = val.GetComponent<CharacterFollowComponent>()?.GetAttributeHolderExceptVisionSummon() ?? val;
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		if (bulletDataMain.Base.VictimCount >= 0 && bulletInfo.EntityHitSet.Count >= bulletDataMain.Base.VictimCount && !bulletInfo.EntityHitSet.Contains(((ObjectBase)val).Id))
		{
			return false;
		}
		if (bulletDataMain.Base.HitCountMax >= 0 && bulletInfo.HitNumberAll >= bulletDataMain.Base.HitCountMax)
		{
			return false;
		}
		if (!bulletInfo.EntityHitCount.TryGetValue(((ObjectBase)val).Id, out var value))
		{
			bulletInfo.EntityHitCount[((ObjectBase)val).Id] = 1;
			bulletInfo.EntityHitSet.Add(((ObjectBase)val).Id);
			bulletInfo.HitNumberAll++;
			return true;
		}
		if (bulletDataMain.Base.HitCountPerVictim > 0 && value >= bulletDataMain.Base.HitCountPerVictim)
		{
			return false;
		}
		bulletInfo.EntityHitCount[((ObjectBase)val).Id] = value + 1;
		bulletInfo.EntityHitSet.Add(((ObjectBase)val).Id);
		bulletInfo.HitNumberAll++;
		return true;
	}

	public static void AddHitCount(BulletInfo bulletInfo, Entity victim)
	{
		if (bulletInfo.CountByParent && bulletInfo.ParentBulletInfo != null)
		{
			AddHitCount(bulletInfo.ParentBulletInfo, victim);
			return;
		}
		int valueOrDefault = bulletInfo.EntityHitCount.GetValueOrDefault(((ObjectBase)victim).Id, 0);
		bulletInfo.EntityHitCount[((ObjectBase)victim).Id] = valueOrDefault + 1;
		bulletInfo.EntityHitSet.Add(((ObjectBase)victim).Id);
		bulletInfo.HitNumberAll++;
	}

	public static bool CheckHitCountPerVictim(BulletInfo bulletInfo, Entity victim)
	{
		if (bulletInfo.CountByParent && bulletInfo.ParentBulletInfo != null)
		{
			return CheckHitCountPerVictim(bulletInfo.ParentBulletInfo, victim);
		}
		int count = bulletInfo.EntityHitSet.Count;
		_ = BulletConstant.Instance.OpenHitActorLog;
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		if (bulletDataMain.Base.VictimCount >= 0 && count >= bulletDataMain.Base.VictimCount && !bulletInfo.EntityHitSet.Contains(((ObjectBase)victim).Id))
		{
			return false;
		}
		int valueOrDefault = bulletInfo.EntityHitCount.GetValueOrDefault(((ObjectBase)victim).Id, 0);
		if (bulletDataMain.Base.HitCountPerVictim >= 0 && valueOrDefault >= bulletDataMain.Base.HitCountPerVictim)
		{
			return false;
		}
		if (bulletDataMain.Base.HitCountMax > 0 && bulletInfo.HitNumberAll >= bulletDataMain.Base.HitCountMax)
		{
			return false;
		}
		return true;
	}

	public static bool CheckHitCountTotal(BulletInfo bulletInfo)
	{
		if (bulletInfo.CountByParent && bulletInfo.ParentBulletInfo != null)
		{
			return CheckHitCountTotal(bulletInfo.ParentBulletInfo);
		}
		BulletDataMain bulletDataMain = bulletInfo.BulletDataMain;
		if (bulletDataMain.Logic.DestroyOnCountZero && bulletDataMain.Base.HitCountMax > 0)
		{
			return bulletInfo.HitNumberAll >= bulletDataMain.Base.HitCountMax;
		}
		return false;
	}

	public static int GetHitCountByVictim(BulletInfo bulletInfo, int victimId)
	{
		if (bulletInfo.CountByParent && bulletInfo.ParentBulletInfo != null)
		{
			return GetHitCountByVictim(bulletInfo.ParentBulletInfo, victimId);
		}
		return bulletInfo.EntityHitCount.GetValueOrDefault(victimId, 0);
	}
}
