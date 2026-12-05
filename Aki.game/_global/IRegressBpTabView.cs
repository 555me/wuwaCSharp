using UnrealEngine;

public interface IRegressBpTabView
{
	void RefreshView(bool playAnim = false);

	void RefreshBtnClaimVisible(UUIItem uiItem);

	void OnClickBtnClaimAll();
}
