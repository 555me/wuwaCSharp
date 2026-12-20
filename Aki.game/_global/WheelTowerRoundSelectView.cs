using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRoundSelectView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRoundSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRoundSelectView wheelTowerRoundSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					wheelTowerRoundSelectView.Caption = new PopupCaptionItem();
					list.Add(wheelTowerRoundSelectView.Caption.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRoundSelectView.GetItem(2)).GetOwner()));
					wheelTowerRoundSelectView.BuffItem = new WheelTowerBuffItem();
					list.Add(wheelTowerRoundSelectView.BuffItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRoundSelectView.GetItem(10)).GetOwner()));
					wheelTowerRoundSelectView.TeamItem = new WheelTowerTeamItem();
					list.Add(wheelTowerRoundSelectView.TeamItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRoundSelectView.GetItem(11)).GetOwner()));
					wheelTowerRoundSelectView.BossScrollView = new GenericScrollViewNew<WheelTowerBossItem, IBossItemData>(wheelTowerRoundSelectView.GetScrollViewWithScrollbar(7), wheelTowerRoundSelectView.CreateBossItem);
					wheelTowerRoundSelectView.TotalRecordItem = new RecordItem();
					wheelTowerRoundSelectView.CurrentRecordItem = new RecordItem();
					list.Add(wheelTowerRoundSelectView.TotalRecordItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRoundSelectView.GetItem(12)).GetOwner()));
					list.Add(wheelTowerRoundSelectView.CurrentRecordItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRoundSelectView.GetItem(13)).GetOwner()));
					wheelTowerRoundSelectView.RoundTabAttachView = new NoCircleAttachView<RoundTabData, RoundTab>(((UActorComponent)wheelTowerRoundSelectView.GetItem(6)).GetOwner());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private NoCircleAttachView<RoundTabData, RoundTab>? RoundTabAttachView;

	private PopupCaptionItem? Caption;

	private GenericScrollViewNew<WheelTowerBossItem, IBossItemData>? BossScrollView;

	private WheelTowerBuffItem? BuffItem;

	private WheelTowerTeamItem? TeamItem;

	private RecordItem? TotalRecordItem;

	private RecordItem? CurrentRecordItem;

	private LevelSequencePlayer? SeqPlayer;

	public WheelTowerRoundSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickSwitchLeft));
		num++;
		span2[num] = (5, new Action(OnClickSwitchRight));
		num++;
		span2[num] = (15, new Action(OnClickStart));
		num++;
		span2[num] = (16, new Action(OnClickReset));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		bool endlessMode = WheelTowerModel.Instance.EndlessMode;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(endlessMode);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!endlessMode);
		}
		Caption?.SetCloseCallBack(OnClickClose);
		Caption?.SetTitleLocalText(endlessMode ? "WheelBattleMode_Endless" : "WheelBattleMode_Normal");
		if (TeamItem != null)
		{
			TeamItem.ClickCallback = OnClickTeamItem;
		}
		UUIText? text = GetText(14);
		if (text != null)
		{
			NewTowerParam towerConfig = WheelTowerModel.Instance.GetTowerConfig();
			text.SetText(towerConfig.DefaultCostEnergy.ToString(), true);
		}
		RefreshAll();
		WheelTowerController.Instance.TryOpenOverridePopupView(RefreshAll);
		WheelTowerModel.Instance.ActivityData.RecordEnterLevel(endlessMode);
		SeqPlayer = new LevelSequencePlayer(RootItem);
		AddHomeBtnExtraCallback();
		if (endlessMode)
		{
			EventSystem.Instance.Emit(EEventName.OnEnterWheelTowerEndlessMode);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnBeforeShow()
	{
		RefreshSelectData();
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
	}

	private void RefreshAll()
	{
		InitAttachTab();
		RefreshSwitchButtonInteractive();
		RefreshResetRecordButtonInteractive();
		RefreshDefaultRound();
	}

	private void RefreshDefaultRound()
	{
		int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
		int num = maxChallengeRound;
		if (OpenParam is int value)
		{
			num = Math.Clamp(value, 0, maxChallengeRound);
		}
		RoundTabAttachView?.AttachToIndex(num, force: true);
		RefreshRound(num);
	}

	private void RefreshRound(int round, bool force = true)
	{
		if (!force && round == WheelTowerModel.Instance.SelectedRound)
		{
			return;
		}
		SeqPlayer?.PlayOrReplaySequenceByName("Switch");
		WheelTowerModel.Instance.UpdateSelectRound(round, force);
		RefreshSelectData();
		RefreshBossList(round);
		if (WheelTowerModel.Instance.EndlessMode)
		{
			int roundBossRound = WheelTowerModel.Instance.GetRoundBossRound(round);
			LguiUtil.Instance.SetLocalTextNew(GetText(17), "PrefabTextItem_414249711_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(roundBossRound));
		}
		else
		{
			UUIText? text = GetText(17);
			if (text != null)
			{
				text.ShowTextNew("WheelTower_RoundSelect_NormalTips");
			}
		}
		TotalRecordItem?.Refresh(isRoundTotal: true);
		CurrentRecordItem?.Refresh(isRoundTotal: false);
		bool flag = WheelTowerModel.Instance.IsRoundChallenged(round);
		UUIText? text2 = GetText(19);
		if (text2 != null)
		{
			text2.ShowTextNew(flag ? "WheelTower_RoundSelect_Retry" : "WheelTower_RoundSelect_Start");
		}
	}

	private void RefreshResetRecordButtonInteractive()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = WheelTowerModel.Instance.HasChallengeAnyRound();
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshSwitchButtonInteractive()
	{
		int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(maxChallengeRound > 0);
		}
		UUIButtonComponent? button2 = GetButton(5);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(maxChallengeRound > 0);
		}
	}

	private void RefreshSelectData()
	{
		List<int> selectedRoleList = WheelTowerModel.Instance.SelectedRoleList;
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		for (int i = 0; i < WheelTowerModel.Instance.GetTeamMaxRoleCount(); i++)
		{
			list.Add(new RoleDataWithBranch(0, 0));
		}
		for (int j = 0; j < selectedRoleList.Count; j++)
		{
			int roleId = selectedRoleList[j];
			int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId);
			list[j] = new RoleDataWithBranch(roleId, roleSkillBranchIdInCurrentGamePlay);
		}
		BuffItem?.Refresh(WheelTowerModel.Instance.SelectedBuff);
		TeamItem?.Refresh(list);
		bool flag = WheelTowerModel.Instance.CheckSelectTeamIsFull();
		bool flag2 = WheelTowerModel.Instance.CheckSelectedIsConflict();
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(flag && !flag2);
		}
	}

	private void RefreshBossList(int round)
	{
		List<IBossInfo> bossRoundInfo = WheelTowerModel.Instance.GetRoundBossInfo(round);
		int currentChallengeIndex = bossRoundInfo.FindIndex((IBossInfo info) => info.HpPercentage > 0.0);
		if (currentChallengeIndex < 0)
		{
			currentChallengeIndex = bossRoundInfo.Count - 1;
		}
		List<IBossInfo> prevRoundBossInfo = WheelTowerModel.Instance.GetPrevRoundBossInfo(round);
		List<IBossItemData> list = new List<IBossItemData>();
		for (int num = 0; num < bossRoundInfo.Count; num++)
		{
			list.Add(new BossItemData
			{
				BossInfo = bossRoundInfo[num],
				StartPercent = (float)prevRoundBossInfo[num].HpPercentage
			});
		}
		BossScrollView?.RefreshByData(list, () =>
		{
			BossScrollView?.GetScrollItemByIndex(currentChallengeIndex)?.SetCurrentChallenge(isCurrent: true);
			BossScrollView?.ScrollToItemByKey(currentChallengeIndex);
			OnClickBossButton(currentChallengeIndex, bossRoundInfo[currentChallengeIndex].WaveConfigId);
		});
	}

	private WheelTowerBossItem CreateBossItem()
	{
		WheelTowerBossItem wheelTowerBossItem = new WheelTowerBossItem();
		wheelTowerBossItem.SetClickCallback(OnClickBossButton);
		return wheelTowerBossItem;
	}

	private void OnClickBossButton(int index, int bossId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		BossScrollView?.SelectGridProxy(index);
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossId);
		if (waveConfigById.HasValue)
		{
			UUIText? text = GetText(9);
			if (text != null)
			{
				NewTowerWave value = waveConfigById.Value;
				text.ShowTextNew(value.Desc);
			}
		}
	}

	private void OnClickSwitchLeft()
	{
		NoCircleAttachView<RoundTabData, RoundTab>? roundTabAttachView = RoundTabAttachView;
		if (roundTabAttachView != null && roundTabAttachView.MovingState())
		{
			return;
		}
		int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
		int selectedRound = WheelTowerModel.Instance.SelectedRound;
		if (maxChallengeRound == 0)
		{
			TryAttachToIndex(0);
			return;
		}
		int num = selectedRound - 1;
		if (num < 0)
		{
			num += maxChallengeRound + 1;
		}
		TryAttachToIndex(num);
	}

	private void OnClickSwitchRight()
	{
		NoCircleAttachView<RoundTabData, RoundTab>? roundTabAttachView = RoundTabAttachView;
		if (roundTabAttachView == null || !roundTabAttachView.MovingState())
		{
			int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
			int selectedRound = WheelTowerModel.Instance.SelectedRound;
			if (maxChallengeRound == 0)
			{
				TryAttachToIndex(0);
				return;
			}
			int index = (selectedRound + 1) % (maxChallengeRound + 1);
			TryAttachToIndex(index);
		}
	}

	private void OnClickStart()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		if (instance.CheckSelectedRoleUsedBySpecialBuff())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewTower_SPBUFFRoleUsed");
		}
		else if (!instance.CheckSelectedRoleEnergyEnough())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("WheelBattleTips_NoFatiguevalue");
		}
		else if (!instance.CheckBuffIsSelected())
		{
			ConfirmBoxController.Instance.ShowConfirmBoxNew(new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerTeamBuffNotSelectTips));
		}
		else if (instance.CheckSelectedIsConflict())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerSelectConflictConfirm);
			confirmBoxDataNew.FunctionMap[2] = RequestChallenge;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			RequestChallenge();
		}
	}

	private void RequestChallenge()
	{
		WheelTowerController.Instance.RequestSelectedRoundChallenge();
		CloseMe();
	}

	private void OnClickReset()
	{
		if (WheelTowerModel.Instance.HasChallengeAnyRound())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerRoundResetAllConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				NewTowerClimbingLevelRecord currentLevelRecord = WheelTowerModel.Instance.GetCurrentLevelRecord();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestResetLevelRecord(currentLevelRecord.LevelId), (Action)RefreshAll));
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickClose()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.WheelTowerModeSelectView);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickTeamItem()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerTeamSelectView, null, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void InitAttachTab()
	{
		RoundTabAttachView?.SetControllerItem(GetItem(6));
		RoundTabAttachView?.CreateItems(((UActorComponent)GetItem(18)).GetOwner(), 0f, CreateTabItem);
		RoundTabAttachView?.SetIfNeedFakeItem(state: true);
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
		List<RoundTabData> list = new List<RoundTabData>();
		for (int i = 0; i <= maxChallengeRound; i++)
		{
			list.Add(new RoundTabData
			{
				Round = i,
				IsLock = false
			});
		}
		RoundTabAttachView?.ReloadView(list.Count, list.ToArray(), maxChallengeRound);
	}

	private RoundTab CreateTabItem(AActor actor, int index, int showNum)
	{
		RoundTab roundTab = new RoundTab();
		roundTab.OnClickCallback = OnToggleClick;
		roundTab.CreateThenShowByActor(actor);
		return roundTab;
	}

	private void OnToggleClick(int round)
	{
		TryAttachToIndex(round);
	}

	private void TryAttachToIndex(int index)
	{
		NoCircleAttachView<RoundTabData, RoundTab>? roundTabAttachView = RoundTabAttachView;
		if (roundTabAttachView == null || roundTabAttachView.GetCurrentSelectIndex() != index)
		{
			RoundTabAttachView?.AttachToIndex(index);
		}
		RefreshRound(index, force: false);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.WheelTowerTeamSelectView)
		{
			RefreshSelectData();
		}
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__37_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__37_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__37_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}
}
