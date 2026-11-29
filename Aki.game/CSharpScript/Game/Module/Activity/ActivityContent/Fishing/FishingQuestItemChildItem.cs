using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingQuestItemChildItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int TraceItem = 0;

		public const int LockItem = 1;

		public const int NameText = 2;

		public const int StateText = 3;

		public const int Toggle = 4;

		public const int QualityColorItem = 5;

		public const int RedDotItem = 6;

		public const int CircleSprite = 7;

		public const int StarPanelItem = 8;

		public const int TargetText = 9;

		public const int IconItem = 10;

		public const int IconSprite = 11;

		public const int TagItem = 12;

		public const int StarItem = 13;

		public const int RefreshTimeText = 14;

		public const int LockText = 15;

		public const int NightItem = 16;
	}

	public Action<int, UUIExtendToggle, Action>? OnClickTaskCallBack;

	private int EntrustId;

	private readonly List<UUIItem> StarList = new List<UUIItem>();

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		OnAddEventListener();
		((UUIItem)GetSprite(11)).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
	}

	protected override void OnBeforeDestroy()
	{
		OnRemoveEventListener();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool, int?>(EEventName.FishingRefreshQuestView, FishingRefreshQuestView);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<bool, int?>(EEventName.FishingRefreshQuestView, FishingRefreshQuestView);
	}

	private void FishingRefreshQuestView(bool keepSelect, int? i = null)
	{
		if (keepSelect)
		{
			RefreshItem();
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		EntrustId = data;
		RefreshItem();
	}

	public void RefreshItem()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		if (EntrustId == -1)
		{
			ShowNullItem();
			return;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(EntrustId);
		if (!fishingEntrust.HasValue)
		{
			return;
		}
		((UUIItem)GetText(15)).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		FishingEntrust value = fishingEntrust.Value;
		instance.SetLocalTextNew(text, value.Name);
		GetItem(0).SetUIActive(EntrustId == FishingQuestModel.Instance.CurrentTraceEntrust);
		UUIItem? item = GetItem(5);
		Dictionary<int, string>? fishingQuestPoolColorText = FishingDefine.fishingQuestPoolColorText;
		value = fishingEntrust.Value;
		item.SetColor(FColor.FromHex(fishingQuestPoolColorText[value.EntrustPool]));
		value = fishingEntrust.Value;
		if (value.EntrustType != 0)
		{
			value = fishingEntrust.Value;
			if (value.EntrustType != 1)
			{
				value = fishingEntrust.Value;
				if (value.EntrustType == 2)
				{
					((UUIItem)GetText(9)).SetUIActive(false);
				}
				goto IL_01a5;
			}
		}
		value = fishingEntrust.Value;
		Dictionary<int, int> dictionary = value.EntrustTarget();
		int num = 0;
		int num2 = 0;
		foreach (var (itemId, num5) in dictionary)
		{
			int itemCountByItemId = DockyardModel.Instance.GetItemCountByItemId(itemId);
			num += num5;
			num2 += Math.Min(itemCountByItemId, num5);
		}
		GetText(9).SetText($"{num2}/{num}", true);
		goto IL_01a5;
		IL_01a5:
		UUIItem? item2 = GetItem(16);
		value = fishingEntrust.Value;
		item2.SetUIActive(value.IsNight);
		RefreshStateAbout();
	}

	private void RefreshStateAbout()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (EntrustId == -1)
		{
			return;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(EntrustId);
		if (!fishingEntrust.HasValue)
		{
			return;
		}
		FishingEntrust value = fishingEntrust.Value;
		bool flag = value.EntrustPool == 2;
		bool entrustsLockState = FishingQuestModel.Instance.GetEntrustsLockState(EntrustId);
		if (!flag)
		{
			((UUIItem)GetText(3)).SetUIActive(true);
			value = fishingEntrust.Value;
			int star = value.Star;
			RefreshStarCount(star);
			RefreshStateText();
		}
		else
		{
			GetItem(1).SetUIActive(entrustsLockState);
			((UUIItem)GetText(9)).SetUIActive(!entrustsLockState);
			GetItem(6).SetUIActive(false);
			((UUIItem)GetText(3)).SetUIActive(false);
			foreach (UUIItem star2 in StarList)
			{
				star2.SetUIActive(false);
			}
		}
		RefreshTime(flag);
		GetItem(1).SetUIActive(entrustsLockState);
		((UUIItem)GetText(9)).SetUIActive(!entrustsLockState);
	}

	public void RefreshStateText()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		EFishingEntrustState eFishingEntrustState = (FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(EntrustId, out eFishingEntrustState) ? eFishingEntrustState : EFishingEntrustState.UnAcceptable);
		((UUIItem)GetText(3)).SetUIActive(true);
		if ((int)GetExtendToggle(4).GetToggleState() != 1)
		{
			((UUIItem)GetText(3)).SetColor(FColor.FromHex(FishingDefine.fishingStateColorText[(int)eFishingEntrustState]));
		}
		else
		{
			((UUIItem)GetText(3)).SetColor(FColor.FromHex(FishingDefine.fishingSelectStateColorText[(int)eFishingEntrustState]));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), FishingDefine.fishingStateText[(int)eFishingEntrustState]);
		GetItem(6).SetUIActive(eFishingEntrustState == EFishingEntrustState.Deliverable);
	}

	private void ShowNullItem()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(15)).SetUIActive(true);
		((UUIItem)GetText(2)).SetUIActive(false);
		GetItem(0).SetUIActive(false);
		((UUIItem)GetText(3)).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		((UUIItem)GetText(9)).SetUIActive(false);
		((UUIItem)GetText(14)).SetUIActive(false);
		GetItem(16).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(5).SetColor(FColor.FromHex(FishingDefine.fishingQuestPoolColorText[4]));
		foreach (UUIItem star in StarList)
		{
			star.SetUIActive(false);
		}
	}

	private void RefreshStarCount(int count)
	{
		foreach (UUIItem star in StarList)
		{
			star.SetUIActive(false);
		}
		for (int i = 0; i < count; i++)
		{
			UUIItem item = GetItem(8);
			if (i + 1 > StarList.Count)
			{
				UUIItem val = LguiUtil.Instance.CopyItem(GetItem(13), (USceneComponent?)(object)item);
				val.SetUIActive(true);
				StarList.Add(val);
			}
			else
			{
				StarList[i].SetUIActive(true);
			}
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		OnClickTaskCallBack?.Invoke(EntrustId, GetExtendToggle(4), OnUnSelect);
		EFishingEntrustState key = (FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(EntrustId, out key) ? key : EFishingEntrustState.UnAcceptable);
		((UUIItem)GetText(3)).SetColor(FColor.FromHex(FishingDefine.fishingSelectStateColorText[(int)key]));
	}

	public void SelectToggle()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleStateForce((EToggleState)1, false, true, false);
		OnClickTaskCallBack?.Invoke(EntrustId, GetExtendToggle(4), OnUnSelect);
		EFishingEntrustState key = (FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(EntrustId, out key) ? key : EFishingEntrustState.UnAcceptable);
		((UUIItem)GetText(3)).SetColor(FColor.FromHex(FishingDefine.fishingSelectStateColorText[(int)key]));
	}

	private void OnUnSelect()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		EFishingEntrustState key = (FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(EntrustId, out key) ? key : EFishingEntrustState.UnAcceptable);
		((UUIItem)GetText(3)).SetColor(FColor.FromHex(FishingDefine.fishingStateColorText[(int)key]));
	}

	private void RefreshTime(bool isShow)
	{
		if (!isShow)
		{
			((UUIItem)GetText(14)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(14)).SetUIActive(true);
		double nextDayTimeStamp = TimeUtil.Instance.GetNextDayTimeStamp();
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		int num = (int)Math.Ceiling((nextDayTimeStamp - serverTimeStamp) * TimeUtil.Instance.Millisecond / TimeUtil.Instance.Hour);
		if (num <= 1)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "FishingEntrustRefreshRemainTimeInOneHour", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "FishingEntrustRefreshRemainTime", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
	}
}
