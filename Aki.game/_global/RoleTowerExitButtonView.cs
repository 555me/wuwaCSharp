using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerExitButtonView : UiViewBase
{
	private static class EChildType
	{
		public const int BtnTips = 0;

		public const int BtnExit = 1;
	}

	public RoleTowerExitButtonView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickTips)),
			(1, new Action(OnClickExit))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
	}

	protected override void OnBeforeShow()
	{
		SetButtonsVisible(UiManager.Instance.IsViewShow(EUiViewName.BattleView));
	}

	private void OnActiveBattleView()
	{
		SetButtonsVisible(visible: true);
	}

	private void OnDisActiveBattleView()
	{
		SetButtonsVisible(visible: false);
	}

	private void SetButtonsVisible(bool visible)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visible);
		}
	}

	private void OnClickTips()
	{
		RoleTowerModel.Instance.OpenGameplayTipsView();
	}

	private void OnClickExit()
	{
		RoleTowerModel.Instance.OpenPauseView();
	}
}
