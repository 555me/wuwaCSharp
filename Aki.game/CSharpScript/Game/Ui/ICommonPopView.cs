using UnrealEngine;

namespace CSharpScript.Game.Ui;

public interface ICommonPopView
{
	UUIItem GetAttachParent();

	void OnSetCloseBtnInteractive(bool state);

	void OnSetHelpButtonActive(bool state);

	void OnSetTitleByTextIdAndArg(string textId, params object[] args);

	void OnSetBackBtnShowState(bool state);

	void OnRefreshCost(CommonCurrencyItem[] commonCurrencyItemList);
}
