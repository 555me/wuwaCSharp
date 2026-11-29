using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WuWuLogisticsPackItem : GridProxyAbstract<int>
{
	private int CfgId;

	private Action<int> ClickCallback = (int _) =>
	{
	};

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClicked)) };
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetPackToggleInteractive(bool interactive)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(interactive);
		}
	}

	public override void Refresh(int cfgId, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CfgId = cfgId;
		SetToggleSelect(isSelected);
		Nullable taskPackageById = WuWuLogisticsConfig.Instance.GetTaskPackageById(CfgId);
		if (taskPackageById.HasValue)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				WuWuTaskPackage value = taskPackageById.Value;
				text.ShowTextNew(value.Title);
			}
		}
		string resourceId = $"SP_TurntableNormal_Index0{CfgId}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
		RefreshStateInfo();
		PlaySequencePurely();
		WuWuLogisticsActivityData activityData = WuWuLogisticsActivityController.Instance.GetActivityData();
		bool uIActive = (activityData != null && activityData.TargetPackChildTaskHasReceiveReward(CfgId)) || (activityData?.TargetPackHasReceiveReward(CfgId) ?? false);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshStateInfo()
	{
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(2);
		UUIItem item3 = GetItem(3);
		UUITexture texture = GetTexture(8);
		UUISprite sprite = GetSprite(7);
		UUIItem item4 = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		int activityId = WuWuLogisticsActivityController.Instance.ActivityId;
		if (!(ActivityModel.Instance.GetActivityById(activityId) is WuWuLogisticsActivityData wuWuLogisticsActivityData) || wuWuLogisticsActivityData.GetTaskPackById(CfgId) == null)
		{
			return;
		}
		if (wuWuLogisticsActivityData.TargetPackIsFullyRewarded(CfgId))
		{
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
		}
		else if (!wuWuLogisticsActivityData.IsPackUnlocked(CfgId))
		{
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			if (item != null)
			{
				item.SetUIActive(true);
			}
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
		}
		else
		{
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void OnClicked(EToggleState state)
	{
		ClickCallback?.Invoke(CfgId);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleSelect(select: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(select: false);
	}

	public void SetToggleSelect(bool select)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(select ? 1 : 0), false, false, false);
		}
		UUISprite? sprite = GetSprite(4);
		FColor changeColor = ((UUIItem)sprite).changeColor;
		bool flag = select;
		Nullable val = changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
	}

	public void PlaySequencePurely()
	{
		if (SeqPlayer == null || !SeqPlayer.IsPlayingSequence("Loop"))
		{
			SeqPlayer?.PlayLevelSequenceByName("Loop");
		}
	}
}
