using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactTabItem : CommonTabItem, ITabViewRegister
{
	private enum EFunFactTabItem
	{
		SprIcon,
		Toggle,
		RedDot,
		Transition,
		SprSubIcon,
		TxtName
	}

	public Action<UiTabViewBase>? OnRegisterViewCallback;

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
		OnRegisterViewCallback?.Invoke(tabView);
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		ComponentRegisterInfos.Add((5, typeof(UUIText)));
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		base.OnRefresh(data, isSelected, gridIndex);
		((UUIItem)GetSprite(0)).SetUIActive(!string.IsNullOrEmpty(data.Data?.GetIcon()));
		GetItem(4).SetUIActive(false);
		CommonTabTitleData commonTabTitleData = data.Data?.GetTabItemTitleData();
		if (commonTabTitleData != null)
		{
			SetName(commonTabTitleData.TextId);
		}
	}

	public void SetName(string name)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(5), name);
	}
}
