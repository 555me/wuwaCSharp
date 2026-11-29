using CSharpScript.Game.Module.PhoneMessage.View;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleViewProxy
{
	public BattleHeadStatePanel? HeadStatePanel;

	public BattleView? BattleView;

	public void RegisterBattleView(BattleView battleView)
	{
		BattleView = battleView;
	}

	public UUIItem? GetTopPanelPhoneMsgButtonItem()
	{
		return BattleView.GetTopPanelPhoneMsgButtonItem();
	}

	public IPhoneMessageButtonImplement? GetTopPanelPhoneMsgButton()
	{
		return BattleView.GetTopPanelPhoneMsgButton();
	}
}
