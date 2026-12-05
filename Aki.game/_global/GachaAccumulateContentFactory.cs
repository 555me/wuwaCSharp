public static class GachaAccumulateContentFactory
{
	public static GachaAccumulateBonusContentBase CreateBonusContent(int accumulateId)
	{
		EGachaAccumulateShowType showType = GachaAccumulateConfig.Instance.GetShowType(accumulateId);
		if (showType != EGachaAccumulateShowType.Default && showType == EGachaAccumulateShowType.Stage)
		{
			return new GachaAccumulateBonusViewContentStage();
		}
		return new GachaAccumulateBonusViewContent();
	}

	public static GachaAccumulateTipsContentBase CreateTipsContent(int accumulateId)
	{
		EGachaAccumulateShowType showType = GachaAccumulateConfig.Instance.GetShowType(accumulateId);
		if (showType != EGachaAccumulateShowType.Default && showType == EGachaAccumulateShowType.Stage)
		{
			return new GachaAccumulateTipsItemContentStage();
		}
		return new GachaAccumulateTipsItemContent();
	}
}
