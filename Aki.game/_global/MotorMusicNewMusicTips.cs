using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorMusicNewMusicTips(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int Btn = 0;

		public const int Txt = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorMusicNewMusicTips _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected Obj, but got Unknown
			MotorMusicNewMusicTips motorMusicNewMusicTips = _003C_003E4__this;
			try
			{
				motorMusicNewMusicTips.MusicIds = motorMusicNewMusicTips.OpenParam as List<int>;
				LguiUtil.Instance.SetLocalTextNew(motorMusicNewMusicTips.GetText(1), "MotorMusicTips07", new _003C_003Ez__ReadOnlySingleElementList<object>(motorMusicNewMusicTips.MusicIds.Count));
				motorMusicNewMusicTips.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)motorMusicNewMusicTips.OnCloseTimer, (float)MotorcycleMusicPlayerConfig.Instance.GetMusicUnlockTipTime(), (Stat)null, (string)null, true, 1f);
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

	private List<int> MusicIds = new List<int>();

	private TimerHandle? CloseTimer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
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

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}

	private void ClearTimer()
	{
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
		}
	}

	private void OnCloseTimer(float delta)
	{
		CloseMe();
		CloseTimer = null;
	}

	private void OnClick()
	{
		CloseMe();
		UiManager.Instance.OpenView(EUiViewName.PhonographNewMusicView, new PhonographNewMusicViewOpenParam
		{
			UnlockMusicList = MusicIds
		});
	}
}
