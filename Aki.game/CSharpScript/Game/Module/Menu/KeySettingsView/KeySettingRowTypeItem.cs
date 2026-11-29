using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class KeySettingRowTypeItem : UiPanelBase
{
	public class EChildType
	{
		public const int TypeSprite = 0;

		public const int TypeNameText = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(KeySettingRowData keySettingRowData)
	{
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
				return;
			}
			LguiUtil.Instance.SetLocalTextNew(text, keyTypeName);
			((UUIItem)text).SetUIActive(true);
		}
	}
}
