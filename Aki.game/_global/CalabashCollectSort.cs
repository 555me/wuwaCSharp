using Aki.Config;

public class CalabashCollectSort : CommonSort<ECalabashCollectWayType>
{
	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is CalabashDevelopRewardData calabashDevelopRewardData))
		{
			return 0;
		}
		if (!(b is CalabashDevelopRewardData calabashDevelopRewardData2))
		{
			return 0;
		}
		CalabashDevelopReward developRewardData = calabashDevelopRewardData.DevelopRewardData;
		int monsterId = developRewardData.MonsterId;
		int monsterRarity = PhantomBattleModel.Instance.GetMonsterRarity(monsterId);
		developRewardData = calabashDevelopRewardData2.DevelopRewardData;
		int monsterId2 = developRewardData.MonsterId;
		int monsterRarity2 = PhantomBattleModel.Instance.GetMonsterRarity(monsterId2);
		if (monsterRarity != monsterRarity2)
		{
			return (monsterRarity - monsterRarity2) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortSortId(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is CalabashDevelopRewardData calabashDevelopRewardData))
		{
			return 0;
		}
		if (!(b is CalabashDevelopRewardData calabashDevelopRewardData2))
		{
			return 0;
		}
		CalabashDevelopReward developRewardData = calabashDevelopRewardData.DevelopRewardData;
		int sortId = developRewardData.SortId;
		developRewardData = calabashDevelopRewardData2.DevelopRewardData;
		int sortId2 = developRewardData.SortId;
		if (sortId != sortId2)
		{
			return (sortId - sortId2) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMonsterId(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is CalabashDevelopRewardData calabashDevelopRewardData))
		{
			return 0;
		}
		if (!(b is CalabashDevelopRewardData calabashDevelopRewardData2))
		{
			return 0;
		}
		CalabashDevelopReward developRewardData = calabashDevelopRewardData.DevelopRewardData;
		int monsterId = developRewardData.MonsterId;
		developRewardData = calabashDevelopRewardData2.DevelopRewardData;
		int monsterId2 = developRewardData.MonsterId;
		if (monsterId != monsterId2)
		{
			return (monsterId - monsterId2) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortExperience(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is CalabashDevelopRewardData calabashDevelopRewardData))
		{
			return 0;
		}
		if (!(b is CalabashDevelopRewardData calabashDevelopRewardData2))
		{
			return 0;
		}
		CalabashDevelopReward developRewardData = calabashDevelopRewardData.DevelopRewardData;
		int monsterId = developRewardData.MonsterId;
		developRewardData = calabashDevelopRewardData2.DevelopRewardData;
		int monsterId2 = developRewardData.MonsterId;
		int calabashDevelopRewardExpByMonsterId = CalabashModel.Instance.GetCalabashDevelopRewardExpByMonsterId(monsterId);
		int calabashDevelopRewardExpByMonsterId2 = CalabashModel.Instance.GetCalabashDevelopRewardExpByMonsterId(monsterId2);
		if (calabashDevelopRewardExpByMonsterId != calabashDevelopRewardExpByMonsterId2)
		{
			return (calabashDevelopRewardExpByMonsterId - calabashDevelopRewardExpByMonsterId2) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortSkin(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is CalabashDevelopRewardData calabashDevelopRewardData))
		{
			return 0;
		}
		if (!(b is CalabashDevelopRewardData calabashDevelopRewardData2))
		{
			return 0;
		}
		CalabashDevelopReward developRewardData = calabashDevelopRewardData.DevelopRewardData;
		int monsterId = developRewardData.MonsterId;
		developRewardData = calabashDevelopRewardData2.DevelopRewardData;
		int monsterId2 = developRewardData.MonsterId;
		int num = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(monsterId)?.Length ?? 0;
		int num2 = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(monsterId2)?.Length ?? 0;
		if (num != num2)
		{
			return (num - num2) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(ECalabashCollectWayType.Quality, SortQuality);
		SortMap.Add(ECalabashCollectWayType.SortId, SortSortId);
		SortMap.Add(ECalabashCollectWayType.MonsterId, SortMonsterId);
		SortMap.Add(ECalabashCollectWayType.Experience, SortExperience);
		SortMap.Add(ECalabashCollectWayType.Skin, SortSkin);
	}
}
