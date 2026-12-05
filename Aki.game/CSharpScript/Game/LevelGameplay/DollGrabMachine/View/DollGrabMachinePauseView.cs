using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachinePauseView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachinePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachinePauseView dollGrabMachinePauseView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				if (!DollGrabMachineController.Instance.IsEndlessMode)
				{
					UniTask val2 = dollGrabMachinePauseView.RefreshNormalMode();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				dollGrabMachinePauseView.RefreshEndlessMode();
				goto end_IL_000e;
				IL_0079:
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachinePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachinePauseView dollGrabMachinePauseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabMachinePauseView.CaptionPanel = new DollGrabMachinePauseCaptionPanel();
					UniTask val = dollGrabMachinePauseView.CaptionPanel.CreateByActorAsync(((UActorComponent)dollGrabMachinePauseView.GetItem(12)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshNormalMode_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachinePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachinePauseView dollGrabMachinePauseView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				}
				UUIItem? pnlEndlessModel = dollGrabMachinePauseView.PnlEndlessModel;
				if (pnlEndlessModel != null)
				{
					pnlEndlessModel.SetUIActive(false);
				}
				UUIItem? pnlEmptyReward = dollGrabMachinePauseView.PnlEmptyReward;
				if (pnlEmptyReward != null)
				{
					pnlEmptyReward.SetUIActive(true);
				}
				UUIItem? pnlReward = dollGrabMachinePauseView.PnlReward;
				if (pnlReward != null)
				{
					pnlReward.SetUIActive(false);
				}
				List<IGrabItemData> currentDropItemList = DollGrabMachineController.Instance.CurrentDropItemList;
				if (currentDropItemList != null && currentDropItemList.Count != 0)
				{
					UUIItem? pnlEmptyReward2 = dollGrabMachinePauseView.PnlEmptyReward;
					if (pnlEmptyReward2 != null)
					{
						pnlEmptyReward2.SetUIActive(false);
					}
					UUIItem? pnlReward2 = dollGrabMachinePauseView.PnlReward;
					if (pnlReward2 != null)
					{
						pnlReward2.SetUIActive(true);
					}
					UniTask val2 = dollGrabMachinePauseView.GenericLayout?.RefreshByDataAsync(currentDropItemList) ?? UniTask.CompletedTask;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNormalMode_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0121;
				}
				UUIItem? pnlEmptyReward3 = dollGrabMachinePauseView.PnlEmptyReward;
				if (pnlEmptyReward3 != null)
				{
					pnlEmptyReward3.SetUIActive(true);
				}
				UUIItem? pnlReward3 = dollGrabMachinePauseView.PnlReward;
				if (pnlReward3 != null)
				{
					pnlReward3.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0121:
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

	private UUIItem? PnlReward;

	private UUIItem? PnlEmptyReward;

	private DollGrabMachinePauseCaptionPanel? CaptionPanel;

	private UUIItem? PnlEndlessModel;

	private UUIText? EndlessCurrentScore;

	private UUIText? EndlessTotalScore;

	private UUISprite? EndlessSpriteCheck;

	private UUIText? EndlessTxtDescri02;

	private GenericLayout<DollGrabMachinePauseItem, IGrabItemData>? GenericLayout;

	public DollGrabMachinePauseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnExitButtonClick));
		num++;
		span2[num] = (5, new Action(OnGotoButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GenericLayout = new GenericLayout<DollGrabMachinePauseItem, IGrabItemData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateDollGrabPauseItem);
		PnlEmptyReward = GetItem(3);
		PnlReward = GetItem(6);
		PnlEndlessModel = GetItem(7);
		EndlessCurrentScore = GetText(8);
		EndlessTotalScore = GetText(9);
		EndlessSpriteCheck = GetSprite(10);
		EndlessTxtDescri02 = GetText(11);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__13))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshNormalMode_003Ed__14))]
	private UniTask RefreshNormalMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNormalMode_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNormalMode_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshEndlessMode()
	{
		UUIItem? pnlEmptyReward = PnlEmptyReward;
		if (pnlEmptyReward != null)
		{
			pnlEmptyReward.SetUIActive(false);
		}
		UUIItem? pnlReward = PnlReward;
		if (pnlReward != null)
		{
			pnlReward.SetUIActive(false);
		}
		UUIItem? pnlEndlessModel = PnlEndlessModel;
		if (pnlEndlessModel != null)
		{
			pnlEndlessModel.SetUIActive(true);
		}
		IDollGrabInfiniteRewardData endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
		UUIText? endlessCurrentScore = EndlessCurrentScore;
		if (endlessCurrentScore != null)
		{
			endlessCurrentScore.SetText($"{endlessRewardData?.CurrentScore}", true);
		}
		UUIText? endlessTotalScore = EndlessTotalScore;
		if (endlessTotalScore != null)
		{
			endlessTotalScore.SetText($"{endlessRewardData?.CurrentAccumulatedScore}", true);
		}
		UUISprite? endlessSpriteCheck = EndlessSpriteCheck;
		if (endlessSpriteCheck != null)
		{
			((UUIItem)endlessSpriteCheck).SetUIActive(endlessRewardData?.IsFinalReward ?? false);
		}
		LguiUtil.Instance.SetLocalTextNew(EndlessTxtDescri02, "KClaw_Infinite_Requirement", new _003C_003Ez__ReadOnlySingleElementList<object>((endlessRewardData != null) ? ((object)endlessRewardData.TargetAccumulatedScore) : "0"));
	}

	private void OnExitButtonClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DollGrabMachineExitConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseMe();
			DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.Exit, needResume: true);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnGotoButtonClick()
	{
		CloseMe();
		DollGrabMachineController.Instance.ResumeDollGrabMachine();
	}

	private DollGrabMachinePauseItem CreateDollGrabPauseItem()
	{
		return new DollGrabMachinePauseItem();
	}
}
