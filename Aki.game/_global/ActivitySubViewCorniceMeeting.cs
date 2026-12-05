using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewCorniceMeeting : ActivitySubViewBase
{
	protected class EActivitySubViewCorniceMeetingComponents
	{
		public const int InfoItem = 0;

		public const int BtnQuest = 1;

		public const int QuestRedDot = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewCorniceMeeting _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewCorniceMeeting activitySubViewCorniceMeeting = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewCorniceMeeting.InfoComponent = new ActivitySubViewGeneralInfo();
					activitySubViewCorniceMeeting.InfoComponent.SetData(activitySubViewCorniceMeeting.ActivityBaseData);
					activitySubViewCorniceMeeting.InfoComponent.SetClickFunc(activitySubViewCorniceMeeting.OnBtnClick);
					UniTask val = activitySubViewCorniceMeeting.InfoComponent.CreateThenShowByActorAsync(((UActorComponent)activitySubViewCorniceMeeting.GetItem(0)).GetOwner());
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

	private ActivitySubViewGeneralInfo? InfoComponent;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnQuestClick));
		BtnBindInfo = list2;
	}

	private void OnBtnQuestClick()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityBaseData.IsUnLock())
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			if (unFinishPreGuideQuestId > 0)
			{
				(ActivityBaseData as ActivityCorniceMeetingData).SavePreQuestRedDot(unFinishPreGuideQuestId);
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			return;
		}
		Nullable corniceMeetingQuest = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingQuest(ActivityBaseData.Id);
		if (corniceMeetingQuest.HasValue)
		{
			QuestNewModel instance = QuestNewModel.Instance;
			CorniceQuest value = corniceMeetingQuest.Value;
			Nullable val = instance.GetQuestState(value.QuestId);
			if ((int)val.GetValueOrDefault() == 3)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ActivityCorniceMeetingQuestFinish");
				return;
			}
			UiManager instance2 = UiManager.Instance;
			EUiViewName questView = EUiViewName.QuestView;
			value = corniceMeetingQuest.Value;
			instance2.OpenView(questView, value.QuestId);
		}
	}

	private void OnBtnClick(ActivityBaseData? data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			if (unFinishPreGuideQuestId > 0)
			{
				(ActivityBaseData as ActivityCorniceMeetingData).SavePreQuestRedDot(unFinishPreGuideQuestId);
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.CorniceMeetingMainView);
			}
		});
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

	protected override void OnBeforeShow()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData.GetUnFinishPreGuideQuestId() > 0)
		{
			InfoComponent.SetBtnText("ActivityCorniceMeetingGoToQuest");
		}
		else
		{
			InfoComponent.SetBtnText("PrefabTextItem_2701983798_Text");
		}
		if ((ActivityBaseData as ActivityCorniceMeetingData).NeedTailQuest)
		{
			Nullable corniceMeetingQuest = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingQuest(ActivityBaseData.Id);
			RedDotController instance = RedDotController.Instance;
			UUIItem? item = GetItem(2);
			CorniceQuest value = corniceMeetingQuest.Value;
			instance.BindRedDot(ERedDotName.QuestViewItem, item, null, value.QuestId);
		}
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.QuestViewItem, GetItem(2));
	}

	protected override void OnRefreshView()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ActivityCorniceMeetingData activityCorniceMeetingData = ActivityBaseData as ActivityCorniceMeetingData;
		int unFinishPreGuideQuestId = activityCorniceMeetingData.GetUnFinishPreGuideQuestId();
		InfoComponent?.SetFunctionRedDotVisible(activityCorniceMeetingData.RedPointShowState);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(activityCorniceMeetingData.IsUnlockTailQuest() && activityCorniceMeetingData.IsUnLock() && unFinishPreGuideQuestId <= 0);
		}
	}
}
