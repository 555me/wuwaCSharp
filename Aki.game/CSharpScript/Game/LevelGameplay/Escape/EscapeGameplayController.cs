using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Framework;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.Escape;

[Controller(0)]
[TickController(0)]
public sealed class EscapeGameplayController : ControllerBase
{
	private enum EEscapeGameplayRuntimeState
	{
		Initializing,
		Active,
		Ending
	}

	private sealed class RuntimeEntry
	{
		public readonly int RuntimeId;

		public readonly IEscapeGameplayRuntime Runtime;

		public Action<EEscapeGameplayResult>? ResultCallback;

		public Action<EEscapeGameplayResult>? ResultHandler;

		public Action? EndHandler;

		public EEscapeGameplayRuntimeState State;

		public bool ResultReported;

		public RuntimeEntry(int runtimeId, IEscapeGameplayRuntime runtime, Action<EEscapeGameplayResult> resultCallback)
		{
			RuntimeId = runtimeId;
			Runtime = runtime;
			ResultCallback = resultCallback;
			State = EEscapeGameplayRuntimeState.Initializing;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeRuntimeAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RuntimeEntry entry;

		public EscapeGameplayController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EscapeGameplayController escapeGameplayController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = entry.Runtime.InitializeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitializeRuntimeAsync_003Ed__13>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					if (escapeGameplayController.IsCurrent(entry))
					{
						if (!result)
						{
							escapeGameplayController.Stop(entry);
						}
						else
						{
							if (entry.State == EEscapeGameplayRuntimeState.Initializing)
							{
								entry.State = EEscapeGameplayRuntimeState.Active;
							}
							escapeGameplayController.RefreshTickState();
						}
					}
				}
				catch (Exception ex)
				{
					if (escapeGameplayController.IsCurrent(entry))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("RuntimeId", entry.RuntimeId);
						buffer[1] = ("RuntimeType", entry.Runtime.GetType().Name);
						instance.ErrorWithStack((ELogModule)109, (ELogAuthor)101, "[EscapeGameplay] 初始化失败", ex, (ReadOnlySpan<(string, object)>)buffer);
						escapeGameplayController.Stop(entry);
					}
				}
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

	private readonly Dictionary<int, RuntimeEntry> RuntimeEntries = new Dictionary<int, RuntimeEntry>();

	private readonly List<RuntimeEntry> TickEntries = new List<RuntimeEntry>();

	private int NextRuntimeId = 1;

	private static EscapeGameplayController? _Instance;

	public static EscapeGameplayController Instance => _Instance;

