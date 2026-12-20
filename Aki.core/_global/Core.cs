using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class Core : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UGameInstance gameInstance;

		public Core _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Core core = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				}
				Log.Instance.Info((ELogModule)8, (ELogAuthor)1, LogoDefine.Instance.LOGO, default(ReadOnlySpan<(string, object)>));
				Log.Instance.Info((ELogModule)8, (ELogAuthor)1, Info.Instance.Version, default(ReadOnlySpan<(string, object)>));
				Log.Instance.SetLevel(ELogLevel.Info);
				Stat.EnableCreateWithStack = false;
				GameBudgetInterfaceController.Instance.InitializeEnvironment(UObjectGlobals.GetWorld((UObject)(object)gameInstance));
				FKuroCycleCounter.InitializeEnvironment();
				PerfSight.Instance.Initialize();
				Time.Instance.Initialize();
				UniTask val2;
				if (Net.Instance.Initialize())
				{
					TickSystem.Instance.Add(core.TickPriority2, "CorePriority2", (ETickingGroup)0, tickEvenPaused: true, 2);
					TickSystem.Instance.Add(core.TickPriority1, "CorePriority1", (ETickingGroup)0, tickEvenPaused: true, 1);
					TickSystem.Instance.Add(core.Tick, "Core", (ETickingGroup)0, tickEvenPaused: true);
					TickSystem.Instance.Add(core.AfterTick, "Core", (ETickingGroup)4, tickEvenPaused: true);
					val2 = core.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_01a2;
				}
				Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "Net初始化失败", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_022d:
				val.GetResult();
				ObjectSystem.Instance.Initialize();
				EntitySystem.Instance.Initialize();
				EntityComponentSystem.Instance.Initialize();
				Application.Instance.Initialize();
				ActorSystem.Instance.Initialize();
				EffectEnvironment.Instance.Initialize();
				result = true;
				goto end_IL_000e;
				IL_01a2:
				val.GetResult();
				if (ConfigStatementRegister.Init())
				{
					val2 = core.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_022d;
				}
				Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "ConfigStatement初始化失败", default(ReadOnlySpan<(string, object)>));
				result = false;
				end_IL_000e:;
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

	private readonly HashSet<Action<float>> PreTickFunctions = new HashSet<Action<float>>();

	private int NextTickedPriority = 2;

	public bool ForbiddenTickPriority;

	private static Core? _instance;

	public static Core Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Core();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__1))]
	public UniTask<bool> Initialize(UGameInstance gameInstance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.gameInstance = gameInstance;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TickPriority2(float delta)
	{
		if (!ForbiddenTickPriority)
		{
			NextTickedPriority = 1;
			Time.Instance.Tick(delta);
		}
	}

	public void TickPriority1(float delta)
	{
		if (NextTickedPriority == 1)
		{
			NextTickedPriority = 0;
		}
		else
		{
			ForbiddenTickPriority = true;
		}
	}

	public void Tick(float delta)
	{
		if (NextTickedPriority != 0)
		{
			Time.Instance.Tick(delta);
			ForbiddenTickPriority = true;
		}
		NextTickedPriority = -1;
		CycleCounter.Instance.RefreshState();
		float num = delta / 1000f;
		Net.Instance.Tick(num);
		if (!TickSystem.Instance.IsPaused)
		{
			foreach (Action<float> preTickFunction in PreTickFunctions)
			{
				preTickFunction(delta);
			}
		}
		TimerSystem.Instance.Tick(delta);
		TimerSystem.FlowTimeInstance.Tick(delta * Time.Instance.TimeDilation * Time.Instance.FlowTimeDilation);
		TimerSystem.GameplayTimeInstance.Tick(delta * Time.Instance.InverseSelfCenteredTimeDilation);
		double serverTimeStamp = Time.Instance.ServerTimeStamp;
		double delta2 = serverTimeStamp - Time.Instance.LastServerTime;
		Time.Instance.LastServerTime = serverTimeStamp;
		TimerSystem.RealTimeInstance.Tick(delta2);
		if (!TickSystem.Instance.IsPaused)
		{
			EffectEnvironment.Instance.Tick(delta, Info.Instance.World);
			if (Info.Instance.EnableForceTick)
			{
				EntitySystem.Instance.ForceTick(delta);
			}
			GameBudgetInterfaceController.UpdateBudgetTime(delta);
		}
		GameBudgetInterfaceController.Instance.UpdateOnceBucketPolicy();
		UKuroGameBudgetAllocatorCSharpInterface.TickOutside(num);
		if (!TickSystem.Instance.IsPaused)
		{
			EntitySystem.Instance.Tick(delta);
		}
	}

	public void AfterTick(float delta)
	{
		NextTickedPriority = 2;
		ForbiddenTickPriority = false;
		if (!TickSystem.Instance.IsPaused && Info.Instance.EnableForceTick)
		{
			EntitySystem.Instance.ForceAfterTick(delta);
		}
		UKuroGameBudgetAllocatorCSharpInterface.AfterTickOutside(delta / 1000f);
		if (!TickSystem.Instance.IsPaused)
		{
			EntitySystem.Instance.AfterTick(delta);
		}
	}

	public void RegisterPreTick(Action<float> func)
	{
		if (PreTickFunctions.Contains(func))
		{
			Log.Instance.Warn((ELogModule)8, (ELogAuthor)7, "[Core.RegisterPreTickFunctions] 已经注册过PreTickfunc", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			PreTickFunctions.Add(func);
		}
	}

	public void UnRegisterPreTick(Action<float> func)
	{
		if (!PreTickFunctions.Contains(func))
		{
			Log.Instance.Warn((ELogModule)8, (ELogAuthor)7, "[Core.UnRegisterPreTick] 未注册的PreTickfunc", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			PreTickFunctions.Remove(func);
		}
	}

	private UniTask WaitFrame()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		TimerSystem.Instance.Next((float _) =>
		{
			tcs.TrySetResult();
		});
		return tcs.Task;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Core? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Core()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
