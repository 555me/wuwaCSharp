using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsRewardTabItem : GridProxyAbstract<SurvivorRewardTaskTabData>
{
	private SurvivorRewardTaskTabData? TabData;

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

	public void RefreshRedDot()
	{
		bool valueOrDefault = TabData?.RefreshRedDot?.Invoke(TabData) == true;
		SetRedDotVisible(valueOrDefault);
	}

	public override void Refresh(SurvivorRewardTaskTabData data, bool isSelected, int gridIndex)
	{
		TabData = data;
		if (data.NameTextId != null)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(data.NameTextId);
			}
		}
		RefreshRedDot();
	}

	private void OnTabToggle(EToggleState state)
	{
		TabData?.ClickedCallback?.Invoke(TabData);
	}

	public override object GetKey(SurvivorRewardTaskTabData data, int displayIndex)
	{
		return data.Type;
	}
}
