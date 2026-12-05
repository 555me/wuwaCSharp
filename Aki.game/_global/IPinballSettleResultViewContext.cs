using System.Collections.Generic;

public interface IPinballSettleResultViewContext
{
	void ShowStarLayout(bool[] starInfo);

	bool GetNeedAdjustFormation();

	void ShowRewards(List<TItem> rewardList);

	void ShowRewardsGot();

	void ShowProgressRewardList(int score, int[] scoreLevel, int[] scoreLevelDropId);

	void ShowSuccessTips(string successTitle);

	void BindRestartButton();

	void BindNextButton();

	void BindBackButton();

	IPinballSettleResultViewParam GetOpenParam();
}
