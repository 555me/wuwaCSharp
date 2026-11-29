using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BattlePassUnlockView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		ItemGrid,
		TxtTitle,
		PrimaryPic,
		HighPic,
		BtnClose,
		TxtTip
	}

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardGridView;

	private List<TItem>? RewardList = new List<TItem>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnClose));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BattlePassMainViewHide, (Action)OnMainViewHide);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BattlePassMainViewHide, (Action)OnMainViewHide);
	}

	private void OnMainViewHide()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		EBattlePassUnlockType eBattlePassUnlockType = (EBattlePassUnlockType)OpenParam;
		RewardList = new List<TItem>();
		BattlePassConfig.Instance.GetBattlePassUnlockReward(eBattlePassUnlockType, RewardList);
		RewardGridView = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateRewardItem);
		RewardGridView.RefreshByData(RewardList);
		BattlePassUnlockPop value = BattlePassConfig.Instance.GetBattlePassUnlock((int)eBattlePassUnlockType).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.UnlockTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.UnlockText);
		GetItem(2).SetUIActive(eBattlePassUnlockType == EBattlePassUnlockType.Primary);
		GetItem(3).SetUIActive(eBattlePassUnlockType != EBattlePassUnlockType.Primary);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	protected override void OnBeforeDestroy()
	{
		RewardList.Clear();
		RewardList = null;
		RewardGridView = null;
		if ((EBattlePassUnlockType)OpenParam == EBattlePassUnlockType.Primary)
		{
			EventSystem.Instance.Emit(EEventName.BattlePassFirstUnlockAnime);
		}
		else
		{
			BattlePassController.Instance.PopHighUnlockReward();
		}
	}

	private void OnBtnClose()
	{
		CloseMe();
	}
}
