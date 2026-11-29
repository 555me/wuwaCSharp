using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingQuestItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int RootItem = 0;

		public const int TaskLayout = 1;

		public const int TitleText = 2;

		public const int TitleSprite = 3;

		public const int TitleItem = 4;

		public const int TaskItem = 5;

		public const int TitleBgItem = 6;
	}

	public Action<int, UUIExtendToggle, Action>? OnClickTaskCallBack;

	private GenericLayout<FishingQuestItemChildItem, int>? TaskLayout;

	private int ScrollToHandle = -1;

	private List<int> TaskList = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TaskLayout = new GenericLayout<FishingQuestItemChildItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), InitItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		FishingEntrustPool fishingEntrustPoolById = FishingConfig.Instance.GetFishingEntrustPoolById(data);
		SetSpriteByPath(fishingEntrustPoolById.TitleSprite, GetSprite(3), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), fishingEntrustPoolById.TitleName);
		TaskList = FishingQuestModel.Instance.GetEntrustsByPoolType(data);
		TaskList.Sort((int a, int b) =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(a);
			Nullable fishingEntrust2 = FishingConfig.Instance.GetFishingEntrust(b);
			if (!fishingEntrust.HasValue && !fishingEntrust2.HasValue)
			{
				return 0;
			}
			if (!fishingEntrust.HasValue)
			{
				return 1;
			}
			if (!fishingEntrust2.HasValue)
			{
				return -1;
			}
			FishingEntrust value = fishingEntrust2.Value;
			int star = value.Star;
			value = fishingEntrust.Value;
			return star - value.Star;
		});
		if (data == 4)
		{
			int techNodeCurrentLevel = FishingModel.Instance.GetTechNodeCurrentLevel(FishingModel.Instance.FishingSlotCountTech);
			int techNodeMaxLevel = FishingModel.Instance.GetTechNodeMaxLevel(FishingModel.Instance.FishingSlotCountTech);
			if (techNodeCurrentLevel < techNodeMaxLevel)
			{
				TaskList.Add(-1);
			}
		}
		TaskLayout.RefreshByData(TaskList, () =>
		{
			if (ScrollToHandle >= 0)
			{
				TaskLayout.GetLayoutItemByIndex(ScrollToHandle)?.SelectToggle();
				ScrollToHandle = -1;
			}
		});
		GetItem(6).SetColor(FColor.FromHex(FishingDefine.fishingQuestPoolColorText[data]));
	}

	public void SelectFirstItem(int target = 0)
	{
		FishingQuestItemChildItem layoutItemByIndex = TaskLayout.GetLayoutItemByIndex(target);
		if (layoutItemByIndex == null)
		{
			ScrollToHandle = target;
		}
		else
		{
			layoutItemByIndex.SelectToggle();
		}
	}

	public int HaveTargetTask(int target)
	{
		return TaskList.IndexOf(target);
	}

	private FishingQuestItemChildItem InitItem()
	{
		return new FishingQuestItemChildItem
		{
			OnClickTaskCallBack = OnClickTaskCallBack
		};
	}

	public void RefreshChildItemStateAbout()
	{
		List<FishingQuestItemChildItem> list = TaskLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (FishingQuestItemChildItem item in list)
		{
			item.RefreshItem();
		}
	}
}
