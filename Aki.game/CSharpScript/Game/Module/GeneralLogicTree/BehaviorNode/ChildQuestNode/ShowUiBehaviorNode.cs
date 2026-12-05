using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class ShowUiBehaviorNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	private IShowUi? UiType;

	private bool KeepUiOpen;

	private List<int> ItemIdsSnapshot = new List<int>();

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		IShowUiCondition val2 = (IShowUiCondition)(object)((condition is IShowUiCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		UiType = val2.UiType;
		KeepUiOpen = val2.KeepUiOpen == true;
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UiType = null;
		KeepUiOpen = false;
	}

	protected override void OnNodeActive()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		base.OnNodeActive();
		if (KeepUiOpen && (int)UiType.Type == 1)
		{
			RoguelikeController.Instance.OpenBuffSelectViewByIdAsync(((IRogueAbilitySelect)UiType).BindId);
		}
	}

	protected override void AddEventsOnChildQuestStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		base.AddEventsOnChildQuestStart();
		if ((int)UiType.Type == 0)
		{
			EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnViewDone);
		}
		if ((int)UiType.Type == 11)
		{
			EventSystem.Instance.Add<int, int>(EEventName.NotifyBtCiacconaChapterFinish, OnCiacconaChapterFinish);
		}
		if ((int)UiType.Type == 12)
		{
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnItemObtainViewClose);
			EventSystem.Instance.Add(EEventName.OnShowRewardView, (Action)OnRewardViewShow);
		}
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		base.RemoveEventsOnChildQuestEnd();
		if ((int)UiType.Type == 0)
		{
			EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnViewDone);
		}
		if ((int)UiType.Type == 11)
		{
			EventSystem.Instance.Remove<int, int>(EEventName.NotifyBtCiacconaChapterFinish, OnCiacconaChapterFinish);
		}
		if ((int)UiType.Type == 12)
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnItemObtainViewClose);
			EventSystem.Instance.Remove(EEventName.OnShowRewardView, (Action)OnRewardViewShow);
			ItemIdsSnapshot = new List<int>();
		}
	}

	private void OnViewDone()
	{
		SubmitNode();
	}

	private void OnCiacconaChapterFinish(int chapterId, int subEndingId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = ((ICiacconaAvgBoard)UiType).EndingId.GetValueOrDefault();
		if (subEndingId == valueOrDefault || valueOrDefault == 0)
		{
			SubmitNode();
		}
	}

	private void OnRewardViewShow()
	{
		List<RewardItemData>? obj = (ItemRewardModel.Instance?.GetCurrentRewardData())?.GetItemList() ?? new List<RewardItemData>();
		ItemIdsSnapshot.Clear();
		foreach (RewardItemData item in obj)
		{
			ItemIdsSnapshot.Add(item.ConfigId);
		}
	}

	private void OnItemObtainViewClose(EUiViewName viewName, int viewId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (viewName != EUiViewName.QuestRewardView)
		{
			return;
		}
		IItemObtain val = (IItemObtain)UiType;
		if (val.ItemIds != null && val.ItemIds.Count > 0)
		{
			foreach (int itemId in val.ItemIds)
			{
				if (!ItemIdsSnapshot.Contains(itemId))
				{
					return;
				}
			}
		}
		SubmitNode();
	}
}
