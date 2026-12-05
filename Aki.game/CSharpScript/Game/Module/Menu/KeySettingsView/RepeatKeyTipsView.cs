using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class RepeatKeyTipsView : UiViewBase
{
	public class EChildType
	{
		public const int CurrentInputText = 0;

		public const int CurrentFromKeyNameText = 1;

		public const int CurrentToKeyNameText = 2;

		public const int RepeatInputText = 3;

		public const int RepeatFromKeyNameText = 4;

		public const int RepeatToKeyNameText = 5;

		public const int ConfirmButton = 6;

		public const int CancelButton = 7;
	}

	private KeySettingRowData? CurrentKeySettingRowData;

	private KeySettingRowData? RepeatKeySettingRowData;

	private EInputControllerType InputControllerType;

	private Action<bool>? OnCloseCallback;

	private bool IsConfirm;

	public RepeatKeyTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnConfirmButtonClicked)),
			(7, new Action(OnCancelButtonClicked))
		};
	}

	private void OnConfirmButtonClicked()
	{
		IsConfirm = true;
		CloseMe();
	}

	private void OnCancelButtonClicked()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		IRepeatKeyInfo repeatKeyInfo = OpenParam as IRepeatKeyInfo;
		CurrentKeySettingRowData = repeatKeyInfo.CurrentKeySettingRowData;
		RepeatKeySettingRowData = repeatKeyInfo.RepeatKeySettingRowData;
		InputControllerType = repeatKeyInfo.InputControllerType;
		OnCloseCallback = repeatKeyInfo.OnCloseCallback;
		string settingName = CurrentKeySettingRowData.GetSettingName();
		string currentKeyNameRichText = CurrentKeySettingRowData.GetCurrentKeyNameRichText(InputControllerType);
		string settingName2 = RepeatKeySettingRowData.GetSettingName();
		string currentKeyNameRichText2 = RepeatKeySettingRowData.GetCurrentKeyNameRichText(InputControllerType);
		if (StringUtils.IsBlank(currentKeyNameRichText))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "NoneText");
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "NoneText");
		}
		else
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(currentKeyNameRichText, true);
			}
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(currentKeyNameRichText, true);
			}
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText(currentKeyNameRichText2, true);
		}
		UUIText? text4 = GetText(2);
		if (text4 != null)
		{
			text4.SetText(currentKeyNameRichText2, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), settingName);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), settingName2);
	}

	protected override void OnBeforeDestroy()
	{
		if (OnCloseCallback != null)
		{
			OnCloseCallback(IsConfirm);
		}
		CurrentKeySettingRowData = null;
		RepeatKeySettingRowData = null;
		InputControllerType = EInputControllerType.None;
		OnCloseCallback = null;
	}
}
