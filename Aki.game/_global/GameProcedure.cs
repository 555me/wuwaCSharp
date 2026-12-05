using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Common;
using CSharpScript.Core.Common;
using CSharpScript.Core.Common.Generated;
using CSharpScript.Core.Utils;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Util;
using CSharpScript.ThirdParty.UniTaskExtensions;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public static class GameProcedure
{
	public class GameProcedureDefine : IStaticVariableResetter
	{
		public static Action Advance;

		public static bool Inited { get; set; }

		static GameProcedureDefine()
		{
			StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		}

		public static void CreateStaticDefaultValue()
		{
		}

		public static void ResetStaticDefaultValue()
		{
			Inited = false;
			Advance = null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFrameCallAsyncGenerator_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Delegate func;

		public UGameInstance instance;

		public bool bMonitorTime;

		public string callName;

		private DateTime _003CstartTime_003E5__2;

		private int _003CstepIndex_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CstartTime_003E5__2 = DateTime.Now;
					_003CstepIndex_003E5__3 = 0;
					if (func is Func<UGameInstance, UniTask>)
					{
						val2 = ((Func<UGameInstance, UniTask>)func)(instance);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFrameCallAsyncGenerator_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_009f;
					}
					goto IL_00a6;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0114:
					val.GetResult();
					goto IL_011b;
					IL_011b:
					if (bMonitorTime)
					{
						DateTime now = DateTime.Now;
						if ((now - _003CstartTime_003E5__2).TotalMilliseconds > 200.0)
						{
							Log.Instance.Error((ELogModule)23, (ELogAuthor)63, $"GameProcedure：异步函数调用{callName}的第{_003CstepIndex_003E5__3}步耗时过长", new ReadOnlySpan<(string, object)>(("耗时(单位ms)", (object)(now - _003CstartTime_003E5__2).TotalMilliseconds)));
						}
						_003CstartTime_003E5__2 = now;
						_003CstepIndex_003E5__3++;
					}
					val2 = WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFrameCallAsyncGenerator_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_009f:
					val.GetResult();
					goto IL_00a6;
					IL_00a6:
					if (func is Func<UniTask>)
					{
						val2 = ((Func<UniTask>)func)();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFrameCallAsyncGenerator_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_0114;
					}
					goto IL_011b;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFrameImport_003Ed__5<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public UniTask<T> importTask;

		public string moduleName;

		private T _003Cmodule_003E5__2;

		private Awaiter<T> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			T result2;
			try
			{
				Awaiter val;
				Awaiter<T> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00da;
					}
					val2 = MonitorImport<T>(importTask, moduleName).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<T>, _003CFrameImport_003Ed__5<T>>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				T result = val2.GetResult();
				_003Cmodule_003E5__2 = result;
				UniTask val3 = WaitFrame();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFrameImport_003Ed__5<T>>(ref val, ref this);
					return;
				}
				goto IL_00da;
				IL_00da:
				val.GetResult();
				result2 = _003Cmodule_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodule_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodule_003E5__2 = default;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CImportAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			object result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UniTask.FromResult<bool>(true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CImportAsync_003Ed__10>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMonitorImport_003Ed__6<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public UniTask<T> importTask;

		public string moduleName;

		private DateTime _003CstartTime_003E5__2;

		private Awaiter<T> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			T result2;
			try
			{
				Awaiter<T> val;
				if (num != 0)
				{
					_003CstartTime_003E5__2 = DateTime.Now;
					val = importTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<T>, _003CMonitorImport_003Ed__6<T>>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				T result = val.GetResult();
				DateTime now = DateTime.Now;
				if ((now - _003CstartTime_003E5__2).TotalMilliseconds > 200.0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("模块名", moduleName);
					buffer[1] = ("耗时(单位ms)", (now - _003CstartTime_003E5__2).TotalMilliseconds);
					instance.Error((ELogModule)23, (ELogAuthor)63, "GameProcedure：Import 耗时过长", (ReadOnlySpan<(string, object)>)buffer);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003COnStart_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UGameInstance instance;

		private int _003Cticker_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Expected Obj, but got Unknown
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					LogLoadPhase("GameProcedure: Start");
					ResourceSystem.Instance.Initialize();
					LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)4);
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "kuro.MaxTimeForFinishDestroy 7257600", (APlayerController)null);
					LogLoadPhase("GameProcedure:InitTickSystem: Start");
					TickSystem.Instance.Initialize(instance);
					TickProcessSystem.Instance.Initialize();
					_003Cticker_003E5__2 = TickSystem.Instance.Add((Action<float>)Tick, "GameProcedure", (ETickingGroup)0, false, 0, false).Id;
					LogLoadPhase("GameProcedure:InitTickSystem: End");
					Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：预加载 UE BP 类型", default(ReadOnlySpan<(string, object)>));
					LogLoadPhase("GameProcedure:PreloadBPTypes: Start");
					ResourceSystem.Instance.PreloadSimpleTypes((Action)null);
					Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：预加载 TS BP 类型", default(ReadOnlySpan<(string, object)>));
					if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
					{
						UniTaskCompletionSource tcs = new UniTaskCompletionSource();
						ResourceSystem.Instance.PreloadOtherTypes((Action)(() =>
						{
							Log.Instance.Warn((ELogModule)23, (ELogAuthor)1, "GameProcedure：预加载 TS BP 类型 完毕", default(ReadOnlySpan<(string, object)>));
							tcs.TrySetResult();
						}));
						val3 = tcs.Task;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnStart_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_01bd;
					}
					goto IL_01c4;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bd;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026a;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033a;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03e9;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_033a:
					if (val2.GetResult())
					{
						LogLoadPhase("GameProcedure:GameStart End");
						LogLoadPhase("GameProcedure:ModuleStart Start");
						val2 = Game.Instance.ModuleStart().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnStart_003Ed__4>(ref val2, ref this);
							return;
						}
						goto IL_03e9;
					}
					Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameProcedure：初始化 Game Start 失败", default(ReadOnlySpan<(string, object)>));
					goto end_IL_0007;
					IL_01c4:
					LogLoadPhase("GameProcedure:PreloadBPTypes: End");
					Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：初始化 Core", default(ReadOnlySpan<(string, object)>));
					LogLoadPhase("GameProcedure:CoreInitialize Start");
					val2 = Core.Instance.Initialize(instance).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnStart_003Ed__4>(ref val2, ref this);
						return;
					}
					goto IL_026a;
					IL_026a:
					if (val2.GetResult())
					{
						LogLoadPhase("GameProcedure:CoreInitialize End");
						Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：初始化 Game", default(ReadOnlySpan<(string, object)>));
						LogLoadPhase("GameProcedure:GameStart Start");
						val2 = Game.Instance.Start(instance).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnStart_003Ed__4>(ref val2, ref this);
							return;
						}
						goto IL_033a;
					}
					Log.Instance.Info((ELogModule)23, (ELogAuthor)64, "GameProcedure：初始化 Core 失败", default(ReadOnlySpan<(string, object)>));
					goto end_IL_0007;
					IL_03e9:
					if (val2.GetResult())
					{
						LogLoadPhase("GameProcedure:ModuleStart End");
						Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：初始化 UI", default(ReadOnlySpan<(string, object)>));
						LogLoadPhase("GameProcedure:UiManagerInit Start");
						val3 = UiManager.Instance.Initialize();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnStart_003Ed__4>(ref val, ref this);
							return;
						}
						break;
					}
					Log.Instance.Error((ELogModule)23, (ELogAuthor)64, "GameProcedure：初始化 Game ModuleStart 失败", default(ReadOnlySpan<(string, object)>));
					goto end_IL_0007;
					IL_01bd:
					val.GetResult();
					goto IL_01c4;
				}
				val.GetResult();
				LogLoadPhase("GameProcedure:UiManagerInit End");
				GameProcedureDefine.Inited = true;
				Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：初始化完成", default(ReadOnlySpan<(string, object)>));
				Game.Instance.TickerStart();
				UPuertsBlueprintLibrary.ClearJSCache();
				LogLoadPhase("GameProcedure:Login Start");
				LoginController.Instance.DoPreLogin();
				if (!GlobalData.IsRunWithEditorStartConfig())
				{
					if (!PublicUtil.Instance.GetIsSilentLogin())
					{
						Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：开始登录", default(ReadOnlySpan<(string, object)>));
						LoginController.Instance.OpenLoginView();
					}
				}
				else
				{
					LoginController.Instance.DevLoginWithEditorConfig();
				}
				LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)4);
				TickSystem.Instance.Remove(_003Cticker_003E5__2);
				end_IL_0007:;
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
	private struct _003CWaitFrame_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					GameProcedureDefine.Advance = () =>
					{
						tcs.TrySetResult(true);
					};
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitFrame_003Ed__9>(ref val, ref this);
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

	private const int MaxFrameTime = 200;

	private static void LogLoadPhase(string name, double? time = null)
	{
	}

	public static void Start(UGameInstance gameInstance)
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		GeneratedUtils.Init();
		Info.IsCloudGameHook = () => Platform.Instance.IsCloudGame();
		Info.CloudGamePlatformHook = () => Platform.Instance.CloudGamePlatform;
		JsonSettings.GameJsonTypeInfoResolver = JsonSourceGenContext.Default;
		JsonSettings.CreateStaticDefaultValue();
		PerfSight.IsGlobalAreaHook = () => BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
		LanguageSystem.NotifyLauncherLanguageHook = (string lang) =>
		{
			if (PlatformSdkManagerNew.Instance.IsSdkOn)
			{
				PlatformSdkServer.Instance.SetLanguage(lang);
			}
			LauncherLanguageLib.Instance.SetPackageLanguage(lang);
		};
		EntityComponentConstant.ComponentTypeToIndexHook = (string typeName) => (int)((!Enum.TryParse<EComponent>(typeName, out var result)) ? ((EComponent)(-1)) : result);
		Entity.GetCreatureIdsHook = (Entity e) =>
		{
			CreatureDataComponent component = e.GetComponent<CreatureDataComponent>();
			return (CreatureDataId: component?.GetCreatureDataId(), PbDataId: component?.GetPbDataId());
		};
		GameBudgetInterfaceController.SubscribeBattleStateChangedHook = (Action<bool> h) =>
		{
			EventSystem.Instance.Add(EEventName.OnBattleStateChanged, h);
		};
		GameBudgetInterfaceController.UnsubscribeBattleStateChangedHook = (Action<bool> h) =>
		{
			EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, h);
		};
		GameBudgetInterfaceController.CenterRoleOffsetHook = (Entity e) => e.GetComponent<CharacterMorphComponent>()?.GetCenterActorLocationOffset();
		Info.Instance.Initialize(gameInstance);
		Log.Instance.ApplyPostHotPatchVerbosity();
		if (PublicUtil.Instance.GetIsSilentLogin())
		{
			DelegateUtils.CreateStaticDefaultValue();
			UnobservedExceptionHandler.Initialize(gameInstance);
			StaticVariableRegister.CreateRequiredStaticDefaultValue();
		}
		DecoratorManager.Init();
		LogAnalyzer.Instance.Initialize(true, BaseConfigController.Instance.GetPackageConfigOrDefault("Stream", (string)null));
		float pIEStartTimeInSeconds = UKuroStaticLibrary.GetPIEStartTimeInSeconds();
		LogLoadPhase("EngineInit Start", pIEStartTimeInSeconds);
		LogLoadPhase("EngineInit End");
		Log.Instance.Info((ELogModule)23, (ELogAuthor)1, "GameProcedure：启动游戏初始化", default(ReadOnlySpan<(string, object)>));
		if (!Info.Instance.IsLowMemoryDevice && !BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
		{
			JitProfile.LoadProfile(UBlueprintPathsLibrary.ProjectContentDir() + "Aki/ScriptAssemblies/jit_profile.dat");
		}
		UniTaskExtensions.Forget(OnStart(gameInstance));
	}

	[AsyncStateMachine(typeof(_003COnStart_003Ed__4))]
	private static UniTask OnStart(UGameInstance instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnStart_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.instance = instance;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnStart_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFrameImport_003Ed__5<>))]
	private unsafe static UniTask<T> FrameImport<T>(UniTask<T> importTask, string moduleName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFrameImport_003Ed__5<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj.importTask = importTask;
		obj.moduleName = moduleName;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CFrameImport_003Ed__5<T>>*)(&obj._003C_003Et__builder))->Start<_003CFrameImport_003Ed__5<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMonitorImport_003Ed__6<>))]
	private unsafe static UniTask<T> MonitorImport<T>(UniTask<T> importTask, string moduleName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMonitorImport_003Ed__6<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj.importTask = importTask;
		obj.moduleName = moduleName;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CMonitorImport_003Ed__6<T>>*)(&obj._003C_003Et__builder))->Start<_003CMonitorImport_003Ed__6<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFrameCallAsyncGenerator_003Ed__7))]
	private static UniTask FrameCallAsyncGenerator(string callName, bool bMonitorTime, Delegate func, UGameInstance? instance = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CFrameCallAsyncGenerator_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.callName = callName;
		obj.bMonitorTime = bMonitorTime;
		obj.func = func;
		obj.instance = instance;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFrameCallAsyncGenerator_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void Tick(float delta)
	{
		GameProcedureDefine.Advance?.Invoke();
		GameProcedureDefine.Advance = null;
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__9))]
	private static UniTask WaitFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFrame_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFrame_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CImportAsync_003Ed__10))]
	private static UniTask<dynamic> ImportAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CImportAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CImportAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
