using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Gamepad;

public class GamepadPsFeedbackModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayFeedback_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ETriggerEffectSide mode;

		public GamepadPsFeedbackModule _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadPsFeedbackModule gamepadPsFeedbackModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00db;
				}
				ETriggerEffectSide mode = this.mode;
				GamepadPsFeedbackModule gamepadPsFeedbackModule2 = _003C_003E4__this;
				if (Global.PlayerController != null)
				{
					gamepadPsFeedbackModule.CancelAsyncLoad();
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					int num2 = ResourceSystem.Instance.LoadAsync<UKuroTriggerEffect>(path, (Action<UKuroTriggerEffect, string>)((UKuroTriggerEffect? result, string loadPath) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						UTriggerEffectBPLibrary.Play(Global.PlayerController, mode, result);
						gamepadPsFeedbackModule2.CurrentResourceId = -1;
						tcs.TrySetResult();
					}), (EResourceLoadPriority)102, "Ui.GamepadUi");
					if (num2 != -1)
					{
						gamepadPsFeedbackModule.CurrentResourceId = num2;
					}
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFeedback_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00db;
				}
				goto end_IL_000e;
				IL_00db:
				val.GetResult();
				gamepadPsFeedbackModule.CurrentResourceId = -1;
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

	private int CurrentResourceId = -1;

	private void CancelAsyncLoad()
	{
		if (CurrentResourceId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(CurrentResourceId);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayFeedback_003Ed__2))]
	public UniTask PlayFeedback(ETriggerEffectSide mode, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFeedback_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mode = mode;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFeedback_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopFeedback()
	{
		CancelAsyncLoad();
		UTriggerEffectBPLibrary.TriggerEffectSetOffMode(Global.PlayerController, (ETriggerEffectSide)2, (ETriggerEffectControllerType)0);
	}

	public void Clear()
	{
		CancelAsyncLoad();
		UTriggerEffectBPLibrary.TriggerEffectSetOffMode(Global.PlayerController, (ETriggerEffectSide)2, (ETriggerEffectControllerType)0);
	}
}
