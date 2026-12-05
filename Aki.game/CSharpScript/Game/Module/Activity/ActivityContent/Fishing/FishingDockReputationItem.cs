using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingDockReputationItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int BarTexture = 0;

		public const int LevelText = 1;

		public const int ItemNumberText = 2;

		public const int HelpBtn = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickHelpBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RefreshItem();
	}

	public void RefreshItem()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		int fishingReputationItemId = FishingModel.Instance.FishingReputationItemId;
		int num = InventoryModel.Instance.GetCommonItemCount(fishingReputationItemId);
		int fishingReputationLevelByItemCount = FishingModel.Instance.GetFishingReputationLevelByItemCount(num);
		int configMaxFishingReputationLevel = FishingModel.Instance.GetConfigMaxFishingReputationLevel();
		float num2 = 0f;
		if (fishingReputationLevelByItemCount >= configMaxFishingReputationLevel)
		{
			FishingReputation fishingReputationByLevel = FishingConfig.Instance.GetFishingReputationByLevel(configMaxFishingReputationLevel - 1);
			FishingReputation fishingReputationByLevel2 = FishingConfig.Instance.GetFishingReputationByLevel(configMaxFishingReputationLevel);
			num2 = fishingReputationByLevel2.Exp - fishingReputationByLevel.Exp;
			num -= fishingReputationByLevel.Exp;
		}
		else if (fishingReputationLevelByItemCount >= 1)
		{
			FishingReputation fishingReputationByLevel3 = FishingConfig.Instance.GetFishingReputationByLevel(fishingReputationLevelByItemCount);
			FishingReputation fishingReputationByLevel4 = FishingConfig.Instance.GetFishingReputationByLevel(fishingReputationLevelByItemCount + 1);
			num2 = fishingReputationByLevel4.Exp - fishingReputationByLevel3.Exp;
			num -= fishingReputationByLevel3.Exp;
		}
		float num3 = (float)num / num2;
		GetTexture(0).SetFillAmount((num3 < 1f) ? num3 : 1f);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PrefabTextItem_3692737534_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(fishingReputationLevelByItemCount));
		GetText(2).SetText(num + "/" + num2, true);
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(188);
	}
}
