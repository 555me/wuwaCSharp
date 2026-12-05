using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerRewardTabItem : GridProxyAbstract<RoleTowerRewardTabData>
{
	private static class EChildType
	{
		public const int TogItem = 0;

		public const int PnlRedPoint = 1;

		public const int TxtName = 2;

		public const int TxtNum = 3;
	}

	private const string NumColorHex = "#ac8839";

	private int TabId;

	private Action<int>? ClickCallback;

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(RoleTowerRewardTabData data, bool isSelected, int gridIndex)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		TabId = data.TabId;
		Nullable rewardTabCfg = RoleTowerModel.Instance.GetRewardTabCfg(data.TabId);
		if (rewardTabCfg.HasValue)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				RoleTowerRewardTab value = rewardTabCfg.Value;
				text.ShowTextNew(value.Name);
			}
		}
		(int received, int total) rewardTabProgress = RoleTowerModel.Instance.GetRewardTabProgress(data.TabId);
		int item = rewardTabProgress.received;
		int item2 = rewardTabProgress.total;
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText($"<color={"#ac8839"}>{item}</color>/{item2}", true);
		}
		UUIItem? item3 = GetItem(1);
		if (item3 != null)
		{
			item3.SetUIActive(HasCanReceive(data.TabId));
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private bool HasCanReceive(int tabId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (RoleTowerReward item in RoleTowerModel.Instance.GetRewardCfgListByTab(tabId))
		{
			RoleTowerReward current = item;
			if ((RoleTowerModel.Instance.GetRewardState(current.Id)?.State ?? ERoleTowerRewardState.UnFinish) == ERoleTowerRewardState.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickTog(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1)
		{
			ClickCallback?.Invoke(TabId);
		}
	}

	public override object GetKey(RoleTowerRewardTabData data, int displayIndex)
	{
		return data.TabId;
	}
}
