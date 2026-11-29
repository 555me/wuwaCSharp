using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillSwitchInteractItem : UiPanelBase
{
	public bool IsEnable;

	public void Init(UUIItem parentItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(CreateThenShowByResourceIdAsync("UiItem_HandleSkillSwitchIcon", parentItem), (Action)RefreshVisible));
	}

	public void RefreshEnable(bool bEnable)
	{
		IsEnable = bEnable;
		RefreshVisible();
	}

	public void RefreshVisible()
	{
		SetActive(IsEnable);
	}
}
