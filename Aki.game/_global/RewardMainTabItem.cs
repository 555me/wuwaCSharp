using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RewardMainTabItem : CommonTabItemBase, ITabViewRegister
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int RedDot = 1;
	}

	public int TabIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggle)) };
	}

	protected override void OnStart()
	{
		SetRedDotVisible(bVisible: false);
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}

	public void SetRedDotVisible(bool bVisible)
	{
		GetItem(1).SetUIActive(bVisible);
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	protected void OnToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && SelectedCallBack != null)
		{
			SelectedCallBack(TabIndex);
		}
	}
}
