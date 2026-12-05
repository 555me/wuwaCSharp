using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class FishTipItem : UiPanelBase
{
	public enum EChildType
	{
		NameText,
		CountText,
		LockItem,
		FishIcon
	}

	private const string DYNAMIC_FISHING_POINT_NAME = "Fishing_TemporaryPoint";

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void RefreshByFishingPoint(int pbDataId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingPointConfigByEntityId = FishingConfig.Instance.GetFishingPointConfigByEntityId(pbDataId);
		if (!fishingPointConfigByEntityId.HasValue)
		{
			Log.Instance.Error((ELogModule)130, (ELogAuthor)19, "找不到捕捞点配置", new ReadOnlySpan<(string, object)>(("实体配置Id", (object)pbDataId)));
			return;
		}
		FishingPointData fishingPointDataByPbEntityId = FishingModel.Instance.GetFishingPointDataByPbEntityId(pbDataId);
		FishingPoint value = fishingPointConfigByEntityId.Value;
		int showItem = value.ShowItem;
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(showItem);
		object obj;
		if (!fishingItemConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			FishingItem valueOrDefault = fishingItemConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		string name = (string)obj;
		bool flag = FishingQuestModel.Instance.IsAcceptedEntrustItem(showItem);
		bool showFishIcon = flag;
		value = fishingPointConfigByEntityId.Value;
		RefreshView(name, showFishIcon, value.UnlockTech, fishingPointDataByPbEntityId?.CurrentCount, fishingPointDataByPbEntityId?.MaxCount);
	}

	public void RefreshByDynamicFishingPoint(long creatureDataId)
	{
		TempFishingPointData tempFishingPointDataByCreatureDataId = FishingModel.Instance.GetTempFishingPointDataByCreatureDataId(creatureDataId);
		if (tempFishingPointDataByCreatureDataId == null)
		{
			Log.Instance.Error((ELogModule)130, (ELogAuthor)49, "找不到临时捕捞点配置", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
		}
		else
		{
			RefreshView("Fishing_TemporaryPoint", showFishIcon: false, -1, tempFishingPointDataByCreatureDataId.CurrentCount, tempFishingPointDataByCreatureDataId.MaxCount);
		}
	}

	private void RefreshView(string? name, bool showFishIcon, int unlockTech, int? currentCount = 0, int? maxCount = 0)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (name != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), name);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(showFishIcon);
		}
		UUIItem item2 = GetItem(2);
		UUIText text = GetText(1);
		bool flag = true;
		if (unlockTech > 0)
		{
			FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(unlockTech);
			flag = FishingModel.Instance.GetFishingTechUnlock(fishingTechById.Id);
		}
		if (flag)
		{
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			if (text != null)
			{
				text.SetText($"<color=#ffe65a>{currentCount}</color>/{maxCount}", true);
			}
		}
		else
		{
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
	}
}
