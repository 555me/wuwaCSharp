using System;

internal class _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__TaskGridData : MultiTemplateGridDataBase<ActivityTaskData, WheelTowerSeasonTaskItem>
{
	private readonly Action OnClickToGet;

	public _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__TaskGridData(ActivityTaskData data, Action onClickToGet)
	{
		Data = data;
		OnClickToGet = onClickToGet;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override WheelTowerSeasonTaskItem CreateProxy()
	{
		return new WheelTowerSeasonTaskItem
		{
			OnClickToGet = OnClickToGet
		};
	}
}
