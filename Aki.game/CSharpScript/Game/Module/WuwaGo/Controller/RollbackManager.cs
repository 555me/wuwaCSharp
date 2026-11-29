using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Controller;

public class RollbackManager
{
	private class RestoreJob
	{
		public required IReadOnlyList<IRollbackCapture> Captures;

		public int Index;

		public required Action OnDone;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRestoreCapturesAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RollbackManager _003C_003E4__this;

		public IReadOnlyList<IRollbackCapture> captures;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RollbackManager rollbackManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (!rollbackManager.IsRestoring)
				{
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					rollbackManager.StartRestoreJob(captures, () =>
					{
						tcs.TrySetResult();
					});
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestoreCapturesAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRestoreSavePointInternalAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RollbackManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RollbackManager rollbackManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (rollbackManager.SavePointSnapshot != null)
				{
					rollbackManager.HasUnrolledDrops = false;
					rollbackManager.GameMode.OnRollbackTriggered();
					UniTask val2 = rollbackManager.RestoreCapturesAsync(rollbackManager.SavePointSnapshot);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestoreSavePointInternalAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRollbackToLastStepAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RollbackManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RollbackManager rollbackManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014a;
				}
				if (!rollbackManager.IsRestoring)
				{
					WuWaGoRollbackSnapshot wuWaGoRollbackSnapshot = null;
					if (rollbackManager.Stack.Count > 0)
					{
						List<WuWaGoRollbackSnapshot> stack = rollbackManager.Stack;
						wuWaGoRollbackSnapshot = stack[stack.Count - 1];
						rollbackManager.Stack.RemoveAt(rollbackManager.Stack.Count - 1);
					}
					UniTask val2;
					if (wuWaGoRollbackSnapshot != null)
					{
						rollbackManager.GameMode.OnRollbackTriggered();
						rollbackManager.GameData.Round = wuWaGoRollbackSnapshot.Round;
						val2 = rollbackManager.RestoreCapturesAsync(wuWaGoRollbackSnapshot.GetCaptures());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRollbackToLastStepAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_00e4;
					}
					if (rollbackManager.HasUnrolledDrops)
					{
						val2 = rollbackManager.RestoreSavePointInternalAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRollbackToLastStepAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_014a;
					}
				}
				goto end_IL_000e;
				IL_014a:
				val.GetResult();
				goto end_IL_000e;
				IL_00e4:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRollbackToSavePointAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RollbackManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RollbackManager rollbackManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (!rollbackManager.IsRestoring)
				{
					rollbackManager.GameData.RollbackPreStates.Discard();
					rollbackManager.Stack.Clear();
					UniTask val2 = rollbackManager.RestoreSavePointInternalAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRollbackToSavePointAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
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

	private const int DEFAULT_MAX_ROLLBACK_COUNT = 3;

	private const int DEFAULT_RESTORE_BATCH_SIZE = 16;

	private readonly List<WuWaGoRollbackSnapshot> Stack = new List<WuWaGoRollbackSnapshot>();

	private IReadOnlyList<IRollbackCapture>? SavePointSnapshot;

	private bool HasUnrolledDrops;

	private bool LastEmittedAvailable;

	private bool IsAcceptingInput;

	private RestoreJob? CurrentRestoreJob;

	private readonly WuWaGoGameModeBase GameMode;

	private readonly WuWaGoGameData GameData;

	public int Count => Stack.Count;

	public bool IsAvailable
	{
		get
		{
			if (!IsRestoring && IsAcceptingInput)
			{
				if (Stack.Count <= 0)
				{
					return HasUnrolledDrops;
				}
				return true;
			}
			return false;
		}
	}

	public bool IsRestoring => CurrentRestoreJob != null;

	public RollbackManager(WuWaGoGameModeBase gameMode, WuWaGoGameData gameData)
	{
		GameMode = gameMode;
		GameData = gameData;
		GameData.RollbackPreStates.RegisterCommitHandler(HandleCommit);
	}

	public void SetAcceptingInput(bool accept)
	{
		if (IsAcceptingInput != accept)
		{
			IsAcceptingInput = accept;
			RefreshAvailable();
		}
	}

	public void BeginPlayerActionTracking()
	{
		if (GetMaxRollbackCount() > 0)
		{
			GameData.RollbackPreStates.Begin();
		}
	}

	public void FlushPendingPlayerActionTracking()
	{
		GameData.RollbackPreStates.FlushPendingCommit();
	}

	public void ResetPlayerActionCaptures()
	{
		GameData.RollbackPreStates.ResetCaptures();
	}

	public void ResetForSavePoint()
	{
		GameData.RollbackPreStates.Discard();
		Stack.Clear();
		HasUnrolledDrops = false;
		CaptureSavePointSnapshot();
		RefreshAvailable();
	}

	public void CaptureSavePointSnapshot()
	{
		SavePointSnapshot = CaptureAllUnits(GameData);
	}

	public IReadOnlyList<IRollbackCapture>? GetSavePointSnapshot()
	{
		return SavePointSnapshot;
	}

	[AsyncStateMachine(typeof(_003CRollbackToLastStepAsync_003Ed__25))]
	public UniTask RollbackToLastStepAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRollbackToLastStepAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRollbackToLastStepAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRollbackToSavePointAsync_003Ed__26))]
	public UniTask RollbackToSavePointAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRollbackToSavePointAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRollbackToSavePointAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static List<IRollbackCapture> CaptureAllUnits(WuWaGoGameData gameData)
	{
		List<IRollbackCapture> list = new List<IRollbackCapture>();
		WuWaGoMainControlRole mainControlRole = gameData.MainControlRole;
		IRollbackCapture rollbackCapture = mainControlRole?.CaptureRollback();
		if (rollbackCapture != null)
		{
			list.Add(rollbackCapture);
		}
		foreach (WuWaGoBaseUnit value in gameData.AllUnits.Values)
		{
			if (value != mainControlRole)
			{
				IRollbackCapture rollbackCapture2 = value.CaptureRollback();
				if (rollbackCapture2 != null)
				{
					list.Add(rollbackCapture2);
				}
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CRestoreCapturesAsync_003Ed__28))]
	public UniTask RestoreCapturesAsync(IReadOnlyList<IRollbackCapture> captures)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRestoreCapturesAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.captures = captures;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestoreCapturesAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TickYield()
	{
		if (CurrentRestoreJob != null)
		{
			AdvanceRestoreJob();
		}
	}

