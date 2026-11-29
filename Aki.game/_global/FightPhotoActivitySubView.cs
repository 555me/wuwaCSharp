using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoActivitySubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int CommonActivityInfo = 0;

		public const int TextFinishedLevelNum = 1;

		public const int TextTotalLevelNum = 2;

		public const int BtnReward = 3;

		public const int TextRewardProgress = 4;

		public const int ItemRedDot = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoActivitySubView fightPhotoActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fightPhotoActivitySubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					fightPhotoActivitySubView.CommonInfoPanel.SetData(fightPhotoActivitySubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { fightPhotoActivitySubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)fightPhotoActivitySubView.GetItem(0)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				fightPhotoActivitySubView.CommonInfoPanel.SetBtnText("LongShanStage_Join01");
				fightPhotoActivitySubView.CommonInfoPanel.SetClickFunc(fightPhotoActivitySubView.OnConfirmBtnClick);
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

	protected ActivitySubViewGeneralInfo CommonInfoPanel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnRewardBtnClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(((FightPhotoActivityData)ActivityBaseData).GetFinishedLevelNum().ToString(), true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText("/" + ((FightPhotoActivityData)ActivityBaseData).GetTotalLevelNum(), true);
		}
		int finishedTaskNum = ((FightPhotoActivityData)ActivityBaseData).GetFinishedTaskNum();
		int totalTaskNum = ((FightPhotoActivityData)ActivityBaseData).GetTotalTaskNum();
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText(finishedTaskNum + "/" + totalTaskNum, true);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(((FightPhotoActivityData)ActivityBaseData).IsTaskHasRedDot());
		}
		CommonInfoPanel?.SetFunctionRedDotVisible(((FightPhotoActivityData)ActivityBaseData).IsLevelHasRedDot());
	}

	private void OnRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.FightPhotoRewardView, ActivityBaseData);
	}

	private void OnConfirmBtnClick(ActivityBaseData _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
			}
			else
			{
				FightPhotoActivityData fightPhotoActivityData = (FightPhotoActivityData)ActivityBaseData;
				if (!fightPhotoActivityData.GetPreGuideQuestFinishState())
				{
					int unFinishPreGuideQuestId = fightPhotoActivityData.GetUnFinishPreGuideQuestId();
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.FightPhotoLoadingView, ActivityBaseData);
				}
			}
		});
	}
}
