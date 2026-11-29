using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AchievementCategoryItem : GridProxyAbstract<AchievementCategoryData>
{
	private enum EChildType
	{
		Button,
		Texture,
		NameText,
		ProgressText,
		RedPoint
	}

	private AchievementCategoryData? CategoryData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, new Action(OnClickItem));
		BtnBindInfo = list;
	}

	protected override void OnStart()
	{
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
		EventSystem.Instance.Add<int>(EEventName.OnAchievementGroupDataNotify, OnAchievementGroupDataNotify);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
		EventSystem.Instance.Remove(EEventName.OnAchievementGroupDataNotify, (Delegate)new Action<int>(OnAchievementGroupDataNotify));
	}

	private void OnAchievementGroupDataNotify(int groupId)
	{
		RefreshRedPointState();
	}

	private void OnAchievementDataNotify()
	{
		RefreshRedPointState();
	}

	private void OnClickItem()
	{
		AchievementModel.Instance.CurrentSelectCategory = CategoryData;
		List<AchievementGroupData> achievementCategoryGroups = AchievementModel.Instance.GetAchievementCategoryGroups(CategoryData.GetId());
		if (achievementCategoryGroups.Count > 0)
		{
			AchievementModel.Instance.CurrentSelectGroup = achievementCategoryGroups[0];
			AchievementController.Instance.OpenAchievementDetailView(CategoryData.GetId(), achievementCategoryGroups[0].GetId());
		}
		else
		{
			AchievementModel.Instance.CurrentSelectGroup = null;
			AchievementController.Instance.OpenAchievementDetailView(CategoryData.GetId(), null);
		}
	}

	public override void Refresh(AchievementCategoryData data, bool isSelected, int gridIndex)
	{
		CategoryData = data;
		RefreshRedPointState();
		RefreshNameText();
		RefreshIcon();
		RefreshProgressText();
	}

	private void RefreshRedPointState()
	{
		GetItem(4).SetUIActive(AchievementModel.Instance.GetCategoryRedPointState(CategoryData.GetId()));
	}

	private void RefreshNameText()
	{
		GetText(2).SetText(CategoryData.GetTitle(), true);
	}

	private void RefreshProgressText()
	{
		GetText(3).SetText(CategoryData.GetAchievementCategoryProgress(), true);
	}

	private void RefreshIcon()
	{
		if (!StringUtils.IsEmpty(CategoryData.GetTexture()))
		{
			SetTextureByPath(CategoryData.GetTexture(), GetTexture(1));
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
