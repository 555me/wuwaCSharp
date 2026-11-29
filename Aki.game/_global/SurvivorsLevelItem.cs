using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsLevelItem : UiPanelBase
{
	protected int LevelId;

	public Action<int>? OnButtonClickedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClicked)) };
	}

	private void OnButtonClicked()
	{
		OnButtonClickedCallback?.Invoke(LevelId);
	}

	public void SetButtonInteractive(bool bEnable)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(bEnable);
	}

	public void Refresh(int levelId, bool isEndless)
	{
		LevelId = levelId;
		GetItem(1).SetUIActive(!isEndless);
		GetItem(2).SetUIActive(isEndless);
	}

	public UUIItem? GetBottomPosItem()
	{
		return GetItem(3);
	}
}
