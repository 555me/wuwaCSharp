using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingDockQuestItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int QuestBtn = 1;

		public const int QuestLayout = 2;

		public const int QuestItem = 3;

		public const int RedDotItem = 4;
	}

	private GenericLayout<FishingDockQuestChildItem, IFishingDockQuestChildItemData>? QuestTargetItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickQuestBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		QuestTargetItemLayout = new GenericLayout<FishingDockQuestChildItem, IFishingDockQuestChildItemData>((UUILayoutBase)(object)GetVerticalLayout(2), InitItem);
	}

	protected override void OnBeforeShow()
	{
		RefreshItem();
	}

	public void RefreshItem()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = false;
		int key;
		FishingEntrust value2;
		foreach (KeyValuePair<int, EFishingEntrustState> currentEntrust in FishingQuestModel.Instance.CurrentEntrusts)
		{
			currentEntrust.Deconstruct(out key, out var value);
			int id = key;
			EFishingEntrustState eFishingEntrustState = value;
			Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(id);
			if (fishingEntrust.HasValue)
			{
				value2 = fishingEntrust.Value;
				if (value2.EntrustPool != 3 && eFishingEntrustState == EFishingEntrustState.Deliverable)
				{
					uIActive = true;
					break;
				}
				SkipInterfaceConfig instance = SkipInterfaceConfig.Instance;
				value2 = fishingEntrust.Value;
				Nullable accessPathConfig = instance.GetAccessPathConfig(value2.AccessPath);
				object obj;
				if (!accessPathConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					AccessPath valueOrDefault = accessPathConfig.GetValueOrDefault();
					obj = valueOrDefault.Val3;
				}
				if (obj == null)
				{
					obj = "0";
				}
				int num = int.Parse((string)obj);
				if (accessPathConfig.HasValue && num != 0 && FishingModel.Instance.GetTechNodeCanLevelUp(num))
				{
					uIActive = true;
					break;
				}
			}
		}
		GetItem(4).SetUIActive(uIActive);
		_ = FishingQuestModel.Instance.CurrentTraceEntrust;
		Nullable fishingEntrust2 = FishingConfig.Instance.GetFishingEntrust(FishingQuestModel.Instance.CurrentTraceEntrust);
		if (!fishingEntrust2.HasValue)
		{
			return;
		}
		value2 = fishingEntrust2.Value;
		if (value2.EntrustType != 0)
		{
			value2 = fishingEntrust2.Value;
			if (value2.EntrustType != 1)
			{
				value2 = fishingEntrust2.Value;
				if (value2.EntrustType == 2)
				{
					((ULGUIBehaviour)GetVerticalLayout(2)).RootUIComp.Get().SetUIActive(false);
				}
				return;
			}
		}
		((ULGUIBehaviour)GetVerticalLayout(2)).RootUIComp.Get().SetUIActive(true);
		value2 = fishingEntrust2.Value;
		Dictionary<int, int> dictionary = value2.EntrustTarget();
		List<IFishingDockQuestChildItemData> list = new List<IFishingDockQuestChildItemData>();
		value2 = fishingEntrust2.Value;
		Dictionary<int, string> dictionary2 = value2.TargetDesText();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			item2.Deconstruct(out key, out var value3);
			int num2 = key;
			int maxCount = value3;
			int itemCountByItemId = DockyardModel.Instance.GetItemCountByItemId(num2);
			FishingDockQuestChildItemData item = new FishingDockQuestChildItemData
			{
				MaxCount = maxCount,
				CurrentCount = itemCountByItemId,
				DesText = (dictionary2.TryGetValue(num2, out var value4) ? value4 : "")
			};
			list.Add(item);
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(0);
		value2 = fishingEntrust2.Value;
		instance2.SetLocalTextNew(text, value2.Name);
		QuestTargetItemLayout?.RefreshByData(list);
	}

	private void OnClickQuestBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.FishingQuestView);
	}

	private FishingDockQuestChildItem InitItem()
	{
		return new FishingDockQuestChildItem();
	}
}
