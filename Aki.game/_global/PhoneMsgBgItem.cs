using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using UnrealEngine;

public class PhoneMsgBgItem : SyncGridProxyAbstract<PhoneMsgBgItemData>
{
	private PhoneMsgBgItemData? PhoneMsgBgData;

	public Action<int, PhoneMsgBgItemData>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.PhoneMsgDialogBgThemeCharmUpdate, (Action)OnRedDotUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.PhoneMsgDialogBgThemeCharmUpdate, (Action)OnRedDotUpdate);
	}

	private void OnRedDotUpdate()
	{
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		GetItem(5).SetUIActive(PhoneMsgBgData?.IsHasRedDot() ?? false);
	}

	public override void Refresh(PhoneMsgBgItemData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			PhoneMsgBgData = data;
			Nullable chatBgConfig = PhoneMsgConfig.Instance.GetChatBgConfig(data.BgId);
			if (chatBgConfig.HasValue)
			{
				ChatBg value = chatBgConfig.Value;
				SetTextureByPath(value.ChatBgPathSmall, GetTexture(2));
			}
			((UUIItem)GetSprite(3)).SetUIActive(data.IsUsing);
			GetItem(4).SetUIActive(!data.IsUnlocked);
			GetItem(5).SetUIActive(data.IsHasRedDot());
			SetToggleState(data.IsSelected, isFirstRefresh: true);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null && PhoneMsgBgData != null)
		{
			OnToggleCallBack(GridIndex, PhoneMsgBgData);
		}
		PhoneMsgBgItemData? phoneMsgBgData = PhoneMsgBgData;
		if (phoneMsgBgData != null && phoneMsgBgData.IsHasRedDot())
		{
			PhoneMsgModel.Instance.RemoveChatShowRedDotById(PhoneMsgBgData.BgId);
			GetItem(5).SetUIActive(false);
		}
	}

	public void SetToggleState(bool state, bool isFirstRefresh = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (PhoneMsgBgData != null)
		{
			PhoneMsgBgData.IsSelected = state;
			EToggleState val = (EToggleState)(state ? 1 : 0);
			GetExtendToggle(0).SetToggleState(val, false, isFirstRefresh, isFirstRefresh);
		}
	}

	public void OnSelected()
	{
		SetToggleState(state: true);
	}

	public void OnDeselected()
	{
		SetToggleState(state: false);
	}

	public void RefreshSpeakerNameTextColor(int bgId)
	{
		bool flag = PhoneMsgModel.Instance.IsDefaultChatBg(bgId);
		((UUIItem)GetText(2)).SetUIActive(flag);
		UUIText? text = GetText(11);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
	}

	public void HideRedDot()
	{
		GetItem(5).SetUIActive(false);
	}
}
