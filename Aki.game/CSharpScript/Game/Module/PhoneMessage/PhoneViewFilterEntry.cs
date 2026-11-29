using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhoneMessage;

internal class PhoneViewFilterEntry : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBtnFilterClick)),
			(3, new Action(OnBtnDeleteClick))
		};
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnPhoneMsgFilterChanged, (Action)OnFilterChanged);
		ResetFilter();
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgFilterChanged, (Action)OnFilterChanged);
	}

	private void OnFilterChanged()
	{
		RefreshFilterInfoTips();
	}

	private void OnBtnFilterClick()
	{
		UiManager.Instance.OpenView(EUiViewName.PhoneViewFilterPanel);
	}

	private void OnBtnDeleteClick()
	{
		GetItem(1).SetUIActive(false);
		ResetFilter();
	}

	public void RefreshFilterInfoTips()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		UUIText text = GetText(2);
		if (PhoneMsgModel.Instance.SelectedFilterIdSet.Count == 0)
		{
			text.SetText("", true);
			item.SetUIActive(false);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item2 in PhoneMsgModel.Instance.SelectedFilterIdSet)
		{
			Nullable chatPartnerFilterConfig = PhoneMsgConfig.Instance.GetChatPartnerFilterConfig(item2);
			if (chatPartnerFilterConfig.HasValue)
			{
				ChatPartnerFilter value = chatPartnerFilterConfig.Value;
				string value2 = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
				stringBuilder.Append(value2);
				stringBuilder.Append(',');
			}
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		text.SetText(stringBuilder.ToString(), true);
		item.SetUIActive(true);
	}

	public void ResetFilter()
	{
		PhoneMsgModel.Instance.ClearSelectedFilterIdSet();
	}
}
