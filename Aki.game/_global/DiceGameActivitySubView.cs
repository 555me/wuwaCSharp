using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameActivitySubView : ActivitySubViewBase
{
	private enum EComponents
	{
		RewardButton,
		CommonInfo,
		RankPanel,
		RankText,
		RankRoot,
		RoleSpine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRoleSpineAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActivitySubView diceGameActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				USpineSkeletonAnimationComponent spine = diceGameActivitySubView.GetSpine(5);
				Nullable activity = DiceGameConfig.Instance.GetActivity(diceGameActivitySubView.GetActivityId());
				if (spine != null && activity.HasValue)
				{
					bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
					DiceGameActivity value;
					string text;
					if (!flag)
					{
						value = activity.Value;
						text = value.FemaleSpineAtlas;
					}
					else
					{
						value = activity.Value;
						text = value.MaleSpineAtlas;
					}
					string text2 = text;
					string text3;
					if (!flag)
					{
						value = activity.Value;
						text3 = value.FemaleSpineSkeletonData;
					}
					else
					{
						value = activity.Value;
						text3 = value.MaleSpineSkeletonData;
					}
					string text4 = text3;
					if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text4))
					{
						UniTask val2 = diceGameActivitySubView.SetSpineAssetByPath(text2, text4, spine);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadRoleSpineAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_0109;
					}
				}
				goto end_IL_000e;
				IL_0109:
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActivitySubView diceGameActivitySubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					diceGameActivitySubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					diceGameActivitySubView.CommonInfoPanel.SetData(diceGameActivitySubView.ActivityBaseData);
					diceGameActivitySubView.CommonInfoPanel.SetClickFunc(diceGameActivitySubView.OnGoClicked);
					val2 = diceGameActivitySubView.CommonInfoPanel.OnlyCreateByActorAsync(((UActorComponent)diceGameActivitySubView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d1;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0149:
					val.GetResult();
					diceGameActivitySubView.AddChild(diceGameActivitySubView.RankPanel);
					diceGameActivitySubView.RewardPanel = new DiceGameRewardEntryPanel();
					val2 = diceGameActivitySubView.RewardPanel.OnlyCreateByActorAsync(((UActorComponent)diceGameActivitySubView.GetButton(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_01d1;
					IL_00c1:
					val.GetResult();
					diceGameActivitySubView.AddChild(diceGameActivitySubView.CommonInfoPanel);
					diceGameActivitySubView.RankPanel = new DiceGameEntryRankPanel();
					val2 = diceGameActivitySubView.RankPanel.OnlyCreateByActorAsync(((UActorComponent)diceGameActivitySubView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0149;
					IL_01d1:
					val.GetResult();
					diceGameActivitySubView.AddChild(diceGameActivitySubView.RewardPanel);
					diceGameActivitySubView.RewardPanel.SetData(diceGameActivitySubView.GetActivityId(), diceGameActivitySubView.OpenReward);
					val2 = diceGameActivitySubView.LoadRoleSpineAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					break;
				}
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

	private DiceGameActivityData? DiceActivityData;

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private DiceGameEntryRankPanel? RankPanel;

	private DiceGameRewardEntryPanel? RewardPanel;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		DiceActivityData = ActivityBaseData as DiceGameActivityData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		RewardPanel?.SetData(GetActivityId(), OpenReward);
		CommonInfoPanel?.OnRefreshView();
		CommonInfoPanel?.SetBtnText("CollectActivity_Button_ahead");
		bool flag = DiceActivityData?.GetActivityOpenStatus() == EActivityOpenStatus.Unlocked;
		RefreshRewardRedDot();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		DiceGameViewData diceGameViewData = DiceActivityData?.GetViewData();
		if (flag && diceGameViewData != null)
		{
			int activityId = GetActivityId();
			int playerRankLevel = DiceGameConfig.Instance.GetPlayerRankLevel(activityId, diceGameViewData.RankInfo?.RankLevel ?? 0);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "PrefabTextItem_1219948427_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(playerRankLevel));
			RankPanel?.Refresh(activityId, playerRankLevel, useSmallIcon: false, showStars: true, showRankEffect: true);
		}
	}

	private void OnGoClicked(ActivityBaseData? _)
	{
		if (DiceActivityData != null)
		{
			int activityId = GetActivityId();
			ActivityController.Instance.JumpAndLog(DiceActivityData, EUiViewName.DiceGameMainView, activityId);
		}
	}

	private void OpenReward()
	{
		if (DiceActivityData != null)
		{
			int activityId = GetActivityId();
			UiManager.Instance.OpenView(EUiViewName.DiceGameRewardView, activityId);
		}
	}

	private int GetActivityId()
	{
		return DiceActivityData?.Id ?? 0;
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnViewDataChanged;
		EventSystem.Instance.Add<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnViewDataChanged;
		EventSystem.Instance.Remove<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == GetActivityId())
		{
			RefreshRewardRedDot();
		}
	}

	private void RefreshRewardRedDot()
	{
		RewardPanel?.SetRedDotVisible(DiceGameModel.Instance.HasClaimableReward(GetActivityId()));
		CommonInfoPanel?.SetFunctionRedDotVisible(DiceActivityData?.GetExDataRedPointShowState() ?? false);
	}

	private void OnViewDataChanged(int activityId)
	{
		int activityId2 = GetActivityId();
		if (activityId == activityId2)
		{
			OnRefreshView();
		}
	}

	[AsyncStateMachine(typeof(_003CLoadRoleSpineAsync_003Ed__17))]
	private UniTask LoadRoleSpineAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRoleSpineAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRoleSpineAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
