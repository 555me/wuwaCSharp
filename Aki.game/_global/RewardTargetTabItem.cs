using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RewardTargetTabItem : GridProxyAbstract<RewardTabData>
{
	private class EComponentDefine
	{
		public const int Name = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;
	}

	private RewardTabData TabData;

	private int TabIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnTabToggle)) };
	}

	public void SetToggleState(bool bSelect, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelect ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, bFire, false, false);
	}

	private void SetRedDotVisible(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public override void Refresh(RewardTabData data, bool isSelected, int gridIndex)
	{
		TabData = data;
		TabIndex = data.Index;
		if (data.NameTextId != null)
		{
			GetText(0).ShowTextNew(data.NameTextId);
		}
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		bool redDotVisible = TabData != null && TabData.RefreshRedDot != null && TabData.RefreshRedDot(TabIndex + 1);
		SetRedDotVisible(redDotVisible);
	}

	private void OnTabToggle(EToggleState state)
	{
		if (TabData != null && TabData.ClickedCallback != null)
		{
			TabData.ClickedCallback(TabIndex);
		}
	}
}
