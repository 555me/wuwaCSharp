using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

public class DiceGameResultView : UiViewBase
{
	private enum EComponents
	{
		DefeatRoot,
		VictoryRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenBattleReportAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int generation;

		public DiceGameResultView _003C_003E4__this;

		private DiceGameMatchSettleNotify _003Csettlement_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameResultView diceGameResultView = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0123;
					}
					UniTask val2 = UniTaskEx.Delay(800, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBattleReportAsync_003Ed__10>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (generation == diceGameResultView.PresentationGeneration && diceGameResultView.Settlement != null)
				{
					_003Csettlement_003E5__2 = diceGameResultView.Settlement;
					val = UiManager.Instance.OpenViewAsync(EUiViewName.DiceGameSettlementView, _003Csettlement_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenBattleReportAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0123;
				}
				goto end_IL_000e;
				IL_0123:
				int? result = val.GetResult();
				if (!diceGameResultView.IsDestroyOrDestroying && DiceGameMatchController.Instance.LastSettleNotify == _003Csettlement_003E5__2 && result.HasValue)
				{
					diceGameResultView.CloseMe();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csettlement_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csettlement_003E5__2 = null;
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

	private DiceGameMatchSettleNotify? Settlement;

	private int PresentationGeneration;

	public DiceGameResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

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

	internal static int ResolveResult(bool? selfWin)
	{
		if (!selfWin.HasValue)
		{
			return -1;
		}
		if (selfWin.Value)
		{
			return 1;
		}
		return 0;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		object? openParam = OpenParam;
		Settlement = (DiceGameMatchSettleNotify?)((openParam is DiceGameMatchSettleNotify) ? openParam : null);
		PresentationGeneration++;
		DiceGameMatchSettleNotify? settlement = Settlement;
		int num = ResolveResult((settlement != null) ? new bool?(settlement.SelfWin) : ((bool?)null));
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(num == 1);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(num == 0);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenBattleReportAsync(PresentationGeneration));
	}

	protected override void OnBeforeHide()
	{
		Settlement = null;
		if (LastHide)
		{
			OpenParam = null;
		}
		PresentationGeneration++;
	}

	protected override void OnBeforeDestroy()
	{
		Settlement = null;
		OpenParam = null;
		PresentationGeneration++;
	}

	[AsyncStateMachine(typeof(_003COpenBattleReportAsync_003Ed__10))]
	private UniTask OpenBattleReportAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBattleReportAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBattleReportAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
