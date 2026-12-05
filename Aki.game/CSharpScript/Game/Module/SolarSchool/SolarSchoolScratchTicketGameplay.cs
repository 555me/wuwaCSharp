using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolScratchTicketGameplay : SolarSchoolGameplayBase, ISolarSchoolScratchTicketViewHandler
{
	private static class GameplayState
	{
		public const string OpenView = "OpenView";

		public const string WaitScratch = "WaitScratch";

		public const string PlayReveal = "PlayReveal";

		public const string ShowResult = "ShowResult";
	}

	private SolarSchoolScratchTicketView? View;

	private SolarSchoolScratchTicketData? Data;

	private int PendingIndex = -1;

	private readonly List<SolarSchoolReward> PendingRewards = new List<SolarSchoolReward>();

	protected override void OnGameplayStart()
	{
		Data = SolarSchoolGamePlayModel.Instance.ScratchTicketData.GetCurrentData(GameplayId);
		if (Data == null)
		{
			MarkFailed();
			return;
		}
		AddState("OpenView", EnterOpenView);
		AddState("WaitScratch", EnterWaitScratch);
		AddState("PlayReveal", EnterPlayReveal);
		AddState("ShowResult", EnterShowResult);
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolScratchTicketView, this);
	}

	private void EnterWaitScratch()
	{
	}

	private void EnterPlayReveal()
	{
		if (Data == null || !CheckCellClickable(PendingIndex))
		{
			GotoState("WaitScratch");
			return;
		}
		EScratchTicketRewardType rewardType = Data.DecideRevealType();
		List<ScratchTicketRoundResult> rewardResultList = Data.GetRewardResultList(PendingIndex, rewardType);
		PendingRewards.Clear();
		PendingRewards.AddRange(Data.ApplyReveal(rewardResultList));
		View?.PlayRevealAnim(Data, rewardResultList);
	}

	private void EnterShowResult()
	{
		View?.ShowResult();
		CloseView();
		FinishGameplay();
	}

	private void GiveRewards(List<SolarSchoolReward> rewards)
	{
		if (rewards.Count != 0 && !SolarSchoolRewardCenter.Instance.TryGiveReward(rewards, out string error))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 发奖失败", new ReadOnlySpan<(string, object)>(("error", (object)error)));
		}
	}

	private bool CheckCellClickable(int index)
	{
		if (Data == null)
		{
			return false;
		}
		SolarSchoolScratchTicketCellData cellDataByIndex = Data.GetCellDataByIndex(index);
		if (cellDataByIndex == null || !cellDataByIndex.IsLock())
		{
			return false;
		}
		return !Data.IsFinish;
	}

	private void HandleCostAndReveal(int index)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Data?.Config;
		if (!val.HasValue)
		{
			StartReveal(index);
			return;
		}
		SolarSchoolScratchTicketCo value = val.Value;
		(bool, ESolarSchoolRewardType, int, int) tuple = ReadCost(value.CostId1);
		value = val.Value;
		(bool has, ESolarSchoolRewardType type, int id, int amount) cost2 = ReadCost(value.CostId2);
		if (!tuple.Item1 && !cost2.has)
		{
			StartReveal(index);
		}
		else if (tuple.Item1 && CanConsume(tuple.Item2, tuple.Item3, tuple.Item4))
		{
			Consume(tuple.Item2, tuple.Item3, tuple.Item4);
			StartReveal(index);
		}
		else if (cost2.has && CanConsume(cost2.type, cost2.id, cost2.amount))
		{
			ShowCostItem1Confirm(cost2.type, cost2.id, cost2.amount, () =>
			{
				if (CheckCellClickable(index) && CanConsume(cost2.type, cost2.id, cost2.amount))
				{
					Consume(cost2.type, cost2.id, cost2.amount);
					StartReveal(index);
				}
			});
		}
		else
		{
			ShowCostItem2Confirm();
		}
	}

	private void StartReveal(int index)
	{
		PendingIndex = index;
		GotoState("PlayReveal");
	}

	private (bool has, ESolarSchoolRewardType type, int id, int amount) ReadCost(int costId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable reward = SolarSchoolConfig.Instance.GetReward(costId);
		bool hasValue = reward.HasValue;
		SolarSchoolReward value = reward.Value;
		int rewardType = value.RewardType;
		value = reward.Value;
		int targetId = value.TargetId;
		value = reward.Value;
		return (has: hasValue, type: (ESolarSchoolRewardType)rewardType, id: targetId, amount: value.Value);
	}

	private bool CanConsume(ESolarSchoolRewardType type, int id, int amount)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int num = Math.Abs(amount);
		return type switch
		{
			ESolarSchoolRewardType.PlayerAttr => instance.PlayerData.GetAttr((ESolarSchoolSecondAttr)id) >= num, 
			ESolarSchoolRewardType.Item => instance.InventoryData.GetItemCount(id) >= num, 
			_ => false, 
		};
	}

	private void Consume(ESolarSchoolRewardType type, int id, int amount)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		switch (type)
		{
		case ESolarSchoolRewardType.PlayerAttr:
			instance.PlayerData.AddAttr((ESolarSchoolSecondAttr)id, amount);
			break;
		case ESolarSchoolRewardType.Item:
			instance.AddItem(id, amount);
			break;
		}
	}

	private void ShowCostItem1Confirm(ESolarSchoolRewardType type, int id, int amount, Action onConfirm)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolScratchTicketCo value = SolarSchoolConfig.Instance.GetScratchTicket(SolarSchoolGamePlayModel.Instance.ScratchTicketData.CurrentRoundId).Value;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)value.CostItem1ConfirmId);
		confirmBoxDataNew.SetTextArgs((-1 * amount).ToString());
		confirmBoxDataNew.FunctionMap[2] = onConfirm;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ShowCostItem2Confirm()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolScratchTicketCo value = SolarSchoolConfig.Instance.GetScratchTicket(SolarSchoolGamePlayModel.Instance.ScratchTicketData.CurrentRoundId).Value;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)value.CostItem2ConfirmId);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public SolarSchoolScratchTicketData? GetData()
	{
		return Data;
	}

	public void OnViewReady(SolarSchoolScratchTicketView view)
	{
		View = view;
		GotoState("WaitScratch");
		FinishActionEarly();
	}

	public void OnCellClicked(int index)
	{
		if (CheckCellClickable(index))
		{
			HandleCostAndReveal(index);
		}
	}

	public void OnRevealAnimFinished()
	{
		GiveRewards(PendingRewards);
		PendingRewards.Clear();
		if (Data != null && Data.IsFinish)
		{
			GotoState("ShowResult");
		}
		else
		{
			GotoState("WaitScratch");
		}
	}

	public void OnRequestClose()
	{
		CloseView();
		FinishGameplay();
	}

	public void OnViewClosed()
	{
		View = null;
		FinishGameplay();
	}

	private void CloseView()
	{
		if (View == null)
		{
			CloseOpeningView(EUiViewName.SolarSchoolScratchTicketView);
			return;
		}
		SolarSchoolScratchTicketView? view = View;
		View = null;
		view.CloseMe();
	}
}
