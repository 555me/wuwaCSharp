using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamSmasherChallengeFailView : UiViewBase
{
	private enum EComponent
	{
		Revive,
		Fail,
		ReturnToChallenge,
		ReChallengeButtonItem,
		WaitTime,
		ReviveTitle,
		ReviveContent,
		RoleTrainingLayout,
		ReviveAtLocationBtn,
		AutoReviveCountDownText,
		ItemTexture,
		ItemText,
		GiveUpBtnText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamSmasherChallengeFailView _003C_003E4__this;

		private bool _003CisActivityEnded_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherChallengeFailView adamSmasherChallengeFailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AdamSmasherChallengeFailViewParam adamSmasherChallengeFailViewParam = adamSmasherChallengeFailView.OpenParam as AdamSmasherChallengeFailViewParam;
					adamSmasherChallengeFailView.StageId = adamSmasherChallengeFailViewParam?.StageId ?? 0;
					_003CisActivityEnded_003E5__2 = adamSmasherChallengeFailViewParam?.IsActivityEnded ?? false;
					adamSmasherChallengeFailView.ReturnToChallenge = new ButtonItem();
					List<UniTask> list = new List<UniTask> { adamSmasherChallengeFailView.ReturnToChallenge.CreateThenShowByActorAsync(((UActorComponent)adamSmasherChallengeFailView.GetItem(2)).GetOwner()) };
					if (!_003CisActivityEnded_003E5__2)
					{
						adamSmasherChallengeFailView.ReChallengeButtonItem = new ButtonItem();
						list.Add(adamSmasherChallengeFailView.ReChallengeButtonItem.CreateThenShowByActorAsync(((UActorComponent)adamSmasherChallengeFailView.GetItem(3)).GetOwner()));
					}
					else
					{
						UUIItem? item = adamSmasherChallengeFailView.GetItem(3);
						if (item != null)
						{
							item.SetUIActive(false);
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				if (_003CisActivityEnded_003E5__2)
				{
					adamSmasherChallengeFailView.ReturnToChallenge.SetFunction(adamSmasherChallengeFailView.OnLeaveDungeonClick);
					adamSmasherChallengeFailView.ReturnToChallenge.SetLocalTextNew("Text_GymReturnToWorld_Text");
				}
				else
				{
					adamSmasherChallengeFailView.ReturnToChallenge.SetFunction(adamSmasherChallengeFailView.OnReturnToChallengeButtonClick);
					adamSmasherChallengeFailView.ReChallengeButtonItem.SetFunction(adamSmasherChallengeFailView.OnReChallengeButtonItemClick);
					adamSmasherChallengeFailView.ReturnToChallenge.SetLocalTextNew("ConfirmBox_505_ButtonText_0");
					adamSmasherChallengeFailView.ReChallengeButtonItem.SetLocalTextNew("Text_GymReChallenge_Text");
				}
				LguiUtil.Instance.SetLocalTextNew(adamSmasherChallengeFailView.GetText(5), "Text_GymFail_Text");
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

	private int StageId;

	private TrainingView? TrainingViewInstance;

	private ButtonItem? ReturnToChallenge;

	private ButtonItem? ReChallengeButtonItem;

	public AdamSmasherChallengeFailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText))
		};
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

	protected override void OnStart()
	{
		TrainingViewInstance = new TrainingView();
		TrainingViewInstance.Show((UUILayoutBase)(object)GetHorizontalLayout(7));
	}

	private void OnReturnToChallengeButtonClick(int a)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(AdamSmasherController.Instance.OpenAdamSmasherSelectView());
		CloseMe();
	}

	private void OnReChallengeButtonItemClick(int a)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(AdamSmasherController.Instance.ReChallenge(StageId));
		CloseMe();
	}

	private void OnLeaveDungeonClick(int a)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		CloseMe();
	}
}
