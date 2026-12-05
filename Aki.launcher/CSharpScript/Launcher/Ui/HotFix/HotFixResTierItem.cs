using System;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixResTierItem : LaunchComponentsAction
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int CurrentTagItem = 2;

		public const int CurrentTagText = 3;
	}

	private ETier Tier;

	private Action<ETier, UUIExtendToggle>? OnClickCallback;

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return;
		}
		extendToggle.OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				OnClickCallback?.Invoke(Tier, GetExtendToggle(0));
			}
		}));
	}

	protected override void OnBeforeDestroy()
	{
		OnClickCallback = null;
	}

	public void RefreshItem(ETier tier)
	{
		Tier = tier;
		SetText(HotFixManager.GetResourceQualityTierTextId(tier).ToEnumString());
	}

	public void SetText(string? tableId, params string[] args)
	{
		HotFixManager.SetLocalText(GetText(1), tableId, args);
	}

	public void SetToggleState(bool isOn)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isOn ? 1 : 0), true, false, false);
		}
	}

	public void SetCurrentTag(bool showTag, bool isRecommend)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(showTag);
		}
		if (showTag)
		{
			HotFixManager.SetLocalText(GetText(3), isRecommend ? "ResourceQualityTier_Recommend" : "ResourceQualityTier_Current");
		}
	}

	public void BindClickCallback(Action<ETier, UUIExtendToggle> callback)
	{
		OnClickCallback = callback;
	}
}
