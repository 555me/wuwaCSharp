using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelEffects
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterBlackScreenAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float duration;

		public VisualNovelEffects _003C_003E4__this;

		public EVisualNovelBlackScreenType screenType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelEffects visualNovelEffects = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					float num2 = duration / visualNovelEffects.Context.PlaybackRate;
					EFadeInScreenShowType val = (EFadeInScreenShowType)((int)screenType != 1);
					if (!visualNovelEffects.IsBlackScreenVisible || BlackScreenFadeController.Instance.GetScreenColorType() != (Nullable)val)
					{
						BlackScreenFadeController.Instance.ChangeColor(val);
						BlackScreenFadeController.Instance.AddFadeBlackScreen(num2 * 1000f, needBackToFight: false, needCheckOpenView: false, null, visualNovelEffects.BlackScreenTag);
						visualNovelEffects.IsBlackScreenVisible = true;
					}
					UniTask val2 = visualNovelEffects.WaitForBlackScreenAsync(duration, "VisualNovelEnterBlackScreen");
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterBlackScreenAsync_003Ed__8>(ref val3, ref this);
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
	private struct _003CLeaveBlackScreenAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float duration;

		public VisualNovelEffects _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelEffects visualNovelEffects = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float num2 = duration / visualNovelEffects.Context.PlaybackRate;
					BlackScreenFadeController.Instance.RemoveFadeBlackScreen(num2 * 1000f, visualNovelEffects.BlackScreenTag);
					visualNovelEffects.IsBlackScreenVisible = false;
					UniTask val = visualNovelEffects.WaitForBlackScreenAsync(duration, "VisualNovelLeaveBlackScreen");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLeaveBlackScreenAsync_003Ed__9>(ref val2, ref this);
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

	private readonly VisualNovelContext Context;

	private readonly string BlackScreenTag;

	private TimerHandle? BlackScreenTimer;

	private UniTaskCompletionSource? BlackScreenPromise;

	private bool IsBlackScreenVisible;

	private bool IsPaused;

	private bool IsDestroyed;

	public VisualNovelEffects(VisualNovelContext context, string blackScreenTag)
	{
		Context = context;
		BlackScreenTag = blackScreenTag;
	}

	[AsyncStateMachine(typeof(_003CEnterBlackScreenAsync_003Ed__8))]
	public UniTask EnterBlackScreenAsync(EVisualNovelBlackScreenType screenType, float duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterBlackScreenAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.screenType = screenType;
		obj.duration = duration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterBlackScreenAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLeaveBlackScreenAsync_003Ed__9))]
	public UniTask LeaveBlackScreenAsync(float duration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveBlackScreenAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveBlackScreenAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Destroy()
	{
		if (!IsDestroyed)
		{
			IsDestroyed = true;
			StopBlackScreenTimer();
			RemoveBlackScreenImmediately();
		}
	}

	public void FinishEnterBlackScreen(EVisualNovelBlackScreenType screenType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		StopBlackScreenTimer();
		EFadeInScreenShowType screenType2 = (EFadeInScreenShowType)((int)screenType != 1);
		BlackScreenFadeController.Instance.ChangeColor(screenType2);
		BlackScreenFadeController.Instance.AddFadeBlackScreen(0f, needBackToFight: false, needCheckOpenView: false, null, BlackScreenTag);
		IsBlackScreenVisible = true;
	}

	public void FinishLeaveBlackScreen()
	{
		StopBlackScreenTimer();
		BlackScreenFadeController.Instance.RemoveFadeBlackScreen(0f, BlackScreenTag);
		IsBlackScreenVisible = false;
	}

	private UniTask WaitForBlackScreenAsync(float duration, string reason)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		StopBlackScreenTimer();
		if (duration <= 0f)
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource val = (BlackScreenPromise = new UniTaskCompletionSource());
		BlackScreenTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CompleteBlackScreenTimer(removeTimer: false);
		}), Math.Max(duration * 1000f, 20f), (Stat)null, reason, true, Context.PlaybackRate);
		if (BlackScreenTimer == null)
		{
			BlackScreenPromise = null;
			return UniTask.CompletedTask;
		}
		if (IsPaused)
		{
			BlackScreenTimer.Pause();
		}
		return val.Task;
	}

	private void CompleteBlackScreenTimer(bool removeTimer)
	{
		TimerHandle blackScreenTimer = BlackScreenTimer;
		UniTaskCompletionSource? blackScreenPromise = BlackScreenPromise;
		BlackScreenTimer = null;
		BlackScreenPromise = null;
		if (removeTimer && blackScreenTimer != null && blackScreenTimer.Valid())
		{
			blackScreenTimer.Remove();
		}
		if (blackScreenPromise != null)
		{
			blackScreenPromise.TrySetResult();
		}
	}

	private void StopBlackScreenTimer()
	{
		CompleteBlackScreenTimer(removeTimer: true);
	}

	private void RemoveBlackScreenImmediately()
	{
		if (IsBlackScreenVisible)
		{
			BlackScreenFadeController.Instance.RemoveFadeBlackScreen(0f, BlackScreenTag);
			IsBlackScreenVisible = false;
		}
	}

	public void SetPlaybackRate(float playbackRate)
	{
		TimerHandle? blackScreenTimer = BlackScreenTimer;
		if (blackScreenTimer != null)
		{
			blackScreenTimer.ChangeDilation(playbackRate);
		}
	}

	public void SetPaused(bool paused)
	{
		IsPaused = paused;
		SetTimerPaused(BlackScreenTimer, paused);
	}

	private static void SetTimerPaused(TimerHandle? timer, bool paused)
	{
		if (timer != null && timer.Valid() && timer.IsPause() != paused)
		{
			if (paused)
			{
				timer.Pause();
			}
			else
			{
				timer.Resume();
			}
		}
	}
}