	public void RefreshAvailable()
	{
		bool isAvailable = IsAvailable;
		if (isAvailable != LastEmittedAvailable)
		{
			LastEmittedAvailable = isAvailable;
			EventSystem.Instance.Emit(EEventName.OnWuWaGoRollbackAvailable, isAvailable);
		}
	}

	public void Clear()
	{
		Stack.Clear();
		SavePointSnapshot = null;
		HasUnrolledDrops = false;
		LastEmittedAvailable = false;
		IsAcceptingInput = false;
		if (CurrentRestoreJob != null)
		{
			RestoreJob? currentRestoreJob = CurrentRestoreJob;
			CurrentRestoreJob = null;
			GameData.RollbackPreStates.SetSuppressed(suppressed: false);
			GameData.EndGridLinkBatch();
			currentRestoreJob.OnDone();
		}
		GameData.RollbackPreStates.Discard();
	}

	private void HandleCommit(Dictionary<int, IRollbackCapture> captures)
	{
		if (captures.Count != 0)
		{
			WuWaGoRollbackSnapshot item = WuWaGoRollbackSnapshot.CreateFromCaptures(GameData.Round, captures);
			Stack.Add(item);
			int maxRollbackCount = GetMaxRollbackCount();
			if (Stack.Count > maxRollbackCount)
			{
				Stack.RemoveAt(0);
				HasUnrolledDrops = true;
			}
			RefreshAvailable();
		}
	}

	[AsyncStateMachine(typeof(_003CRestoreSavePointInternalAsync_003Ed__33))]
	private UniTask RestoreSavePointInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRestoreSavePointInternalAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestoreSavePointInternalAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StartRestoreJob(IReadOnlyList<IRollbackCapture> captures, Action onDone)
	{
		GameData.RollbackPreStates.Discard();
		GameData.BeginGridLinkBatch();
		GameData.RollbackPreStates.SetSuppressed(suppressed: true);
		CurrentRestoreJob = new RestoreJob
		{
			Captures = captures,
			Index = 0,
			OnDone = onDone
		};
		RefreshAvailable();
		if (captures.Count == 0)
		{
			FinishRestoreJob();
		}
	}

	private void AdvanceRestoreJob()
	{
		RestoreJob currentRestoreJob = CurrentRestoreJob;
		int num = 16;
		int num2 = Math.Min(currentRestoreJob.Index + num, currentRestoreJob.Captures.Count);
		for (int i = currentRestoreJob.Index; i < num2; i++)
		{
			currentRestoreJob.Captures[i].Restore();
		}
		currentRestoreJob.Index = num2;
		if (num2 >= currentRestoreJob.Captures.Count)
		{
			FinishRestoreJob();
		}
	}

	private void FinishRestoreJob()
	{
		RestoreJob? currentRestoreJob = CurrentRestoreJob;
		CurrentRestoreJob = null;
		GameData.RollbackPreStates.SetSuppressed(suppressed: false);
		GameData.RebuildGirdsMap();
		GameData.EndGridLinkBatch();
		GameMode.NotifyGameplayEntityLinkServiceRollbackRestore();
		GameMode.RestoreDeactivatedRoleControllersFromRollback();
		GameMode.NotifyAllControllersRollbackRestore();
		RefreshAvailable();
		currentRestoreJob.OnDone();
	}

	private int GetMaxRollbackCount()
	{
		return WuWaGoGlobal.Setting?.MaxRollbackCount ?? 3;
	}
}
