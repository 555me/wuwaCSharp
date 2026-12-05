using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookChipDesItem : UiPanelBase
{
	private TChildChipToggleFunction? OnChildToggleCallback;

	private Nullable ChipConfig;

	private bool IsLock;

	private UUIExtendToggle? Toggle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(2, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(0, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClicked)) };
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
	}

	private void OnToggleClicked(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (OnChildToggleCallback != null && (int)state == 1)
		{
			OnChildToggleCallback(ChipConfig.Value, Toggle);
		}
	}

	public void Refresh(int data, bool isSelect)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (ChipConfig = HandBookConfig.Instance.GetChipHandBookConfig(data));
		HandBookModel instance = HandBookModel.Instance;
		ChipHandBook value = val.Value;
		HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Chip, value.Id);
		bool isLock = handBookInfo == null;
		IsLock = isLock;
		GetItem(1).SetUIActive(IsLock);
		((UUIItem)GetText(2)).SetUIActive(!IsLock);
		InfoDisplayModuleConfig instance2 = InfoDisplayModuleConfig.Instance;
		value = val.Value;
		string infoDisplayTitle = instance2.GetInfoDisplayTitle(value.Id);
		GetText(2).SetText(infoDisplayTitle, true);
		GetText(3).SetText(ConfigMultiTextLang.GetLocalTextNew("Text_Unknown_Text", (string)null), true);
		UUIItem item = GetItem(4);
		UUIItem? item2 = GetItem(5);
		bool uIActive = handBookInfo != null && !handBookInfo.IsRead;
		item2.SetUIActive(IsLock);
		if (IsLock)
		{
			item.SetUIActive(false);
		}
		else
		{
			item.SetUIActive(uIActive);
		}
		if (isSelect)
		{
			UUIExtendToggle? toggle = Toggle;
			if (toggle != null)
			{
				toggle.SetToggleState((EToggleState)1, true, false, false);
			}
		}
	}

	public void BindChildToggleCallback(TChildChipToggleFunction toggleFunction)
	{
		OnChildToggleCallback = toggleFunction;
	}

	public void RefreshNewState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (ChipConfig.HasValue)
		{
			HandBookModel instance = HandBookModel.Instance;
			ChipHandBook value = ChipConfig.Value;
			HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Chip, value.Id);
			bool uIActive = handBookInfo != null && !handBookInfo.IsRead;
			GetItem(4).SetUIActive(uIActive);
		}
	}
}
