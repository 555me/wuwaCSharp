using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkScoreRewardItem : UiPanelBase
{
	private class EComponents
	{
		public const int Button = 0;

		public const int TxtScore = 1;

		public const int RedDot = 2;
	}

	private int CurrentEnergy = -1;

	private readonly int MaxEnergy;

	protected readonly DreamLinkData Data;

	public DreamLinkScoreRewardItem(DreamLinkData data)
	{
		Data = data;
		MaxEnergy = Data.MaxEnergy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeCurrencyUpdate, (Action)OnDreamLinkRewardRefresh);
		RefreshPerformance();
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeCurrencyUpdate, (Action)OnDreamLinkRewardRefresh);
	}

	private void OnDreamLinkRewardRefresh()
	{
		RefreshPerformance();
	}

	public void RefreshPerformance()
	{
		int energyItemCount = Data.GetEnergyItemCount();
		if (CurrentEnergy != energyItemCount)
		{
			CurrentEnergy = energyItemCount;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "DreamLink_Reward_Ins_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { CurrentEnergy, MaxEnergy }));
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(Data.CheckHasEnergyReward());
		}
	}

	private void OnClickedButton()
	{
		Data.SaveFirstCheckRedDotState(5);
		UiManager.Instance.OpenView(EUiViewName.DreamLinkRewardViewEnergy);
	}
}
