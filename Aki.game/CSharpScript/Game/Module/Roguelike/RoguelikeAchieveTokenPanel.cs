using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveTokenPanel : UiPanelBase
{
	private class ERoguelikeAchieveTokenPanelComponents
	{
		public const int TokenPanel = 0;

		public const int BtnDetail = 1;

		public const int TxtValue = 2;

		public const int BuffLayout = 3;

		public const int TokenDetailGridItem = 4;

		public const int PnlMore = 5;
	}

	private GenericLayout<RoguelikeAchieveSmallTokenGrid, RogueGainEntry>? TokenDetailLayout;

	private RogueArchiveInfoData? CurrentArchiveInfoData;

	private RoguelikeAchieveViewModel? Vm;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		num2++;
		span[num2] = (5, typeof(UUIItem));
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
		Func<RoguelikeAchieveSmallTokenGrid> gridProxyCreateFunction = CreateTokenDetailGrid;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		TokenDetailLayout = new GenericLayout<RoguelikeAchieveSmallTokenGrid, RogueGainEntry>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		SetUiActive(visibility: false);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		RefreshTokenDetailLayout(new List<RogueGainEntry>());
	}

	protected override void OnBeforeDestroy()
	{
		TokenDetailLayout = null;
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
		List<RogueGainEntry> sortedBuffEntryList = GetSortedBuffEntryList(roguelikeInfo.BuffEntryList);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(Vm != null);
		}
		GetText(2).SetText(sortedBuffEntryList.Count.ToString(), true);
		GetItem(5).SetUIActive(sortedBuffEntryList.Count > 8);
		RefreshTokenDetailLayout(sortedBuffEntryList);
		SetUiActive(visibility: true);
	}

	private void OnBtnDetailClick()
	{
		if (CurrentArchiveInfoData?.RoguelikeInfo != null)
		{
			RoguelikeController.Instance.OpenRogueInfoView(CurrentArchiveInfoData.RoguelikeInfo, checkLimit: false, showCurrency: false, ERogueInfoViewPage.Token);
		}
	}

	private RoguelikeAchieveSmallTokenGrid CreateTokenDetailGrid()
	{
		return new RoguelikeAchieveSmallTokenGrid();
	}

	private void RefreshTokenDetailLayout(List<RogueGainEntry> dataList)
	{
		TokenDetailLayout?.RefreshByData(dataList);
	}

	private List<RogueGainEntry> GetSortedBuffEntryList(List<RogueGainEntry> dataList)
	{
		List<RogueGainEntry> list = new List<RogueGainEntry>(dataList);
		list.Sort(SortBuffEntry);
		return list;
	}

	private int SortBuffEntry(RogueGainEntry a, RogueGainEntry b)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		int? num;
		RogueBuffPool valueOrDefault;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable rogueBuffConfig = instance.GetRogueBuffConfig(a.ConfigId);
			if (!rogueBuffConfig.HasValue)
			{
				num = null;
			}
			else
			{
				valueOrDefault = rogueBuffConfig.GetValueOrDefault();
				num = valueOrDefault.Quality;
			}
		}
		int? num2 = num;
		RoguelikeConfig instance2 = RoguelikeConfig.Instance;
		int? num3;
		if (instance2 == null)
		{
			num3 = null;
		}
		else
		{
			Nullable rogueBuffConfig = instance2.GetRogueBuffConfig(b.ConfigId);
			if (!rogueBuffConfig.HasValue)
			{
				num3 = null;
			}
			else
			{
				valueOrDefault = rogueBuffConfig.GetValueOrDefault();
				num3 = valueOrDefault.Quality;
			}
		}
		int? num4 = num3;
		if (!num2.HasValue || !num4.HasValue)
		{
			return 0;
		}
		return num4.Value - num2.Value;
	}
}
