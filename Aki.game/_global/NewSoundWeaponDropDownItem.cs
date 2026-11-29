using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class NewSoundWeaponDropDownItem : DropDownItemBase<int>
{
	private enum EComponent
	{
		TogOption,
		TxtOption,
		WeaponTexture
	}

	public NewSoundWeaponDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITextureTransitionComponent));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(int data)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUITextureTransitionComponent uiTextureTransitionComponent = GetUiTextureTransitionComponent(2);
		string text = "";
		if (data > 0)
		{
			IReadOnlyList<Mapping> weaponConfList = MappingConfig.Instance.GetWeaponConfList();
			if (weaponConfList != null)
			{
				foreach (Mapping item in weaponConfList)
				{
					Mapping current = item;
					if (current.Value == data)
					{
						SetTextureTransitionByPath(current.DetectionDropDownIcon, uiTextureTransitionComponent, (EUISelectableSelectionState)5);
						text = MappingConfig.Instance.GetWeaponConfComment(current.Comment) ?? "";
						break;
					}
				}
			}
		}
		else
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_DevelopmentGuide_AllTypeIcon");
			SetTextureTransitionByPath(resourcePath, uiTextureTransitionComponent, (EUISelectableSelectionState)5);
			text = ConfigMultiTextLang.GetLocalTextNew("Text_FilterTextAllWeaponFetter_Text", (string)null) ?? "";
		}
		GetText(1).SetText(text, true);
	}
}
