using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSubViewSelectBlessing : RoverlikeActionSubViewBase
{
	private class EComponents
	{
		public const int BlessingLayout = 0;

		public const int ItemBlessing = 1;

		public const int BtnConfirm = 2;

		public const int BtnRefresh = 3;

		public const int TxtRefreshCost = 4;

		public const int TexRole = 5;

		public const int TxtRoleName = 6;
	}

	private GenericLayout<RoverlikeBlessingCardItem, IRoverlikeBlessingItemData>? BlessingCardLayout;

	private RoverlikeChooseData? ChooseData;

	private ButtonItem? ButtonRefresh;

	private int SelectedEntryIndex = -1;

	private bool HasPlayedVoice;

	public override ERoverActionSubViewType SubViewType => ERoverActionSubViewType.SelectBlessing;

	public override string ResourceId => "UiItem_RoverlikeBlessingSelect";

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		BlessingCardLayout = new GenericLayout<RoverlikeBlessingCardItem, IRoverlikeBlessingItemData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateBlessingItem);
		ButtonRefresh = new ButtonItem(GetItem(3));
		ButtonRefresh.SetFunction((int _) =>
		{
			OnBtnRefreshClick();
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

	private void OnBtnConfirmClick()
	{
		TryInteractAction(() =>
		{
			if (SelectedEntryIndex >= 0 && ChooseData != null)
			{
				RoverlikeGainEntry roverlikeGainEntry = ChooseData.Entries[SelectedEntryIndex];
				if (roverlikeGainEntry != null)
				{
					RoverlikeGainEntry roverlikeGainEntry2 = RoverlikeModel.Instance.InstanceData?.GetSameSlotIdBless(roverlikeGainEntry.ConfigId);
					if (roverlikeGainEntry2 != null)
					{
						OpenBlessingReplaceView(roverlikeGainEntry2.ConfigId, roverlikeGainEntry);
					}
					else
					{
						RoverlikeController.Instance.RoverRogueChooseDataResultRequest(ChooseData.BindId, roverlikeGainEntry.IncId);
					}
				}
			}
		});
	}

	private void OnBtnRefreshClick()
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

	private void OnBlessingItemSelect(IRoverlikeBlessingItemData data)
	{
		if (ChooseData != null)
		{
			int num = ChooseData.Entries.FindIndex((RoverlikeGainEntry entry) => entry.IncId == data.IncId);
			if (num >= 0 && num != SelectedEntryIndex)
			{
				SelectedEntryIndex = num;
				RefreshBlessingSelection();
			}
		}
	}

	private void OpenBlessingReplaceView(int curBlessConfigId, RoverlikeGainEntry newEntry)
	{
		RoverlikeBlessingReplaceParam param = new RoverlikeBlessingReplaceParam
		{
			CurBlessId = curBlessConfigId,
			NewBlessId = newEntry.ConfigId,
			Type = ERoverlikeBlessingReplaceType.Replace,
			OnConfirm = () =>
			{
				RoverlikeController.Instance.RoverRogueChooseDataResultRequest(ChooseData.BindId, newEntry.IncId);
			}
		};
		UiManager.Instance.OpenView(EUiViewName.RoverlikeBlessingReplaceView, param);
	}

	private RoverlikeBlessingCardItem CreateBlessingItem()
	{
		RoverlikeBlessingCardItem roverlikeBlessingCardItem = new RoverlikeBlessingCardItem();
		roverlikeBlessingCardItem.BindOnItemSelect(OnBlessingItemSelect);
		return roverlikeBlessingCardItem;
	}

	private void RefreshBlessingLayout(List<IRoverlikeBlessingItemData> dataList)
	{
		BlessingCardLayout.RefreshByData(dataList, OnBlessingLayoutRefreshed, playGridAnim: true);
	}

	private void OnBlessingLayoutRefreshed()
	{
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "RoverlikeSelectBlessing");
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
	}

	private void RefreshBlessingSelection()
	{
		BlessingCardLayout.SelectGridProxy(SelectedEntryIndex);
		RefreshButton();
		RefreshSlotHighlight();
	}

	private void RefreshSlotHighlight()
	{
		RoverlikeBattleTopPanel roverlikeBattleTopPanel = RoverlikeModel.Instance.ActionSubViewManager?.GetActionTopPanel();
		if (roverlikeBattleTopPanel == null)
		{
			return;
		}
		if (SelectedEntryIndex >= 0 && ChooseData != null)
		{
			RoverlikeGainEntry roverlikeGainEntry = ChooseData.Entries[SelectedEntryIndex];
			if (roverlikeGainEntry != null)
			{
				roverlikeBattleTopPanel.SetHighlightByBlessId(roverlikeGainEntry.ConfigId);
				return;
			}
		}
		roverlikeBattleTopPanel.ClearHighlight();
	}

	private void RefreshRoleInfo()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (ChooseData == null || ChooseData.Entries.Count == 0)
		{
			return;
		}
		RoverlikeGainEntry roverlikeGainEntry = ChooseData.Entries[0];
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(roverlikeGainEntry.ConfigId);
		if (!blessConfig.HasValue)
		{
			return;
		}
		RoverlikeConfig instance = RoverlikeConfig.Instance;
		RoverRogueBless value = blessConfig.Value;
		Nullable blessRoleConfig = instance.GetBlessRoleConfig(value.BlessRoleId);
		if (!blessRoleConfig.HasValue)
		{
			return;
		}
		RoverRogueBlessRole value2 = blessRoleConfig.Value;
		SetTextureShowUntilLoaded(value2.Stand, GetTexture(5));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(6);
		value2 = blessRoleConfig.Value;
		instance2.SetLocalTextNew(text, value2.BlessSelectDesc);
		if (!HasPlayedVoice)
		{
			HasPlayedVoice = true;
			RoverlikeInstanceData? instanceData = RoverlikeModel.Instance.InstanceData;
			if (instanceData != null)
			{
				value = blessConfig.Value;
				instanceData.PlayBlessRoleVoice(value.BlessRoleId);
			}
		}
	}

	private void RefreshButton()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(SelectedEntryIndex >= 0);
		bool flag = ChooseData.EnableRefresh();
		GetItem(3).SetUIActive(flag);
		if (flag)
		{
			UUIText text = GetText(4);
			bool enableClick = ChooseData.HasRefreshTime();
			bool flag2 = ChooseData.HasRefreshCost();
			ButtonRefresh?.SetEnableClick(enableClick);
			ButtonRefresh?.SetLocalTextNew("RoverRogue_RefreshCount", ChooseData.UseTime, ChooseData.MaxTime);
			LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_RefreshCost", new _003C_003Ez__ReadOnlySingleElementList<object>(ChooseData.RefreshCost));
			bool flag3 = !flag2;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag3, ref val);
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
		if (roverlikeChooseData == null || roverlikeChooseData.Entries.Count == 0)
		{
			return;
		}
		ChooseData = roverlikeChooseData;
		SelectedEntryIndex = -1;
		List<IRoverlikeBlessingItemData> list = new List<IRoverlikeBlessingItemData>();
		foreach (RoverlikeGainEntry entry in ChooseData.Entries)
		{
			RoverlikeGainEntry roverlikeGainEntry = RoverlikeModel.Instance.InstanceData?.GetSameSlotIdBless(entry.ConfigId);
			RoverlikeBlessingItemData item = new RoverlikeBlessingItemData
			{
				BlessId = entry.ConfigId,
				IncId = entry.IncId,
				CheckSameSlot = true,
				ShowRecommend = (roverlikeGainEntry == null)
			};
			list.Add(item);
		}
		RefreshBlessingLayout(list);
		RefreshRoleInfo();
		RefreshButton();
		RefreshSlotHighlight();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0 || !int.TryParse(configParams[0], out var result))
		{
			return null;
		}
		UUIItem val = BlessingCardLayout?.GetLayoutItemByIndex(result)?.GetGuideUiItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
