using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsRewardTabItem : GridProxyAbstract<RacingBetsGroupRewardData>
{
	private class EComponent
	{
		public const int TabToggle = 0;

		public const int TabName = 1;

		public const int RedDotItem = 2;
	}

	private RacingBetsGroupRewardData GroupRewardData;

	protected Action<RacingBetsGroupRewardData>? ClickToggleCallBack;

	private readonly string[] TabNameKeyList = new string[3] { "Dango_RewardPage_RewardType_1", "Dango_CurrencyPage_DailyTask", "Dango_RewardPage_RewardType_2" };

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTabToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteToggleChange);
		}
	}

	public override void Refresh(RacingBetsGroupRewardData data, bool isSelected, int gridIndex)
	{
		GroupRewardData = data;
		RefreshItem();
	}

	public void RefreshItem()
	{
		if (GroupRewardData != null)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.ShowTextNew(TabNameKeyList[GroupRewardData.Id - 1]);
			}
			RefreshRedDot();
		}
	}

	private void RefreshRedDot()
	{
		bool uIActive = false;
		foreach (RacingBetsRewardData rewardData in GroupRewardData.GetRewardDataList())
		{
			if (rewardData.CanReceiveReward())
			{
				uIActive = true;
				break;
			}
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public void BindClickToggleCallBack(Action<RacingBetsGroupRewardData> toggleCallBack)
	{
		ClickToggleCallBack = toggleCallBack;
	}

	private void OnClickTabToggle(EToggleState toggleState)
	{
		ClickToggleCallBack?.Invoke(GroupRewardData);
	}

	private bool CanExecuteToggleChange()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return true;
		}
		return (int)extendToggle.GetToggleState() != 1;
	}
}
