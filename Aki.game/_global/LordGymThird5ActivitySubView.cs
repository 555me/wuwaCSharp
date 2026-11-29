using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymThird5ActivitySubView : ActivitySubViewBase
{
	private enum EComponents
	{
		CommonActionInfo,
		BossCard
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymThird5ActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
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
			LordGymThird5ActivitySubView lordGymThird5ActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					lordGymThird5ActivitySubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					lordGymThird5ActivitySubView.CommonInfoPanel.SetData(lordGymThird5ActivitySubView.ActivityBaseData);
					lordGymThird5ActivitySubView.BossCard = new LordGymBossCard();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						lordGymThird5ActivitySubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)lordGymThird5ActivitySubView.GetItem(0)).GetOwner()),
						lordGymThird5ActivitySubView.BossCard.CreateThenShowByActorAsync(((UActorComponent)lordGymThird5ActivitySubView.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				lordGymThird5ActivitySubView.CommonInfoPanel?.SetBtnText("LongShanStage_Join01");
				lordGymThird5ActivitySubView.CommonInfoPanel?.SetClickFunc(lordGymThird5ActivitySubView.OnConfirmBtnClick);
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	protected LordGymBossCard? BossCard;

	protected new LordGymActivityData? ActivityBaseData => base.ActivityBaseData as LordGymActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityBaseData.Id);
		CommonInfoPanel.SetFunctionRedDotVisible(ActivityBaseData.CheckRedDot());
		CommonInfoPanel?.RefreshView();
		List<int> lordGymEntranceWithNewTag = LordGymModel.Instance.GetLordGymEntranceWithNewTag();
		if (lordGymEntranceWithNewTag.Count == 0)
		{
			GetItem(1).SetUIActive(false);
		}
		else
		{
			BossCard?.Refresh(lordGymEntranceWithNewTag);
		}
	}

	private void OnConfirmBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			ActivityBaseData.ReadRedDot();
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetUnFinishPreGuideQuestId());
			}
			else if (OnlineModel.Instance.GetIsTeamModel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
			}
			else if (GameModeController.Instance.IsInInstance())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_200172_Text");
			}
			else
			{
				InstanceDungeonEntranceController.Instance.EnterEntrance(3925);
			}
		});
	}
}
