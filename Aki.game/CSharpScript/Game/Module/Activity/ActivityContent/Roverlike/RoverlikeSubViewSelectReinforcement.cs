using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSubViewSelectReinforcement : RoverlikeActionSubViewBase
{
	private class EComponents
	{
		public const int ReinforcementLayout = 0;

		public const int ItemReinforcement = 1;

		public const int BtnConfirm = 2;

		public const int BtnRefresh = 3;

		public const int TxtRefreshCost = 4;

		public const int TexRole = 5;
	}

	private GenericLayout<RoverlikeReinforcementCardItem, IRoverlikeReinforcementItemData>? ReinforcementLayout;

	private ButtonItem? RefreshBtn;

	private RoverlikeChooseData? ChooseData;

	private int SelectedEntryIndex = -1;

	public override ERoverActionSubViewType SubViewType => ERoverActionSubViewType.SelectReinforcement;

	public override string ResourceId => "UiItem_RoverlikeRoleBuffSelect";

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ReinforcementLayout = new GenericLayout<RoverlikeReinforcementCardItem, IRoverlikeReinforcementItemData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateReinforcementItem);
		RefreshBtn = new ButtonItem(GetItem(3));
		RefreshBtn.SetFunction((int _) =>
		{
			OnRefreshClick();
		});
	}

	protected override void OnBeforeDestroy()
	{
		ChooseData = null;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnCurrencyChange);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, OnCurrencyChange);
	}

	private void OnConfirmClick()
	{
		TryInteractAction(() =>
		{
			if (SelectedEntryIndex >= 0 && ChooseData != null)
			{
				RoverlikeGainEntry roverlikeGainEntry = ChooseData.Entries[SelectedEntryIndex];
				if (roverlikeGainEntry != null)
				{
					RoverlikeController.Instance.RoverRogueChooseDataResultRequest(ChooseData.BindId, roverlikeGainEntry.IncId);
				}
			}
		});
	}

	private void OnRefreshClick()
	{
		TryInteractAction(() =>
		{
			if (ChooseData != null)
			{
				if (!ChooseData.CanRefresh())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_InsufficientFund");
				}
				else
				{
					RoverlikeController.Instance.RoverRogueRefreshGainRequest(ChooseData.BindId);
				}
			}
		});
	}

	private void OnReinforcementItemSelect(IRoverlikeReinforcementItemData data)
	{
		if (ChooseData != null)
		{
			int num = ChooseData.Entries.FindIndex((RoverlikeGainEntry entry) => entry.IncId == data.IncId);
			if (num >= 0 && num != SelectedEntryIndex)
			{
				SelectedEntryIndex = num;
				RefreshReinforcementSelection();
			}
		}
	}

	private RoverlikeReinforcementCardItem CreateReinforcementItem()
	{
		RoverlikeReinforcementCardItem roverlikeReinforcementCardItem = new RoverlikeReinforcementCardItem();
		roverlikeReinforcementCardItem.BindOnItemSelect(OnReinforcementItemSelect);
		return roverlikeReinforcementCardItem;
	}

	private void RefreshReinforcementLayout()
	{
		if (ChooseData == null)
		{
			return;
		}
		List<IRoverlikeReinforcementItemData> list = new List<IRoverlikeReinforcementItemData>();
		foreach (RoverlikeGainEntry entry in ChooseData.Entries)
		{
			RoverlikeReinforcementItemData item = new RoverlikeReinforcementItemData
			{
				ConfigId = entry.ConfigId,
				IncId = entry.IncId
			};
			list.Add(item);
		}
		ReinforcementLayout.RefreshByData(list, OnReinforcementLayoutRefreshed, playGridAnim: true);
	}

	private void OnReinforcementLayoutRefreshed()
	{
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoverlikeSelectReinforcement");
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
	}

	private void RefreshReinforcementSelection()
	{
		ReinforcementLayout.SelectGridProxy(SelectedEntryIndex);
		RefreshButton();
	}

	private void RefreshButton()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(SelectedEntryIndex >= 0);
		bool flag = ChooseData.EnableRefresh();
		GetItem(3).SetUIActive(flag);
		if (flag)
		{
			UUIText text = GetText(4);
			RefreshBtn?.SetEnableClick(ChooseData.HasRefreshTime());
			RefreshBtn?.SetLocalTextNew("RoverRogue_RefreshCount", ChooseData.UseTime, ChooseData.MaxTime);
			LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_RefreshCost", new _003C_003Ez__ReadOnlySingleElementList<object>(ChooseData.RefreshCost));
			bool flag2 = !ChooseData.HasRefreshCost();
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
	}

	private void RefreshRoleInfo()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int mainRoleId = RoverlikeModel.Instance.GetMainRoleId();
		Nullable val = RoleModel.Instance.GetRoleDataById(mainRoleId)?.GetRoleConfig();
		if (val.HasValue)
		{
			RoleInfo value = val.Value;
			SetTextureShowUntilLoaded(value.FormationRoleCard, GetTexture(5));
		}
	}

	private void OnCurrencyChange(int itemId)
	{
		if (itemId == RoverlikeModel.Instance.GoldItemId)
		{
			RefreshButton();
		}
	}

	public override void OnRefreshSubView()
	{
		int bindId = (int)OpenParam;
		RoverlikeChooseData roverlikeChooseData = RoverlikeModel.Instance.ActionData?.GetChooseDataByBindId(bindId);
		if (roverlikeChooseData != null && roverlikeChooseData.Entries.Count != 0)
		{
			ChooseData = roverlikeChooseData;
			SelectedEntryIndex = -1;
			RefreshReinforcementLayout();
			RefreshRoleInfo();
			RefreshButton();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0 || !int.TryParse(configParams[0], out var result))
		{
			return null;
		}
		UUIItem val = ReinforcementLayout?.GetLayoutItemByIndex(result)?.GetGuideUiItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
