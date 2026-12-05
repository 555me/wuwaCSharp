using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class ChangeActionRowView : UiPanelBase
{
	public class EChildType
	{
		public const int ExtendToggle = 0;

		public const int ActionNameText = 1;

		public const int ActionKeyText = 2;
	}

	private KeySettingRowData? KeySettingRowData;

	public bool IsRevert;

	private Action<ChangeActionRowView, bool>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(0, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnExtendToggleStateChanged)) };
	}

	protected override void OnBeforeDestroy()
	{
		KeySettingRowData = null;
	}

	private void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSelectedCallback?.Invoke(this, IsRevert);
		}
	}

	public void Refresh(KeySettingRowData keySettingRowData, EInputControllerType inputControllerType, bool bRevert)
	{
		KeySettingRowData = keySettingRowData;
		IsRevert = bRevert;
		List<string>? obj = KeySettingRowData.GetDisplayKeyName(inputControllerType) ?? new List<string>();
		string text = obj[0];
		string text2 = obj[1];
		string settingName = KeySettingRowData.GetSettingName();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), settingName);
		string[] collection = ((!bRevert) ? new string[2] { text, text2 } : new string[2] { text2, text });
		string keyNameRichTextByKeyNameList = KeySettingRowData.GetKeyNameRichTextByKeyNameList(inputControllerType, new List<string>(collection), "/");
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(keyNameRichTextByKeyNameList, true);
		}
	}

	public void BindOnSelected(Action<ChangeActionRowView, bool> onSelected)
	{
		OnSelectedCallback = onSelected;
	}

	public void SetSelected(bool bSelected)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (bSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}
}
