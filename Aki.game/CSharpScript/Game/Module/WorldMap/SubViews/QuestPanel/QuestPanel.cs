using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.QuestPanel;

public class QuestPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int QuestPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestPanel questPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questPanel.RewardItemsView = new RewardItemBar();
					questPanel.RewardItemsView.SkipDestroyActor = true;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((WorldMapSecondaryUiLayoutA)questPanel).OnBeforeStartAsync(),
						questPanel.RewardItemsView.CreateThenShowByActorAsync(((UActorComponent)questPanel.GetItem(8)).GetOwner(), true)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string QUEST_CONDITION_KEY = "questCondition";

	private CommonItemSmallItemGrid[]? RewardItemList;

	private List<TItem>? QuestRewardList;

	private bool IsQuestTracked;

	private int QuestId;

	private int QuestBehaviorId;

	private TaskMarkItem? SelectedMarkItem;

	private RewardItemBar? RewardItemsView;

	private TipsListView? ConditionTipsView;

	public override string GetResourceId()
	{
		return "UiView_Task_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		QuestRewardList = new List<TItem>();
		RewardItemList = Array.Empty<CommonItemSmallItemGrid>();
		ConditionTipsView = new TipsListView();
		ConditionTipsView?.Initialize((UUILayoutBase)(object)GetVerticalLayout(5));
		base.OnStart();
	}

	protected override void OnBeforeDestroy()
	{
		if (RewardItemList != null)
		{
			CommonItemSmallItemGrid[] rewardItemList = RewardItemList;
			foreach (CommonItemSmallItemGrid child in rewardItemList)
			{
				AddChild(child);
			}
			RewardItemList = Array.Empty<CommonItemSmallItemGrid>();
		}
		RewardItemsView?.Destroy();
		ConditionTipsView?.Clear();
		base.OnBeforeDestroy();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (param.Length != 0 && param[0] is TaskMarkItem taskMarkItem)
		{
			bool flag = (int)taskMarkItem.BtType.GetValueOrDefault() == 1 || (int)taskMarkItem.BtType.GetValueOrDefault() == 5;
			QuestId = (flag ? taskMarkItem.TreeConfigId : 0);
			QuestBehaviorId = taskMarkItem.NodeId;
			SelectedMarkItem = taskMarkItem;
			LayoutContext.MarkItem = taskMarkItem;
			UpdateQuestInfo();
			UpdateTrackButton();
			WorldMapSecondaryUiLayoutHelper.UpdateIcon(LayoutContext);
			UpdateRightDownIconActive();
			bool flag2 = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag2);
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		ConditionTipsView?.Clear();
	}

	public override UUIItem? GetGuideFocusUiItem()
	{
		UUIButtonComponent? button = GetButton(29);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	private void UpdateQuestInfo()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		QuestNewModel instance = QuestNewModel.Instance;
		Quest? quest = instance.GetQuest(QuestId);
		string questName = instance.GetQuestName(QuestId);
		int valueOrDefault = (SelectedMarkItem?.InstanceDungeonId).GetValueOrDefault();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(valueOrDefault);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault2 = config.GetValueOrDefault();
			num = valueOrDefault2.RelatedQuestId;
		}
		int num2 = num;
		IQuest val = ((num2 != 0) ? instance.GetQuestConfig(num2) : null);
		if (quest != null && !string.IsNullOrEmpty(questName))
		{
			GetText(1).SetText(questName, true);
			GetText(4).SetText(instance.GetQuestDetails(QuestId), true);
		}
		else if (val != null)
		{
			GetText(1).ShowTextNew(val.TidName);
			GetText(4).ShowTextNew(val.TidDesc);
		}
		else
		{
			GetText(1).SetText(instance.GetQuestNameFromConfig(QuestId), true);
			GetText(4).SetText(instance.GetQuestDetailsFromConfig(QuestId), true);
		}
		if (QuestBehaviorId == 0)
		{
			RewardItemsView.SetUiActive(visibility: false);
			return;
		}
		RewardItemsView?.SetUiActive(visibility: true);
		UpdateDetailsBehavior(QuestId, QuestBehaviorId);
		UpdateDetailsRewards();
	}

	protected override void OnTrackBtnClick(int index)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		CheckAndShowCrossMapTips(SelectedMarkItem);
		Nullable config = InstanceDungeonConfig.Instance.GetConfig((SelectedMarkItem?.InstanceDungeonId).GetValueOrDefault());
		if (QuestBehaviorId != 0)
		{
			int questId = QuestId;
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.RelatedQuestId;
			}
			int num2 = num;
			if (num2 != 0)
			{
				questId = num2;
			}
			QuestNewController.Instance?.RequestTrackQuest(questId, !IsQuestTracked, ERequestTrackOperate.Manual, ESetTrackReason.None, () =>
			{
				UpdateTrackButton();
				Close();
			});
		}
		else
		{
			MapController.Instance?.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = EMarkType.Quest,
				MarkId = (SelectedMarkItem?.MarkId ?? 0),
				Track = !IsQuestTracked
			});
			IsQuestTracked = !IsQuestTracked;
			Close();
		}
	}

	private void UpdateDetailsBehavior(int questId, int nodeId)
	{
		Quest quest = QuestNewModel.Instance?.GetQuest(questId);
		if (quest != null)
		{
			string rightText = GeneralLogicTreeController.Instance?.GetNodeTrackText(quest.TreeId.GetValueOrDefault(), nodeId) ?? "";
			InstanceDungeonCostTip instanceDungeonCostTip = ConditionTipsView?.AddItemByKey("questCondition");
			instanceDungeonCostTip?.SetHelpButtonVisible(visible: false);
			instanceDungeonCostTip?.SetLeftText(ConfigMultiTextLang.GetLocalTextNew("TowerProcess", (string)null) ?? "");
			instanceDungeonCostTip?.SetRightText(rightText);
		}
	}

	private bool NeedShowReward()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (SelectedMarkItem != null && (int)SelectedMarkItem.BtType.GetValueOrDefault() == 5)
		{
			return false;
		}
		return true;
	}

	private void UpdateDetailsRewards()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		QuestRewardList = new List<TItem>();
		QuestNewModel instance = QuestNewModel.Instance;
		List<TItem> list = instance.GetDisplayRewardCommonInfo(QuestId) ?? instance.GetDisplayRewardCommonInfoFromQuestConfig(QuestId);
		if (list == null || !NeedShowReward())
		{
			UUIItem val = ((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
			return;
		}
		QuestRewardList = list;
		UUIItem val2 = ((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp.Get();
		if (val2 != null)
		{
			val2.SetUIActive(true);
		}
		RewardItemsView.RebuildRewardsByData(QuestRewardList);
	}

	private void UpdateTrackButton()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (QuestBehaviorId != 0)
		{
			Nullable val = InstanceDungeonConfig.Instance?.GetConfig((SelectedMarkItem?.InstanceDungeonId).GetValueOrDefault());
			int num;
			if (!val.HasValue)
			{
				num = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = val.GetValueOrDefault();
				num = valueOrDefault.RelatedQuestId;
			}
			int num2 = num;
			if (num2 != 0)
			{
				IsQuestTracked = QuestNewModel.Instance?.IsTrackingQuest(num2) ?? false;
			}
			else
			{
				IsQuestTracked = QuestNewModel.Instance?.IsTrackingQuest(QuestId) ?? false;
			}
		}
		else
		{
			int num3 = SelectedMarkItem?.MarkId ?? 0;
			TrackMapMarkParams trackMapMarkParams = MapModel.Instance?.GetCurTrackMark();
			if (trackMapMarkParams == null)
			{
				IsQuestTracked = false;
			}
			else
			{
				IsQuestTracked = trackMapMarkParams.MarkId == num3;
			}
		}
		string textId = TextConfig.Instance?.GetTextContentIdById(IsQuestTracked ? "InstanceDungeonEntranceCancelTrack" : "InstanceDungeonEntranceTrack");
		LayoutContext?.SetConfirmBtnText(textId);
		TrackBtn?.SetLocalText(IsQuestTracked ? "InstanceDungeonEntranceCancelTrack" : "InstanceDungeonEntranceTrack");
	}

	protected override void OnRefreshPanel()
	{
		UpdateTrackButton();
	}

	protected override void HandleQuickGoto()
	{
		if (QuestId != 0)
		{
			BaseBehaviorTree baseBehaviorTree = QuestNewModel.Instance.GetQuest(QuestId)?.Tree;
			FastReturnResolved fastReturnResolved = FastReturnUtil.Resolve(baseBehaviorTree);
			if (baseBehaviorTree != null && fastReturnResolved != null)
			{
				FastReturnUtil.Trigger(baseBehaviorTree, fastReturnResolved, isFromWorldMap: true);
				return;
			}
		}
		base.HandleQuickGoto();
	}

	protected override bool IsFastReturnAvailable()
	{
		if (QuestId == 0)
		{
			return false;
		}
		return FastReturnUtil.Resolve(QuestNewModel.Instance.GetQuest(QuestId)?.Tree) != null;
	}
}
