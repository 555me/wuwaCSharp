using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;

public class ShipTowerEntrancePanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int ShipTowerEntrancePanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckUpdateProto_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerEntrancePanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerEntrancePanel shipTowerEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				if (!shipTowerEntrancePanel.IsUpdateProto)
				{
					shipTowerEntrancePanel.IsUpdateProto = true;
					val = ShipTowerModel.Instance.CheckInitProto().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckUpdateProto_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				goto end_IL_000e;
				IL_007e:
				val.GetResult();
				shipTowerEntrancePanel.UpdateRewardProgress();
				shipTowerEntrancePanel.RefreshTime();
				shipTowerEntrancePanel.IsUpdateProto = false;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerEntrancePanel shipTowerEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0130;
					}
					val2 = ((WorldMapSecondaryUiLayoutA)shipTowerEntrancePanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUIVerticalLayout? verticalLayout = shipTowerEntrancePanel.GetVerticalLayout(5);
				if (verticalLayout != null)
				{
					((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
				}
				shipTowerEntrancePanel.InstanceCostTipView = new TipsListView();
				shipTowerEntrancePanel.InstanceCostTipView.Initialize((UUILayoutBase)(object)shipTowerEntrancePanel.GetVerticalLayout(5));
				shipTowerEntrancePanel.RewardsView = new RewardItemBar();
				UUIItem item = shipTowerEntrancePanel.GetItem(8);
				val2 = shipTowerEntrancePanel.RewardsView.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0130;
				IL_0130:
				val.GetResult();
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

	private const string TIME_KEY = "time";

	private const string REWARD_PROGRESS_KEY = "score";

	private TipsListView? InstanceCostTipView;

	protected RewardItemBar? RewardsView;

	private TimerHandle? TimerId;

	private bool IsUpdateProto;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(32);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RewardsView?.SetActive(visibility: false);
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is TeleportMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			RefreshReward();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			bool flag = UpdateQuickGoto();
			LayoutContext?.SetConfirmBtnActive(!flag);
			bool activityOpenState = ShipTowerModel.Instance.IsOpen();
			SetActivityOpenState(activityOpenState);
		}
	}

	private void OnSecondRefresh()
	{
		RefreshTime();
	}

	private void RefreshTime()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ICountDown seasonCountDownData = ShipTowerModel.Instance.GetSeasonCountDownData();
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("time");
		string leftText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("GhostShipTimeProgress_Text", (string)null) ?? "", new string[1] { "" });
		instanceDungeonCostTip.SetLeftText(leftText);
		instanceDungeonCostTip.SetRightText(seasonCountDownData.CountDownText ?? "");
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		if (ShipTowerModel.Instance.TimeIsOver())
		{
			UniTaskExtensions.Forget(CheckUpdateProto());
		}
	}

	private void SetActivityOpenState(bool isOpen)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(isOpen);
		}
		ClearTimer();
		if (isOpen)
		{
			RefreshTime();
			UpdateRewardProgress();
			TimerId = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
			{
				OnSecondRefresh();
			}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	[AsyncStateMachine(typeof(_003CCheckUpdateProto_003Ed__15))]
	private UniTask CheckUpdateProto()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUpdateProto_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUpdateProto_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateRewardProgress()
	{
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.AddItemByKey("score");
		string rewardProgressText = ShipTowerModel.Instance.GetRewardProgressText(useColor: false);
		string currentStageSeasonName = ShipTowerModel.Instance.GetCurrentStageSeasonName();
		instanceDungeonCostTip.SetHelpButtonVisible(visible: false);
		instanceDungeonCostTip.SetLeftText(currentStageSeasonName);
		instanceDungeonCostTip.SetRightText(rewardProgressText);
		instanceDungeonCostTip.SetStarVisible(visible: false);
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		InstanceCostTipView?.Clear();
		ClearTimer();
	}

	private void ClearTimer()
	{
		if (TimerId != null && TimerSystem.Instance.Has(TimerId))
		{
			TimerSystem.Instance.Remove(TimerId);
			TimerId = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
		RewardsView?.Destroy();
		InstanceCostTipView?.Clear();
		base.OnBeforeDestroy();
	}

	private void RefreshReward()
	{
		int id = ConfigCommonParamById.GetIntConfig("GhostShipReward") ?? 1;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(id);
		if (dropPackagePreviewItemList.Count == 0)
		{
			RewardsView?.SetActive(visibility: false);
			return;
		}
		RewardsView?.SetActive(visibility: true);
		RewardsView?.RebuildRewardsByData(dropPackagePreviewItemList);
		RewardsView?.SetTitleNewTxt("GhostShipMarkRewardTitle_Text");
	}
}
