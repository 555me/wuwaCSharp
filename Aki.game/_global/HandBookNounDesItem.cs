using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class HandBookNounDesItem : UiPanelBase
{
	private TChildNounToggleFunction? OnChildToggleCallback;

	private Nullable NounConfig;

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
			OnChildToggleCallback(NounConfig.Value, Toggle);
		}
	}

	public void Refresh(int data, bool isSelect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (NounConfig = HandBookConfig.Instance.GetNounHandBookConfig(data));
		HandBookModel instance = HandBookModel.Instance;
		NounHandBook value = val.Value;
		HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Noun, value.Id);
		bool isLock = handBookInfo == null;
		IsLock = isLock;
		GetItem(1).SetUIActive(IsLock);
		((UUIItem)GetText(2)).SetUIActive(!IsLock);
		InfoDisplayModuleConfig instance2 = InfoDisplayModuleConfig.Instance;
		value = val.Value;
		string infoDisplayTitle = instance2.GetInfoDisplayTitle(value.Id);
		GetText(2).SetText(infoDisplayTitle, true);
		string text = ConfigMultiTextLang.GetLocalTextNew("Text_Unknown_Text", (string)null) ?? "";
		GetText(3).SetText(text, true);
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
				toggle.SetToggleStateForce((EToggleState)1, true, true, false);
			}
		}
		else
		{
			UUIExtendToggle? toggle2 = Toggle;
			if (toggle2 != null)
			{
				toggle2.SetToggleStateForce((EToggleState)0, true, true, false);
			}
		}
	}

	public void BindChildToggleCallback(TChildNounToggleFunction toggleFunction)
	{
		OnChildToggleCallback = toggleFunction;
	}

	public void RefreshNewState()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (NounConfig.HasValue)
		{
			HandBookModel instance = HandBookModel.Instance;
			NounHandBook value = NounConfig.Value;
			HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Noun, value.Id);
			bool uIActive = handBookInfo != null && !handBookInfo.IsRead;
			GetItem(4).SetUIActive(uIActive);
		}
	}
}
