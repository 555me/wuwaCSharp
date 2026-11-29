using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaGuideSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int InfoItem = 0;

		public const int ItemSpine = 1;

		public const int LayoutReward = 2;

		public const int SpriteLock = 3;

		public const int TextProgress = 4;

		public const int BtnReward = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaGuideSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaGuideSubView phantomArenaGuideSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaGuideSubView.InfoComponent = new ActivitySubViewGeneralInfo();
					phantomArenaGuideSubView.InfoComponent.SetData(phantomArenaGuideSubView.ActivityBaseData);
					phantomArenaGuideSubView.InfoComponent.SetClickFunc(phantomArenaGuideSubView.OnClickConfirm);
					UniTask val = UniTask.WhenAll(new UniTask[1] { phantomArenaGuideSubView.InfoComponent.CreateThenShowByActorAsync(((UActorComponent)phantomArenaGuideSubView.GetItem(0)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private ActivitySubViewGeneralInfo? InfoComponent;

	protected new PhantomArenaGuideActivityData? ActivityBaseData => base.ActivityBaseData as PhantomArenaGuideActivityData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(USpineSkeletonAnimationComponent)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickRewardBtn)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRewardInfo));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRewardInfo));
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

	protected override void OnBeforeShow()
	{
		string text = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "IdleF" : "IdleM");
		GetSpine(1).SetAnimation(0, text, true);
		bool exDataRedPointShowState = ActivityBaseData.GetExDataRedPointShowState();
		InfoComponent?.SetFunctionRedDotVisible(exDataRedPointShowState);
	}

	protected override void OnRefreshView()
	{
		int questId = ActivityBaseData.GetQuestId();
		string textId = (QuestNewModel.Instance.CheckQuestFinished(questId) ? "Activity_107200001_Challenge" : "Activity_107200001_Mission");
		InfoComponent.SetBtnText(textId);
		InfoComponent.RefreshFunction();
		RefreshRewardInfo();
	}

	private void RefreshRewardInfo()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityBaseData.IsUnLock();
		int targetNum = ActivityBaseData.GetTargetNum();
		int finishedChallengeCount = PhantomArenaModel.Instance.GetFinishedChallengeCount(ActivityBaseData.GetPhantomArenaActivityId());
		bool flag2 = finishedChallengeCount >= targetNum && !ActivityBaseData.GetIsReceiveReward();
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag && !flag2);
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag & flag2);
		}
		GetText(4).SetText($"{finishedChallengeCount}/{targetNum}", true);
	}

	private void OnRefreshRewardInfo(int activityId)
	{
		if (ActivityBaseData.Id == activityId)
		{
			RefreshRewardInfo();
		}
	}

	private void OnClickConfirm(ActivityBaseData? data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			int questId = ActivityBaseData.GetQuestId();
			if (QuestNewModel.Instance.CheckQuestFinished(questId))
			{
				PhantomArenaBattleController.OpenPhantomArenaMapEntrance();
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, questId);
			}
		});
	}

	private void OnClickRewardBtn()
	{
		PhantomArenaGuideController.RequestReward(ActivityBaseData.Id);
	}
}
