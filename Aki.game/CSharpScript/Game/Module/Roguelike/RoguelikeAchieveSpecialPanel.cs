using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveSpecialPanel : UiPanelBase
{
	private class ERoguelikeAchieveSpecialPanelComponents
	{
		public const int SpecialPanel = 0;

		public const int BtnDetail = 1;

		public const int TxtValue = 2;

		public const int TokenLayout = 3;

		public const int TokenItem = 4;
	}

	private GenericLayout<RoguelikeAchieveSpecialItem, IRoguelikeAchieveTokenItemData>? SpecialItemLayout;

	private RogueArchiveInfoData? CurrentArchiveInfoData;

	private RoguelikeAchieveViewModel? Vm;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnDetailClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		Func<RoguelikeAchieveSpecialItem> gridProxyCreateFunction = CreateTokenItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		SpecialItemLayout = new GenericLayout<RoguelikeAchieveSpecialItem, IRoguelikeAchieveTokenItemData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		SetUiActive(visibility: false);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		RefreshSpecialItemLayout(new List<IRoguelikeAchieveTokenItemData>());
	}

	protected override void OnBeforeDestroy()
	{
		SpecialItemLayout = null;
		CurrentArchiveInfoData = null;
		Vm = null;
	}

	public void SetViewModel(RoguelikeAchieveViewModel vm)
	{
		Vm = vm;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(CurrentArchiveInfoData != null);
		}
	}

	public void Refresh(RogueArchiveInfoData? archiveInfoData)
	{
		CurrentArchiveInfoData = archiveInfoData;
		if (archiveInfoData == null || !archiveInfoData.HasData)
		{
			SetUiActive(visibility: false);
			return;
		}
		RoguelikeInfo roguelikeInfo = archiveInfoData.RoguelikeInfo;
		List<IRoguelikeAchieveTokenItemData> specialItemDataList = GetSpecialItemDataList(roguelikeInfo.SpecialEntryList);
		SetUiActive(visibility: true);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(Vm != null);
		}
		GetText(2).SetText(specialItemDataList.Count.ToString(), true);
		RefreshSpecialItemLayout(specialItemDataList);
	}

	private void OnBtnDetailClick()
	{
		if (CurrentArchiveInfoData?.RoguelikeInfo != null)
		{
			RoguelikeController.Instance.OpenRogueInfoView(CurrentArchiveInfoData.RoguelikeInfo, checkLimit: false, showCurrency: false, ERogueInfoViewPage.Special);
		}
	}

	private RoguelikeAchieveSpecialItem CreateTokenItem()
	{
		return new RoguelikeAchieveSpecialItem();
	}

	private void RefreshSpecialItemLayout(List<IRoguelikeAchieveTokenItemData> dataList)
	{
		SpecialItemLayout?.RefreshByData(dataList);
	}

	private List<IRoguelikeAchieveTokenItemData> GetSpecialItemDataList(List<RogueGainEntry> specialEntryList)
	{
		List<IRoguelikeAchieveTokenItemData> list = new List<IRoguelikeAchieveTokenItemData>();
		foreach (RogueGainEntry specialEntry in specialEntryList)
		{
			list.Add(new RoguelikeAchieveTokenItemData
			{
				GainEntry = specialEntry
			});
		}
		list.Sort(SortSpecialItem);
		return list;
	}

	private int SortSpecialItem(IRoguelikeAchieveTokenItemData a, IRoguelikeAchieveTokenItemData b)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoguelikeConfig.Instance?.GetRoguelikeSpecialConfig(a.GainEntry.ConfigId);
		Nullable val2 = RoguelikeConfig.Instance?.GetRoguelikeSpecialConfig(b.GainEntry.ConfigId);
		Nullable val3;
		RougeMiraclecreation value;
		if (!val.HasValue)
		{
			val3 = null;
		}
		else
		{
			RoguelikeConfig instance = RoguelikeConfig.Instance;
			value = val.Value;
			val3 = instance.GetRoguelikeMiraclecreationColorConfig(value.ColorType);
		}
		Nullable val4 = val3;
		Nullable val5;
		if (!val2.HasValue)
		{
			val5 = null;
		}
		else
		{
			RoguelikeConfig instance2 = RoguelikeConfig.Instance;
			value = val2.Value;
			val5 = instance2.GetRoguelikeMiraclecreationColorConfig(value.ColorType);
		}
		Nullable val6 = val5;
		int num;
		RougeMiraclecreationColor valueOrDefault;
		if (!val4.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = val4.GetValueOrDefault();
			num = valueOrDefault.Sort;
		}
		int num2 = num;
		int num3;
		if (!val6.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = val6.GetValueOrDefault();
			num3 = valueOrDefault.Sort;
		}
		return num3 - num2;
	}
}
