using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchSkillItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextureIcon = 0;

		public const int SpriteSwitch = 1;

		public const int TextName = 2;

		public const int SpriteAdd = 3;

		public const int Button = 4;

		public const int ItemRedDot = 5;
	}

	public EFloroRanchActivityDataType ActivityDataType;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	public void Refresh(int skillId)
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(skillId != 0);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(skillId != 0);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(skillId == 0);
		}
		RefreshRedDot();
		if (skillId == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "FloroRanchSelectSkill");
			return;
		}
		FloroRanchSkillData floroRanchSkillData = FloroRanchModel.Instance.GetFloroRanchSkillData(skillId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), floroRanchSkillData.Name);
		SetTextureByPath(floroRanchSkillData.Icon, GetTexture(0));
	}

	public void RefreshRedDot()
	{
		bool uIActive = FloroRanchModel.Instance.GetActivityData(ActivityDataType).IsSkillHasRedDot();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnButtonClick()
	{
		if (FloroRanchModel.Instance.GetActivityData(ActivityDataType).HasUnFinishedSubIns())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_SkillBlock");
			return;
		}
		FloroRanchSkillViewParam floroRanchSkillViewParam = new FloroRanchSkillViewParam
		{
			CanSelect = true,
			ActivityDataType = ActivityDataType
		};
		UiManager.Instance.OpenView(EUiViewName.FloroRanchSkillView, floroRanchSkillViewParam);
	}
}
