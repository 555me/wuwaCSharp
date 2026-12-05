using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoTimeStop : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWait_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EWuWaGoTimeStopWaitResult> _003C_003Et__builder;

		public int durationMs;

		private Awaiter<EWuWaGoTimeStopWaitResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EWuWaGoTimeStopWaitResult result;
			try
			{
				Awaiter<EWuWaGoTimeStopWaitResult> val;
				if (num != 0)
				{
					val = new WuWaGoTimeStopWait(durationMs).Run().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EWuWaGoTimeStopWaitResult>, _003CWait_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private static int NextToken;

	private static Dictionary<int, string>? ActiveTokens;

	private static HashSet<IWuWaGoTimeStopParticipant>? Participants;

	public static bool IsPaused => ActiveTokens.Count > 0;

	static WuWaGoTimeStop()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		NextToken = 0;
		ActiveTokens = new Dictionary<int, string>();
		Participants = new HashSet<IWuWaGoTimeStopParticipant>();
	}

	public static void ResetStaticDefaultValue()
	{
		NextToken = 0;
		ActiveTokens = null;
		Participants = null;
	}

	public static int Begin(string reason)
	{
		int num = ++NextToken;
		ActiveTokens.Add(num, reason);
		if (ActiveTokens.Count == 1)
		{
			PauseAll();
		}
		return num;
	}

	public static void End(int token)
	{
		if (ActiveTokens.Remove(token) && !IsPaused)
		{
			ResumeAll();
		}
	}

	public static Action Register(IWuWaGoTimeStopParticipant participant, EWuWaGoTimeStopPolicy policy = EWuWaGoTimeStopPolicy.Pausable)
	{
		if (policy == EWuWaGoTimeStopPolicy.Ignore)
		{
			return () =>
			{
			};
		}
		Participants.Add(participant);
		if (IsPaused)
		{
			PauseParticipant(participant);
		}
		bool registered = true;
		return () =>
		{
			if (registered)
			{
				registered = false;
				Participants.Remove(participant);
			}
		};
	}

	[AsyncStateMachine(typeof(_003CWait_003Ed__11))]
	public static UniTask<EWuWaGoTimeStopWaitResult> Wait(int durationMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWait_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EWuWaGoTimeStopWaitResult>.Create();
		obj.durationMs = durationMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWait_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CancelAll(string reason)
	{
		foreach (IWuWaGoTimeStopParticipant item in new List<IWuWaGoTimeStopParticipant>(Participants))
		{
			item.CancelByTimeStop(reason);
		}
		Participants.Clear();
		ActiveTokens.Clear();
	}

	public static void Clear()
	{
		CancelAll("WuWaGoTimeStop.Clear");
		NextToken = 0;
	}

	public static void PauseTimerHandle(TimerHandle? handle)
	{
		if (handle != null && handle.Valid() && !handle.IsPause())
		{
			handle.Pause();
		}
	}

	public static void ResumeTimerHandle(TimerHandle? handle)
	{
		if (handle != null && handle.Valid() && handle.IsPause())
		{
			handle.Resume();
		}
	}

	private static void PauseAll()
	{
		foreach (IWuWaGoTimeStopParticipant participant in Participants)
		{
			PauseParticipant(participant);
		}
	}

	private static void ResumeAll()
	{
		foreach (IWuWaGoTimeStopParticipant participant in Participants)
		{
			ResumeParticipant(participant);
		}
	}

	private static void PauseParticipant(IWuWaGoTimeStopParticipant participant)
	{
		if (!participant.PausedByTimeStop)
		{
			participant.PausedByTimeStop = true;
			participant.PauseByTimeStop();
		}
	}

	private static void ResumeParticipant(IWuWaGoTimeStopParticipant participant)
	{
		if (participant.PausedByTimeStop)
		{
			participant.PausedByTimeStop = false;
			participant.ResumeByTimeStop();
		}
	}
}