	protected override bool OnInit()
	{
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override bool OnClear()
	{
		StopAll();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		StopAll();
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickEntries.Clear();
		foreach (RuntimeEntry value in RuntimeEntries.Values)
		{
			if (CanTick(value))
			{
				TickEntries.Add(value);
			}
		}
		foreach (RuntimeEntry tickEntry in TickEntries)
		{
			if (IsCurrent(tickEntry) && CanTick(tickEntry))
			{
				try
				{
					tickEntry.Runtime.Tick(delta);
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("RuntimeId", tickEntry.RuntimeId);
					buffer[1] = ("RuntimeType", tickEntry.Runtime.GetType().Name);
					instance.ErrorWithStack((ELogModule)109, (ELogAuthor)101, "[EscapeGameplay] Tick 失败", ex, (ReadOnlySpan<(string, object)>)buffer);
					TryReportResult(tickEntry, EEscapeGameplayResult.Failure);
					Stop(tickEntry);
				}
			}
		}
		TickEntries.Clear();
		RefreshTickState();
	}

	internal int Start(IEscapeGameplayRuntime runtime, Action<EEscapeGameplayResult> resultCallback)
	{
		return StartInternal(runtime, resultCallback, uniqueRuntimeType: false);
	}

	internal int StartUnique(IEscapeGameplayRuntime runtime, Action<EEscapeGameplayResult> resultCallback)
	{
		return StartInternal(runtime, resultCallback, uniqueRuntimeType: true);
	}

	private int StartInternal(IEscapeGameplayRuntime runtime, Action<EEscapeGameplayResult> resultCallback, bool uniqueRuntimeType)
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		Type type = runtime.GetType();
		foreach (RuntimeEntry value in RuntimeEntries.Values)
		{
			if (value.Runtime == runtime)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("RuntimeId", value.RuntimeId);
				buffer[1] = ("RuntimeType", type.Name);
				instance.Error((ELogModule)109, (ELogAuthor)101, "[EscapeGameplay] 同一个 Runtime 不能重复启动", (ReadOnlySpan<(string, object)>)buffer);
				return 0;
			}
			if (uniqueRuntimeType && value.Runtime.GetType() == type)
			{
				return 0;
			}
		}
		int num = AllocateRuntimeId();
		RuntimeEntry runtimeEntry = new RuntimeEntry(num, runtime, resultCallback);
		runtimeEntry.ResultHandler = (EEscapeGameplayResult result) =>
		{
			TryReportResult(runtimeEntry, result);
		};
		runtimeEntry.EndHandler = () =>
		{
			Stop(runtimeEntry);
		};
		RuntimeEntries.Add(num, runtimeEntry);
		runtime.ResultReported += runtimeEntry.ResultHandler;
		runtime.EndRequested += runtimeEntry.EndHandler;
		UniTaskExtensions.Forget(InitializeRuntimeAsync(runtimeEntry));
		return num;
	}

	internal void Stop(int runtimeId)
	{
		if (RuntimeEntries.TryGetValue(runtimeId, out RuntimeEntry value))
		{
			Stop(value);
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeRuntimeAsync_003Ed__13))]
	private UniTask InitializeRuntimeAsync(RuntimeEntry entry)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeRuntimeAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entry = entry;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeRuntimeAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryReportResult(RuntimeEntry entry, EEscapeGameplayResult result)
	{
		if (!IsCurrent(entry) || entry.State == EEscapeGameplayRuntimeState.Ending || entry.ResultReported)
		{
			return false;
		}
		entry.ResultReported = true;
		Action<EEscapeGameplayResult> resultCallback = entry.ResultCallback;
		entry.ResultCallback = null;
		try
		{
			resultCallback?.Invoke(result);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("RuntimeId", entry.RuntimeId);
			buffer[1] = ("RuntimeType", entry.Runtime.GetType().Name);
			buffer[2] = ("Result", result);
			instance.ErrorWithStack((ELogModule)109, (ELogAuthor)101, "[EscapeGameplay] 结果回调失败", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	private void Stop(RuntimeEntry entry)
	{
		if (IsCurrent(entry) && entry.State != EEscapeGameplayRuntimeState.Ending)
		{
			entry.State = EEscapeGameplayRuntimeState.Ending;
			RuntimeEntries.Remove(entry.RuntimeId);
			entry.ResultCallback = null;
			if (entry.ResultHandler != null)
			{
				entry.Runtime.ResultReported -= entry.ResultHandler;
				entry.ResultHandler = null;
			}
			if (entry.EndHandler != null)
			{
				entry.Runtime.EndRequested -= entry.EndHandler;
				entry.EndHandler = null;
			}
			try
			{
				entry.Runtime.OnClear();
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("RuntimeId", entry.RuntimeId);
				buffer[1] = ("RuntimeType", entry.Runtime.GetType().Name);
				instance.ErrorWithStack((ELogModule)109, (ELogAuthor)101, "[EscapeGameplay] 清理失败", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
			RefreshTickState();
		}
	}

	private void StopAll()
	{
		RuntimeEntry[] array = NoLinq.ToArray<RuntimeEntry>((IEnumerable<RuntimeEntry>)RuntimeEntries.Values);
		foreach (RuntimeEntry entry in array)
		{
			Stop(entry);
		}
		RuntimeEntries.Clear();
		TickEntries.Clear();
		((ControllerBase)this).PauseTick();
	}

	private int AllocateRuntimeId()
	{
		while (NextRuntimeId == 0 || RuntimeEntries.ContainsKey(NextRuntimeId))
		{
			NextRuntimeId++;
		}
		int nextRuntimeId = NextRuntimeId;
		NextRuntimeId++;
		return nextRuntimeId;
	}

	private bool IsCurrent(RuntimeEntry entry)
	{
		if (RuntimeEntries.TryGetValue(entry.RuntimeId, out RuntimeEntry value))
		{
			return value == entry;
		}
		return false;
	}

	private static bool CanTick(RuntimeEntry entry)
	{
		return entry.State == EEscapeGameplayRuntimeState.Active;
	}

	private void RefreshTickState()
	{
		foreach (RuntimeEntry value in RuntimeEntries.Values)
		{
			if (CanTick(value))
			{
				((ControllerBase)this).ResumeTick();
				return;
			}
		}
		((ControllerBase)this).PauseTick();
	}

	public static EscapeGameplayController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new EscapeGameplayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EscapeGameplayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
