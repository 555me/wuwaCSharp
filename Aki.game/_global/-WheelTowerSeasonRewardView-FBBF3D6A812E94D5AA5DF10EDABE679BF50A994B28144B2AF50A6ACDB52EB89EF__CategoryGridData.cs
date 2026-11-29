internal class _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__CategoryGridData : MultiTemplateGridDataBase<ETaskCategory, WheelTowerSeasonTaskCategoryItem>
{
	public _003CWheelTowerSeasonRewardView_003EFBBF3D6A812E94D5AA5DF10EDABE679BF50A994B28144B2AF50A6ACDB52EB89EF__CategoryGridData(ETaskCategory data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override WheelTowerSeasonTaskCategoryItem CreateProxy()
	{
		return new WheelTowerSeasonTaskCategoryItem();
	}
}
