using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightActivitySubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int CommonActionInfo = 0;

		public const int ItemRewardBtn = 1;

		public const int TextureBg = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightActivitySubView motorFightActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightActivitySubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					motorFightActivitySubView.CommonInfoPanel.SetData(motorFightActivitySubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { motorFightActivitySubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)motorFightActivitySubView.GetItem(0)).GetOwner()) });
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
				motorFightActivitySubView.CommonInfoPanel?.SetBtnText("MotorFightGame_join01");
				motorFightActivitySubView.CommonInfoPanel?.SetClickFunc(motorFightActivitySubView.OnConfirmBtnClick);
				motorFightActivitySubView.RewardBtn = new ButtonItem(motorFightActivitySubView.GetItem(1));
				motorFightActivitySubView.RewardBtn.SetFunction(motorFightActivitySubView.OnRewardBtnClick);
				string resourceId = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "T_MotorcycleBattleFemale" : "T_MotorcycleBattleMale");
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
				motorFightActivitySubView.SetTextureByPath(resourcePath, motorFightActivitySubView.GetTexture(2));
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

	private ButtonItem? RewardBtn;

	protected new MotorFightActivityData? ActivityBaseData => base.ActivityBaseData as MotorFightActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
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
		CommonInfoPanel.SetFunctionRedDotVisible(ActivityBaseData.RedPointShowState);
		CommonInfoPanel?.OnRefreshView();
		RewardBtn?.SetRedDotVisible(ActivityBaseData.IsTaskHasRedDot());
		RewardBtn?.SetText($"{ActivityBaseData.GetFinishedTaskNum()}/{ActivityBaseData.GetTotalTaskNum()}");
	}

	private void OnConfirmBtnClick(ActivityBaseData _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorFightMultiTips");
			}
			else if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.MotorFightMainView, ActivityBaseData);
			}
		});
	}

	private void OnRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightRewardView, ActivityBaseData);
	}
}
