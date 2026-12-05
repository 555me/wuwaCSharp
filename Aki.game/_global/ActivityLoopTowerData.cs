public class ActivityLoopTowerData : ActivityBaseData
{
	public override bool GetExDataRedPointShowState()
	{
		if (TowerModel.Instance.CurrentSeason == -1)
		{
			return false;
		}
		if (TowerModel.Instance.GetLoopTowerIsClickSeason() >= TowerModel.Instance.CurrentSeason && !TowerModel.Instance.CanGetRewardByDifficulties(3))
		{
			return !TowerModel.Instance.GetLoopTowerIsClickShop();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (TowerModel.Instance.CurrentSeason == TowerModel.Instance.DataSeason)
		{
			return TowerModel.Instance.IsRewardAllFinished(3);
		}
		return false;
	}
}
