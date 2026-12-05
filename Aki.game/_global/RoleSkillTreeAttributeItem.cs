using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillTreeAttributeItem : UiPanelBase
{
	private enum EComponent
	{
		NameText,
		CurValueText,
		NextLevelItem,
		NextValueText,
		UpArrowItem,
		LeftContainerItem
	}

	private float TemplateContainerWidth;

	public RoleSkillTreeAttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(5);
		TemplateContainerWidth = ((item != null) ? item.GetWidth() : 0f);
	}

	public void Refresh(CommonAttributeData curData, CommonAttributeData? nextData)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		((UUIItem)text).SetWidth(TemplateContainerWidth);
		((UUIItem)text2).SetWidth(TemplateContainerWidth);
		if (!string.IsNullOrEmpty(curData.AttrBaseValue))
		{
			text2.SetText(curData.AttrBaseValue, true);
		}
		if (!string.IsNullOrEmpty(curData.AttrNameText))
		{
			text.SetText(curData.AttrNameText, true);
		}
		float x = text.GetTextRenderSize().X;
		float x2 = text2.GetTextRenderSize().X;
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("RoleSkillTreeAttributeSpace").GetValueOrDefault();
		float num = TemplateContainerWidth - (float)valueOrDefault;
		float num2 = num / 2f;
		if (x + x2 < num)
		{
			((UUIItem)text).SetWidth(x);
			((UUIItem)text2).SetWidth(x2);
		}
		else if (x >= num2 && x2 >= num2)
		{
			((UUIItem)text).SetWidth(num2);
			((UUIItem)text2).SetWidth(num2);
		}
		else if (x >= num2)
		{
			((UUIItem)text).SetWidth(num - x2);
			((UUIItem)text2).SetWidth(x2);
		}
		else
		{
			((UUIItem)text).SetWidth(x);
			((UUIItem)text2).SetWidth(num - x);
		}
		if (nextData != null && !string.IsNullOrEmpty(nextData.AttrBaseValue))
		{
			UUIText text3 = GetText(3);
			text3.SetText(nextData.AttrBaseValue, true);
			bool flag = nextData.AttrBaseValue != curData.AttrBaseValue;
			bool flag2 = flag;
			Nullable val = ((UUIItem)text3).changeColor;
			((UUIItem)text3).SetChangeColor(flag2, ref val);
			GetItem(4).SetUIActive(flag);
		}
	}

	public void SetNextLevelItem(bool bActive)
	{
		GetItem(2).SetUIActive(bActive);
	}
}
