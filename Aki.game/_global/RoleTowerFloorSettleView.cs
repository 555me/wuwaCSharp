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

public class RoleTowerFloorSettleView : UiViewBase
{
	private static class EChildType
	{
		public const int TxtTopBattleDesc = 0;

		public const int PnlLeft = 1;

		public const int PnlRight = 2;

		public const int BtnConfirmReStar = 3;

		public const int BtnConfirmContinue = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerFloorSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerFloorSettleView roleTowerFloorSettleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0106;
					}
					roleTowerFloorSettleView.LeftPanel = new RoleTowerSettleLeftPanel();
					val2 = roleTowerFloorSettleView.LeftPanel.CreateThenShowByActorAsync(((UActorComponent)roleTowerFloorSettleView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				roleTowerFloorSettleView.RightPanel = new RoleTowerSettleRightPanel();
				val2 = roleTowerFloorSettleView.RightPanel.CreateThenShowByActorAsync(((UActorComponent)roleTowerFloorSettleView.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0106;
				IL_0106:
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

	private RoleTowerSettleLeftPanel? LeftPanel;

	private RoleTowerSettleRightPanel? RightPanel;

	private bool HasShown;

	private new RoleTowerFloorSettleViewParams? OpenParam => base.OpenParam as RoleTowerFloorSettleViewParams;

	public RoleTowerFloorSettleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickRestart)),
			(4, new Action(OnClickContinue))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		HasShown = false;
	}

	protected override void OnBeforeShow()
	{
		RefreshTopDesc();
		LeftPanel?.Refresh();
		RightPanel?.Refresh(!HasShown);
		HasShown = true;
	}

	protected override void OnAfterPlayStartSequence()
	{
		RightPanel?.PlayEchoExpAnim();
	}

	private void RefreshTopDesc()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		bool flag = false;
		foreach (RoleTowerWaveRecordData battleWaveRecord in RoleTowerModel.Instance.GetBattleWaveRecords())
		{
			Nullable floorById = RoleTowerConfig.Instance.GetFloorById(battleWaveRecord.FloorId);
			int num3;
			if (!floorById.HasValue)
			{
				num3 = 0;
			}
			else
			{
				RoleTowerFloor valueOrDefault = floorById.GetValueOrDefault();
				num3 = valueOrDefault.FloorIndex;
			}
			int num4 = num3;
			if (!flag)
			{
				num = (num2 = num4);
				flag = true;
				continue;
			}
			if (num4 < num)
			{
				num = num4;
			}
			if (num4 > num2)
			{
				num2 = num4;
			}
		}
		UUIText text = GetText(0);
		if (num == num2)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerOneFloorTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(text, "RoleTowerLevelSettleDes", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private void OnClickRestart()
	{
		RoleTowerModel.Instance.ConfirmStageRetry(() =>
		{
			CloseMe();
		});
	}

	private void OnClickContinue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(RoleTowerController.Instance.StepAdvanceSettle());
		CloseMe();
	}
}
