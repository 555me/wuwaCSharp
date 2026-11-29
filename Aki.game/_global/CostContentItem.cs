using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CostContentItem : UiPanelBase
{
	private enum ECostContentItemComponent
	{
		Title,
		CostNumber,
		MoneyIcon
	}

	private RoleBreakPreviewViewModel? BoundViewModel;

	public CostContentItem(RoleBreakPreviewViewModel vm)
	{
		BoundViewModel = vm;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		BoundViewModel.BindCostContentItem(this);
		BoundViewModel.HandleCostContentItemOnStart();
	}

	protected override void OnBeforeDestroy()
	{
		BoundViewModel.UnbindCostContentItem();
		BoundViewModel = null;
	}

	public void RefreshTitle(string? value)
	{
		string text = ((!string.IsNullOrEmpty(value)) ? value : "");
		GetText(0).SetText(text, true);
	}

	public void RefreshCostNumber(string? value)
	{
		string text = ((!string.IsNullOrEmpty(value)) ? value : "");
		GetText(1).SetText(text, true);
	}

	public void RefreshMoneyIcon(EItemId value)
	{
		SetItemIcon(GetTexture(2), (int)value);
	}
}
