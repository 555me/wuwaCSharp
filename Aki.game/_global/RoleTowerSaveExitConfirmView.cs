using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerSaveExitConfirmView : UiViewBase
{
	private static class EChildType
	{
		public const int TxtProgress = 0;

		public const int BtnSettle = 1;

		public const int BtnExit = 2;

		public const int TxtTips = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerSaveExitConfirmView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerSaveExitConfirmView roleTowerSaveExitConfirmView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					roleTowerSaveExitConfirmView.BtnSettleItem = new ButtonItem(roleTowerSaveExitConfirmView.GetItem(1));
					roleTowerSaveExitConfirmView.BtnExitItem = new ButtonItem(roleTowerSaveExitConfirmView.GetItem(2));
					roleTowerSaveExitConfirmView.BtnSettleItem.SetFunction(roleTowerSaveExitConfirmView.OnClickSettle);
					roleTowerSaveExitConfirmView.BtnExitItem.SetFunction(roleTowerSaveExitConfirmView.OnClickExit);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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

	private ButtonItem? BtnSettleItem;

	private ButtonItem? BtnExitItem;

	public RoleTowerSaveExitConfirmView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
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
		int curStageFirstFloorIndex = RoleTowerModel.Instance.GetCurStageFirstFloorIndex();
		int levelTotalFloorCount = RoleTowerModel.Instance.GetLevelTotalFloorCount(RoleTowerModel.Instance.CurSelectLevel);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoleTowerSaveExitProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curStageFirstFloorIndex, levelTotalFloorCount }));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "RoleTowerSaveExitTips");
	}

	private void OnClickSettle(int _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool flag) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RoleTowerController.Instance.ChallengeSettleRequest(RoleTowerModel.Instance.CurSelectLevel));
		});
		if (UiManager.Instance.IsViewOpen(EUiViewName.RoleTowerPauseView))
		{
			UiManager.Instance.CloseView(EUiViewName.RoleTowerPauseView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.RoleTowerPrepareView))
		{
			UiManager.Instance.CloseView(EUiViewName.RoleTowerPrepareView);
		}
	}

	private void OnClickExit(int _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool flag) =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RoleTowerModel.Instance.LeaveDungeonAndOpenActivityMain());
		});
		if (UiManager.Instance.IsViewOpen(EUiViewName.RoleTowerPrepareView))
		{
			UiManager.Instance.CloseView(EUiViewName.RoleTowerPrepareView);
		}
	}
}
