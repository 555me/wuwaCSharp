using System;

public interface IPinballSettleResultStrategy
{
	IPinballSettleResultViewContext Context { get; set; }

	void RefreshStarLayout();

	void RefreshRewards();

	void RefreshButtons();

	void RefreshProgressRewards();

	void RefreshUnlockTips();

	void RefreshFailTips();

	void RefreshDialog();

	void RefreshTitle();

	void OnClickBtnRestart(Action callback);

	void OnClickBtnNext(Action callback);

	void OnClickBtnBack(Action callback);

	bool GetIsNeedRewardView();

	bool GetIsNeedProgressRewardView();

	bool GetIsNeedFailTipsView();

	bool GetIsNeedUnlockTipsView();

	bool GetIsNeedDialogView();
}
