using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoFriendConditionItem : UiPanelBase
{
	private class EComponent
	{
		public const int Icon = 0;

		public const int Title = 1;

		public const int PnlUnlock = 2;

		public const int Check = 3;

		public const int UnlockedContent = 4;

		public const int PnlLock = 5;

		public const int LockedContent = 6;

		public const int Progress = 7;

		public const int ProgressText = 8;

		public const int PnlAffinityRedPoint = 9;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISliderComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(SolarSchoolRoleFavorLevelData data, bool showAffinityRedPoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRoleFavorLevel config = data.Config;
		string text = config.PreUnlockIcon ?? string.Empty;
		bool flag = !string.IsNullOrEmpty(text);
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureShowUntilLoaded(text, GetTexture(0));
		}
		bool flag2 = data.IsUnlocked();
		bool flag3 = data.IsFavorLevelReached();
		bool flag4 = data.ShouldShowProgress();
		int favorTargetValue = data.GetFavorTargetValue();
		int favorCurrentValue = data.GetFavorCurrentValue();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag2);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag3);
		}
		UUISliderComponent? slider = GetSlider(7);
		if (slider != null)
		{
			UUIItem val = ((ULGUIBehaviour)slider).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag4);
			}
		}
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(flag4);
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(showAffinityRedPoint);
		}
		if (flag4)
		{
			UUISliderComponent? slider2 = GetSlider(7);
			if (slider2 != null)
			{
				slider2.SetValue(data.GetFavorProgress(), true);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(8), "SolarSchool_HaoganNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { favorCurrentValue, favorTargetValue }));
		}
		if (flag2)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text3 = GetText(4);
			string textStringId;
			if (!flag3)
			{
				config = data.Config;
				textStringId = config.UnlockHint;
			}
			else
			{
				config = data.Config;
				textStringId = config.SkillDesc;
			}
			instance.TrySetLocalTextNew(text3, textStringId);
			return;
		}
		string preUnlockConditionHintText = data.GetPreUnlockConditionHintText();
		if (!string.IsNullOrEmpty(preUnlockConditionHintText))
		{
			UUIText? text4 = GetText(6);
			if (text4 != null)
			{
				text4.SetText(preUnlockConditionHintText, true);
			}
			return;
		}
		string textStringId2;
		object item4;
		if (data.IsCurrentLevel())
		{
			textStringId2 = "SolarSchool_CharacterUpgrade_num";
			item4 = favorTargetValue;
		}
		else
		{
			textStringId2 = "SolarSchool_CharacterUpgrade_grade";
			config = data.Config;
			item4 = new TableTextArgNew(SolarSchoolPopupData.GetFavorLevelTextKey(config.FavorLevel - 1));
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), textStringId2, new _003C_003Ez__ReadOnlySingleElementList<object>(item4));
	}

	public void Clear()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISliderComponent? slider = GetSlider(7);
		if (slider != null)
		{
			UUIItem val = ((ULGUIBehaviour)slider).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIText? text = GetText(8);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}
}
