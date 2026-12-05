using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewRoleTower : ActivitySubViewBase
{
	private enum EChildType
	{
		UiItemComActivityInfo,
		PnlActivatedGreen,
		UiItemRankItem,
		UiItemLimitReward,
		TxtTaskTime
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewRoleTower _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewRoleTower activitySubViewRoleTower = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewRoleTower.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewRoleTower.CommonInfoPanel.SetData(activitySubViewRoleTower.ActivityBaseData);
					activitySubViewRoleTower.RankButton = new RoleTowerActivityRankButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						activitySubViewRoleTower.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRoleTower.GetItem(0)).GetOwner()),
						activitySubViewRoleTower.RankButton.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRoleTower.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private ButtonItem? LimitRewardButton;

	private RoleTowerActivityRankButtonItem? RankButton;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CommonInfoPanel?.SetClickFunc((ActivityBaseData? _) =>
		{
			OnClickEnter();
		});
		CommonInfoPanel?.SetBtnText("PrefabTextItem_1222136140_Text");
		LimitRewardButton = new ButtonItem(GetItem(3));
		LimitRewardButton.SetFunction((int _) =>
		{
			OnClickLimitReward();
		});
		RankButton?.SetFunction(OnClickRank);
		OnRefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
	}

	protected override void OnRefreshView()
	{
		(ActivityBaseData as ActivityRoleTowerData)?.ReadNewLevelRedDot(ActivityRoleTowerData.ENewLevelRedDotDepth.ActivityTab);
		bool uIActive = ActivityBaseData?.IsUnLock() ?? false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		RefreshLimitReward();
	}

	protected override void OnTimer(float gap)
	{
		(bool, string, long) timeVisibleAndRemainTime = GetTimeVisibleAndRemainTime();
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
		}
		if (item)
		{
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText(item2, true);
			}
		}
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			OnRefreshView();
		}
	}

	private void RefreshLimitReward()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (RoleTowerReward rewardCfg in RoleTowerModel.Instance.GetRewardCfgList())
		{
			RoleTowerReward current = rewardCfg;
			num2++;
			RoleTowerRewardData? rewardState = RoleTowerModel.Instance.GetRewardState(current.Id);
			if (rewardState != null && rewardState.State == ERoleTowerRewardState.Received)
			{
				num++;
			}
		}
		ActivityRoleTowerData activityRoleTowerData = ActivityBaseData as ActivityRoleTowerData;
		LimitRewardButton?.SetText($"{num}/{num2}");
		LimitRewardButton?.SetRedDotVisible(RoleTowerModel.Instance.HasAnyRedDot());
		RankButton?.SetRedDotVisible(visible: false);
		CommonInfoPanel?.SetFunctionRedDotVisible((activityRoleTowerData != null && activityRoleTowerData.HasFirstOpenPageRedDot()) || (activityRoleTowerData != null && activityRoleTowerData.HasNewLevelRedDot(ActivityRoleTowerData.ENewLevelRedDotDepth.EnterButton)) || RoleTowerModel.Instance.HasAnyRedDot());
	}

	private void OnClickEnter()
	{
		RoleTowerModel.Instance.OpenActivityLoadingView();
	}

	private void OnClickRank()
	{
		RoleTowerModel.Instance.OpenRankView(0);
	}

	private void OnClickLimitReward()
	{
		RoleTowerModel.Instance.OpenRewardView();
	}
}
