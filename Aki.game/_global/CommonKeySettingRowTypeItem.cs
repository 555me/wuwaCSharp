using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonKeySettingRowTypeItem : UiPanelBase
{
	private static class EChildType
	{
		public const int TypeSprite = 0;

		public const int TypeNameText = 1;

		public const int HelpBtn = 2;
	}

	private Action? HelpBtnCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (2, new Action(OnClickHelpBtn));
		BtnBindInfo = list;
	}

	public void Refresh(KeySettingRowData keySettingRowData)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (keySettingRowData.GetRowType() == EKeySettingRowType.KeyType)
		{
			string keyTypeIconSpritePath = keySettingRowData.KeyTypeIconSpritePath;
			UUISprite sprite = GetSprite(0);
			UUIText text = GetText(1);
			if (StringUtils.IsEmpty(keyTypeIconSpritePath))
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			else
			{
				SetSpriteByPath(keySettingRowData.KeyTypeIconSpritePath, sprite, setSize: false);
				((UUIItem)sprite).SetUIActive(true);
			}
			string keyTypeName = keySettingRowData.KeyTypeName;
			if (StringUtils.IsEmpty(keyTypeName))
			{
				((UUIItem)text).SetUIActive(false);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, keyTypeName);
				((UUIItem)text).SetUIActive(true);
			}
			if (keySettingRowData.HelpBtnCallBack != null)
			{
				HelpBtnCallBack = keySettingRowData.HelpBtnCallBack;
				((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(true);
			}
			else
			{
				((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	private void OnClickHelpBtn()
	{
		HelpBtnCallBack?.Invoke();
	}
}
