using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseLevelView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EComponent
	{
		public const int BgTex = 0;

		public const int CaptionItem = 1;

		public const int LevelScroll = 2;

		public const int LevelItem = 3;

		public const int PointsItem = 4;

		public const int LevelDetailPnl = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseLevelView _003C_003E4__this;

		private List<TowerDefenseGroupData> _003Cgroups_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseLevelView towerDefenseLevelView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem? originalItem;
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar;
				Func<TowerDefenseLevelItem> gridProxyCreateFunction;
				AActor owner;
				CommonTabComponentData<CommonTabItemBase> data;
				switch (num)
				{
				default:
				{
					int id = TowerDefenseModel.Instance.PhantomMessageCache.Id;
					val2 = TowerDefenseController.Instance.RequestSelfRankData(id);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0090;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_025e:
					val.GetResult();
					originalItem = towerDefenseLevelView.MatchingCountDownItem.GetOriginalItem();
					if (originalItem != null)
					{
						originalItem.SetAnchorOffsetY(-98f);
					}
					towerDefenseLevelView.MatchingCountDownItem.SetUiActive(visibility: false);
					towerDefenseLevelView.SequencePlayer = new LevelSequencePlayer(towerDefenseLevelView.RootItem);
					towerDefenseLevelView.Caption.SetTabRootActive(active: false);
					towerDefenseLevelView.Caption.SetTabComponentShowState(state: false);
					towerDefenseLevelView.Caption.SetHelpButtonShowState(state: false);
					towerDefenseLevelView.Caption.SetTitle(TowerDefenseController.Instance.GetActivitySubViewTitle());
					_003Cgroups_003E5__2 = towerDefenseLevelView.BuildGroupDataList();
					towerDefenseLevelView.CurrentStageId = TowerDefenseController.Instance.GetDefaultSelectStageId();
					val2 = towerDefenseLevelView.LevelScroll.RefreshByDataAsync(_003Cgroups_003E5__2, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_0090:
					val.GetResult();
					scrollViewWithScrollbar = towerDefenseLevelView.GetScrollViewWithScrollbar(2);
					gridProxyCreateFunction = () => new TowerDefenseLevelItem();
					owner = ((UActorComponent)towerDefenseLevelView.GetItem(3)).GetOwner();
					towerDefenseLevelView.LevelScroll = new GenericScrollViewNew<TowerDefenseLevelItem, TowerDefenseGroupData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					data = new CommonTabComponentData<CommonTabItemBase>((UUIItem? _, int? _) => (CommonTabItemBase)null, (int _) =>
					{
					}, (int _) => (CommonTabData?)null);
					towerDefenseLevelView.Caption = new TabComponentWithCaptionItem<CommonTabItemBase>(towerDefenseLevelView.GetItem(1), data, towerDefenseLevelView.OnClickBackBtn, bAsync: true);
					towerDefenseLevelView.DetailPanel = new TowerDefenseLevelDetailPanel();
					towerDefenseLevelView.PointsEntrance = new TowerDefenseRewardEntranceItem();
					towerDefenseLevelView.MatchingCountDownItem = new InstanceDungeonMatchingCountDown();
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						towerDefenseLevelView.Caption.CreateThenShowByActorAsync(((UActorComponent)towerDefenseLevelView.GetItem(1)).GetOwner()),
						towerDefenseLevelView.DetailPanel.CreateThenShowByActorAsync(((UActorComponent)towerDefenseLevelView.GetItem(5)).GetOwner()),
						towerDefenseLevelView.PointsEntrance.CreateThenShowByActorAsync(((UActorComponent)towerDefenseLevelView.GetItem(4)).GetOwner()),
						towerDefenseLevelView.MatchingCountDownItem.CreateByResourceIdAsync("UiItem_OnlineApplyUILayer_Prefab", towerDefenseLevelView.GetItem(1))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_025e;
				}
				val.GetResult();
				towerDefenseLevelView.ScrollToTargetGroup(_003Cgroups_003E5__2);
				towerDefenseLevelView.PointsEntrance.RefreshItem();
				bool flag = towerDefenseLevelView.CurrentStageId > 0;
				towerDefenseLevelView.DetailPanel.SetUiActive(flag);
				if (flag)
				{
					Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(towerDefenseLevelView.CurrentStageId);
					int num2;
					if (!towerDefenseConfigById.HasValue)
					{
						num2 = 0;
					}
					else
					{
						TowerDefenceInstance value = towerDefenseConfigById.Value;
						num2 = value.InstanceId;
					}
					int num3 = num2;
					InstanceDungeonEntranceModel.Instance.SelectInstanceId = num3;
					towerDefenseLevelView.DetailPanel.RefreshItem(num3);
					TowerDefenseModel.Instance.SetLevelHasClickByInstanceId(num3);
					List<TowerDefenseLevelItem>.Enumerator enumerator = towerDefenseLevelView.LevelScroll.GetScrollItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.RefreshRedDot();
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					towerDefenseLevelView.RefreshBackground(towerDefenseLevelView.CurrentStageId);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cgroups_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cgroups_003E5__2 = null;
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

	private const int MATCHING_ITEM_OFFSET = -98;

	private TabComponentWithCaptionItem<CommonTabItemBase>? Caption;

	private GenericScrollViewNew<TowerDefenseLevelItem, TowerDefenseGroupData>? LevelScroll;

	private TowerDefenseLevelDetailPanel? DetailPanel;

	private TowerDefenseRewardEntranceItem? PointsEntrance;

	private LevelSequencePlayer? SequencePlayer;

	private InstanceDungeonMatchingCountDown? MatchingCountDownItem;

	private int CurrentStageId;

	private string CurrentBgPath = "";

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Add(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Remove(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		PointsEntrance?.RefreshItem();
	}

	protected override void OnAfterShow()
	{
		MatchingCountDownItem.BindOnClickBtnCancelMatching(() =>
		{
			InstanceDungeonEntranceController.Instance.CancelMatchRequest();
		});
		MatchingCountDownItem.BindOnAfterCloseAnimation((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				MatchingCountDownItem?.SetUiActive(visibility: false);
			}
		});
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			MatchingCountDownItem?.PlayAnimation("Start");
			MatchingCountDownItem.StartTimer();
		}
	}

	private void OnMatchingBegin()
	{
		DetailPanel?.RefreshChallengeBtnMatchingState();
		MatchingCountDownItem?.PlayAnimation("Start");
		MatchingCountDownItem?.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		BeginMatching();
	}

	private void OnMatchingChange()
	{
		DetailPanel?.RefreshChallengeBtnMatchingState();
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.MatchConfirm:
			MatchingCountDownItem?.PlayAnimation("Finish");
			UiManager.Instance.OpenView(EUiViewName.OnlineInstanceMatchTips);
			break;
		case EInstanceMatchState.Default:
			MatchingCountDownItem?.PlayAnimation("Close");
			break;
		case EInstanceMatchState.Matching:
			ScrollingTipsController.Instance.ShowTipsById("MatchingOtherCancel");
			MatchingCountDownItem?.PlayAnimation("Start");
			BeginMatching();
			break;
		case EInstanceMatchState.ConfirmToReady:
			MatchingCountDownItem?.SetUiActive(visibility: false);
			BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
			if (UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonMonsterPreView))
			{
				UiManager.Instance.CloseView(EUiViewName.InstanceDungeonMonsterPreView);
			}
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.GetMatchingId(), isMulti: true);
			EventSystem.Instance.Emit(EEventName.OnEnterTeam);
			break;
		case EInstanceMatchState.Waiting:
			break;
		}
	}

	private void BeginMatching()
	{
		MatchingCountDownItem.SetMatchingTime(0);
		MatchingCountDownItem.StartTimer();
	}

	protected override void OnBeforeDestroy()
	{
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			ScrollingTipsController.Instance.ShowTipsById("MatchingBackground");
		}
		SequencePlayer?.Clear();
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = 0;
		TowerDefenseController.Instance.SetIsUiFlowOpen(value: false);
		MatchingCountDownItem = null;
	}

	protected override void OnTick(float delta)
	{
		if (LevelScroll == null)
		{
			return;
		}
		foreach (TowerDefenseLevelItem scrollItem in LevelScroll.GetScrollItemList())
		{
			scrollItem.RefreshOnTick();
		}
	}

	private List<TowerDefenseGroupData> BuildGroupDataList()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = TowerDefenseModel.Instance.PhantomMessageCache.StageListCache;
		if (stageListCache == null)
		{
			return new List<TowerDefenseGroupData>();
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(item.Id);
			if (towerDefenseConfigById.HasValue)
			{
				TowerDefenceInstance value = towerDefenseConfigById.Value;
				if (!dictionary.TryGetValue(value.GroupId, out var value2))
				{
					value2 = new List<int>();
					value = towerDefenseConfigById.Value;
					dictionary[value.GroupId] = value2;
				}
				value2.Add(item.Id);
			}
		}
		List<TowerDefenseGroupData> list = new List<TowerDefenseGroupData>();
		foreach (var (groupId, list3) in dictionary)
		{
			list3.Sort(CompareSubLevel);
			TowerDefenseGroupData towerDefenseGroupData = new TowerDefenseGroupData();
			towerDefenseGroupData.GroupId = groupId;
			towerDefenseGroupData.SubStageIds = list3;
			towerDefenseGroupData.OnClickSubLevel = OnClickSubLevel;
			towerDefenseGroupData.IsSelectedGetter = IsStageSelected;
			list.Add(towerDefenseGroupData);
		}
		return list;
	}

	private int CompareSubLevel(int a, int b)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(a);
		Nullable towerDefenseConfigById2 = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(b);
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		int difficulty = value.Difficulty;
		value = towerDefenseConfigById2.Value;
		if (difficulty != value.Difficulty)
		{
			value = towerDefenseConfigById.Value;
			int difficulty2 = value.Difficulty;
			value = towerDefenseConfigById2.Value;
			return difficulty2 - value.Difficulty;
		}
		value = towerDefenseConfigById.Value;
		int sortId = value.SortId;
		value = towerDefenseConfigById2.Value;
		return sortId - value.SortId;
	}

	private void OnClickSubLevel(int stageId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (stageId <= 0 || stageId == CurrentStageId)
		{
			return;
		}
		CurrentStageId = stageId;
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(stageId);
		int num;
		if (!towerDefenseConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			num = value.InstanceId;
		}
		int num2 = num;
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = num2;
		TowerDefenseModel.Instance.SetLevelHasClickByInstanceId(num2);
		if (LevelScroll != null)
		{
			foreach (TowerDefenseLevelItem scrollItem in LevelScroll.GetScrollItemList())
			{
				scrollItem.RefreshSelectionVisual();
				scrollItem.RefreshRedDot();
			}
		}
		DetailPanel?.SetUiActive(visibility: true);
		DetailPanel?.RefreshItem(num2);
		RefreshBackground(stageId);
		SequencePlayer?.StopSequenceByKey("Switch");
		SequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private bool IsStageSelected(int stageId)
	{
		return stageId == CurrentStageId;
	}

	private void RefreshBackground(int stageId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(stageId);
		string text;
		if (!towerDefenseConfigById.HasValue)
		{
			text = "";
		}
		else
		{
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			text = value.BgPath ?? "";
		}
		string text2 = text;
		if (!string.IsNullOrEmpty(text2) && !(text2 == CurrentBgPath))
		{
			CurrentBgPath = text2;
			SetTextureByPath(text2, GetTexture(0));
		}
	}

	private void ScrollToTargetGroup(List<TowerDefenseGroupData> groups)
	{
		if (CurrentStageId <= 0)
		{
			return;
		}
		int num = groups.FindIndex((TowerDefenseGroupData group) => group.SubStageIds.Contains(CurrentStageId));
		if (num >= 0)
		{
			UUIItem val = LevelScroll?.GetItemByIndex(num);
			if (val != null)
			{
				GetScrollViewWithScrollbar(2).ScrollToTopLater(val, false);
			}
		}
	}
}
