using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class StaticTabComponent<TTabItem> : UiPanelBase where TTabItem : CommonTabItemBase
{
	private enum ETabComponent
	{
		Layout
	}

	private List<ILayoutItem<TTabItem>>? Layout;

	private int CurrentIndex = -1;

	private Func<int, bool>? CanExecuteChangeInternal;

	public readonly Func<UUIItem, int, TTabItem> ProxyCreate;

	public readonly Action<int> ToggleCallBack;

	public StaticTabComponent(Func<UUIItem, int, TTabItem> proxyCreate, Action<int> toggleCallBack)
	{
		ProxyCreate = proxyCreate;
		ToggleCallBack = toggleCallBack;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void Init(List<UUIItem> items)
	{
		RegistTabItem(items);
	}

	public void RegistTabItem(List<UUIItem> items)
	{
		Layout = new List<ILayoutItem<TTabItem>>();
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			UUIItem uiItem = items[i];
			ILayoutItem<TTabItem> item = InitTabItem(uiItem, i);
			Layout.Add(item);
		}
		CurrentIndex = 0;
	}

	protected override void OnStart()
	{
		TArray<UUIItem> attachUIChildren = GetItem(0).GetAttachUIChildren();
		Layout = new List<ILayoutItem<TTabItem>>();
		int num = attachUIChildren.Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem uiItem = attachUIChildren.Get(i);
			ILayoutItem<TTabItem> item = InitTabItem(uiItem, i);
			Layout.Add(item);
		}
		CurrentIndex = 0;
	}

	protected override void OnBeforeDestroy()
	{
		if (Layout == null)
		{
			return;
		}
		foreach (ILayoutItem<TTabItem> item in Layout)
		{
			item.Value?.Destroy();
		}
		Layout.Clear();
	}

	private ILayoutItem<TTabItem> InitTabItem(UUIItem uiItem, int index)
	{
		TTabItem val = ProxyCreate(uiItem, index);
		val.GridIndex = index;
		val.InitTabItem();
		val.SetSelectedCallBack(ToggleEvent);
		val.SetCanExecuteChange(CanExecuteChange);
		return new LayoutItem<TTabItem>
		{
			Key = index,
			Value = val
		};
	}

	private void ToggleEvent(int index)
	{
		SwitchLastToggle();
		CurrentIndex = index;
		ToggleCallBack(index);
	}

	private void SwitchLastToggle()
	{
		if (CurrentIndex != -1)
		{
			Layout[CurrentIndex]?.Value.SetForceSwitch((EToggleState)0);
		}
	}

	private bool CanExecuteChange(int index, bool forceSwitch)
	{
		if (CurrentIndex == index && !forceSwitch)
		{
			return false;
		}
		if (CanExecuteChangeInternal != null)
		{
			return CanExecuteChangeInternal(index);
		}
		return true;
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false)
	{
		if (bIgnored)
		{
			Layout[CurrentIndex]?.Value.SetForceSwitch((EToggleState)0);
			CurrentIndex = -1;
		}
		if (index != CurrentIndex)
		{
			Layout[index]?.Value.SetForceSwitch((EToggleState)1, bFire: true);
		}
	}

	public int GetSelectedIndex()
	{
		return CurrentIndex;
	}

	public void SetCanChange(Func<int, bool> callback)
	{
		CanExecuteChangeInternal = callback;
	}
}
