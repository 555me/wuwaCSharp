using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public abstract class RacingBetsCommandBase : IDangoDungeonCommand, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsCommandBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsCommandBase racingBetsCommandBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					racingBetsCommandBase.BroadcastBulletScreen();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("CommandInfo", racingBetsCommandBase.LogInfo());
					buffer[1] = ("CommandIndex", racingBetsCommandBase.CommandIndex);
					buffer[2] = ("CommandType", racingBetsCommandBase.CommandType);
					instance.Info((ELogModule)240, (ELogAuthor)59, "Command Start", (ReadOnlySpan<(string, object)>)buffer);
					racingBetsCommandBase.OnActive();
					UniTask val = racingBetsCommandBase.OnExecute();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__20>(ref val2, ref this);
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
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("CommandInfo", racingBetsCommandBase.LogInfo());
				buffer2[1] = ("CommandIndex", racingBetsCommandBase.CommandIndex);
				buffer2[2] = ("CommandType", racingBetsCommandBase.CommandType);
				instance2.Info((ELogModule)240, (ELogAuthor)59, "Command Finish", (ReadOnlySpan<(string, object)>)buffer2);
				racingBetsCommandBase.OnDeActive();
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

	private static int SelfIncrementId;

	protected List<BulletScreenTimes> BulletScreenTimes = new List<BulletScreenTimes>();

	public int CommandIndex { get; set; }

	public abstract ERacingBetsCommandType CommandType { get; }

	public int ActionIndex { get; set; }

	public bool IsAborted { get; set; }

	static RacingBetsCommandBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RacingBetsCommandBase()
	{
		CommandIndex = ++SelfIncrementId;
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__20))]
	public UniTask Execute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void OnActive()
	{
	}

	public virtual void OnDeActive()
	{
	}

	public virtual UniTask OnExecute()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual string LogInfo()
	{
		return "RacingBetsCommandBase";
	}

	public void PushBulletScreenTimes(List<BulletScreenTimes> bulletScreenTimes)
	{
		BulletScreenTimes = bulletScreenTimes;
	}

	protected int GetRandomBulletScreen(List<BulletScreenTimes> bulletScreenTimes)
	{
		int num = 0;
		foreach (BulletScreenTimes bulletScreenTime in bulletScreenTimes)
		{
			num += bulletScreenTime.Num;
		}
		if (num == 0)
		{
			return 0;
		}
		int num2 = Random.Shared.Next(num);
		foreach (BulletScreenTimes bulletScreenTime2 in bulletScreenTimes)
		{
			if (num2 < bulletScreenTime2.Num)
			{
				int num3 = bulletScreenTime2.Num;
				bulletScreenTime2.Num = num3 - 1;
				return bulletScreenTime2.BulletScreenId;
			}
			num2 -= bulletScreenTime2.Num;
		}
		return 0;
	}

	private void BroadcastBulletScreen()
	{
		List<int> list = new List<int>();
		int num = 0;
		while ((num = GetRandomBulletScreen(BulletScreenTimes)) != 0)
		{
			list.Add(num);
		}
		if (list.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnRacingBetsPushBulletScreen, (IReadOnlyList<int>)list, false);
		}
	}
}
