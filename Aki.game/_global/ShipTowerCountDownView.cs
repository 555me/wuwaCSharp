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

public class ShipTowerCountDownView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class Params
	{
		public double EndTime;
	}

	private static class EChildType
	{
		public const int TxtCountDown = 0;

		public const int ItemWaveRoot = 1;

		public const int TxtWave = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHideWaveAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerCountDownView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerCountDownView shipTowerCountDownView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = shipTowerCountDownView.PlaySequenceAsync("WaveOut");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideWaveAsync_003Ed__19>(ref val2, ref this);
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
				shipTowerCountDownView.HideWave();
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerCountDownView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerCountDownView shipTowerCountDownView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shipTowerCountDownView.InitDataParam();
					UniTask val = ((UiPanelBase)shipTowerCountDownView).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private TimerHandle? WaveTimer;

	private readonly List<string> TipQueue = new List<string>();

	private bool IsTipShowing;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	private void InitDataParam()
	{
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
		HideWave();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<double, double>(EEventName.OnGamePlayCdChanged, EventUpdateCountDown);
		EventSystem.Instance.Add<string>(EEventName.ShipTowerBattleTip, EventShipTowerBattleTip);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnGamePlayCdChanged, (Delegate)new Action<double, double>(EventUpdateCountDown));
		EventSystem.Instance.Remove(EEventName.ShipTowerBattleTip, (Delegate)new Action<string>(EventShipTowerBattleTip));
	}

	protected override void OnBeforeDestroy()
	{
		ClearWaveTimer();
	}

	private string FormatTimeUnit(int value)
	{
		return ((value < 10) ? "0" : "") + value;
	}

	private void EventUpdateCountDown(double remainTime, double timerEndTime)
	{
		int value = (int)Math.Floor(remainTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		int value2 = (int)Math.Floor(remainTime % TimeUtil.Instance.Minute);
		int value3 = (int)Math.Floor((remainTime - Math.Floor(remainTime)) * 100.0);
		string text = FormatTimeUnit(value);
		string text2 = FormatTimeUnit(value2);
		string text3 = FormatTimeUnit(value3);
		UUIText? text4 = GetText(0);
		if (text4 != null)
		{
			text4.SetText(text + ":" + text2 + ":" + text3, true);
		}
	}

	private void EventShipTowerBattleTip(string text)
	{
		TipQueue.Add(text);
		TryShowNextTip();
	}

	private void TryShowNextTip()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		if (!IsTipShowing && TipQueue.Count != 0)
		{
			string text = TipQueue[0];
			TipQueue.RemoveAt(0);
			IsTipShowing = true;
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
			ClearWaveTimer();
			int num = 3000;
			WaveTimer = TimerSystem.Instance.Delay((TTimerAction)HideWaveCallback, (float)num, (Stat)null, (string)null, true, 1f);
			PlaySequence("WaveIn");
		}
	}

	private void HideWave()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		IsTipShowing = false;
		TryShowNextTip();
	}

	private void HideWaveCallback(float _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(HideWaveAsync());
	}

	[AsyncStateMachine(typeof(_003CHideWaveAsync_003Ed__19))]
	private UniTask HideWaveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideWaveAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideWaveAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearWaveTimer()
	{
		if (WaveTimer != null)
		{
			TimerSystem.Instance.Remove(WaveTimer);
		}
		WaveTimer = null;
	}
}
