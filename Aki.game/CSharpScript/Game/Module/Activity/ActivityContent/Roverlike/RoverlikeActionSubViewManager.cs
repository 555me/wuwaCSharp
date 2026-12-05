using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeActionSubViewManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CAddSubView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass15_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_0239: Unknown result type (might be due to invalid IL or missing references)
				//IL_023e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0246: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_0203: Unknown result type (might be due to invalid IL or missing references)
				//IL_0207: Unknown result type (might be due to invalid IL or missing references)
				//IL_020c: Unknown result type (might be due to invalid IL or missing references)
				//IL_018c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0191: Unknown result type (might be due to invalid IL or missing references)
				//IL_0195: Unknown result type (might be due to invalid IL or missing references)
				//IL_019a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0221: Unknown result type (might be due to invalid IL or missing references)
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_01af: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_0097: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass15_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					Awaiter<bool> val;
					Log instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer;
					UniTask val3;
					switch (num)
					{
					default:
						if (!obj._003C_003E4__this.IsDisposed && !obj.subView.Finished)
						{
							obj.subView.SetState(ERoverlikeActionSubViewState.Action);
							RoverlikeActionSubViewBase topActiveSubView = obj._003C_003E4__this.GetTopActiveSubView();
							if (topActiveSubView != null && topActiveSubView != obj.subView && topActiveSubView.IsShowOrShowing)
							{
								topActiveSubView.OnCoveredBySubView();
								val = topActiveSubView.HideAsync().GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CAddSubView_003Eb__0_003Ed>(ref val, ref this);
									return;
								}
								goto IL_00cc;
							}
							goto IL_00d4;
						}
						goto end_IL_000e;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cc;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e6;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00cc:
						val.GetResult();
						goto IL_00d4;
						IL_00d4:
						instance = Log.Instance;
						buffer = default;
						buffer[0] = ("IncId", obj.incId);
						buffer[1] = ("Type", obj.subView.SubViewType.ToEnumString());
						buffer[2] = ("StackSize", obj._003C_003E4__this.SubViewStack.Count);
						instance.Info((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 新增行为子界面", (ReadOnlySpan<(string, object)>)buffer);
						val3 = obj.subView.CreateByResourceIdAsync(obj.subView.ResourceId, obj._003C_003E4__this.HostParentItem);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CAddSubView_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_01e6;
						IL_01e6:
						val2.GetResult();
						obj.subView.OnRefreshSubView();
						val = obj.subView.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CAddSubView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
					}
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

		public RoverlikeActionSubViewManager _003C_003E4__this;

		public RoverlikeActionSubViewBase subView;

		public int incId;

		[AsyncStateMachine(typeof(_003C_003CAddSubView_003Eb__0_003Ed))]
		internal UniTask _003CAddSubView_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CAddSubView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CAddSubView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CFinishSubView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass16_0 _003C_003E4__this;

			private RoverlikeActionSubViewBase _003CnextTop_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0160: Unknown result type (might be due to invalid IL or missing references)
				//IL_0165: Unknown result type (might be due to invalid IL or missing references)
				//IL_016c: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_01af: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0124: Unknown result type (might be due to invalid IL or missing references)
				//IL_0129: Unknown result type (might be due to invalid IL or missing references)
				//IL_012d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0132: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Unknown result type (might be due to invalid IL or missing references)
				//IL_0147: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass16_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017b;
					}
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0203;
					}
					if (!obj._003C_003E4__this.IsDisposed && !obj.subView.Finished)
					{
						obj.subView.SetState(ERoverlikeActionSubViewState.Finished);
						obj._003C_003E4__this.GetActionStack()?.Pop(obj.subView);
						obj._003C_003E4__this.RemoveFromStack(obj.subView);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("IncId", obj.incId);
						buffer[1] = ("Type", obj.subView.SubViewType.ToEnumString());
						buffer[2] = ("StackSize", obj._003C_003E4__this.SubViewStack.Count);
						instance.Info((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 行为子界面完成", (ReadOnlySpan<(string, object)>)buffer);
						if (obj.subView.IsShowOrShowing)
						{
							val = obj.subView.HideAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CFinishSubView_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_017b;
						}
						goto IL_021d;
					}
					goto end_IL_000e;
					IL_017b:
					val.GetResult();
					_003CnextTop_003E5__2 = obj._003C_003E4__this.GetTopActiveSubView();
					if (_003CnextTop_003E5__2 != null && !_003CnextTop_003E5__2.IsShowOrShowing)
					{
						val = _003CnextTop_003E5__2.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CFinishSubView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0203;
					}
					goto IL_0216;
					IL_0203:
					val.GetResult();
					_003CnextTop_003E5__2.OnUncoveredSubView();
					goto IL_0216;
					IL_021d:
					obj._003C_003E4__this.CheckAllFinished();
					goto end_IL_000e;
					IL_0216:
					_003CnextTop_003E5__2 = null;
					goto IL_021d;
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

		public RoverlikeActionSubViewManager _003C_003E4__this;

		public RoverlikeActionSubViewBase subView;

		public int incId;

		[AsyncStateMachine(typeof(_003C_003CFinishSubView_003Eb__0_003Ed))]
		internal UniTask _003CFinishSubView_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CFinishSubView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CFinishSubView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private readonly List<RoverlikeActionSubViewBase> SubViewStack = new List<RoverlikeActionSubViewBase>();

	private readonly Dictionary<int, RoverlikeActionSubViewBase> SubViewMap = new Dictionary<int, RoverlikeActionSubViewBase>();

	private readonly UiAsyncTaskManager TaskManager = new UiAsyncTaskManager();

	private readonly List<UiAsyncTask> PendingTasks = new List<UiAsyncTask>();

	private readonly Dictionary<int, UiAsyncTask> PendingTaskMap = new Dictionary<int, UiAsyncTask>();

	private int NextIncId = 1;

	public bool IsDisposed;

	private UUIItem? HostParentItem;

	private bool IsHostReadyInternal;

	private RoverlikeBattleTopPanel? ActionTopPanel;

	public Action? OnAllSubViewsFinished;

	public bool HostReady => IsHostReadyInternal;

	public void RegisterHost(UUIItem hostViewItem)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		HostParentItem = hostViewItem;
		IsHostReadyInternal = true;
		foreach (UiAsyncTask pendingTask in PendingTasks)
		{
			TaskManager.RunTask(pendingTask);
		}
		PendingTasks.Clear();
		PendingTaskMap.Clear();
	}

	public void UnregisterHost()
	{
		FinishAllSubView();
		OnAllSubViewsFinished = null;
		IsHostReadyInternal = false;
		HostParentItem = null;
		ActionTopPanel = null;
	}

	public void RegisterTopPanel(RoverlikeBattleTopPanel panel)
	{
		ActionTopPanel = panel;
	}

	public RoverlikeBattleTopPanel? GetActionTopPanel()
	{
		return ActionTopPanel;
	}

	public int AddSubView(ERoverActionSubViewType type, object? openParam = null)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		if (IsDisposed)
		{
			return -1;
		}
		CS_0024_003C_003E8__locals14.incId = NextIncId++;
		CS_0024_003C_003E8__locals14.subView = RoverlikeActionSubViewFactory.CreateSubView(type);
		if (CS_0024_003C_003E8__locals14.subView == null)
		{
			Log.Instance.Error((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 未注册的子界面类型", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			return -1;
		}
		CS_0024_003C_003E8__locals14.subView.IncId = CS_0024_003C_003E8__locals14.incId;
		CS_0024_003C_003E8__locals14.subView.OpenParam = openParam;
		SubViewStack.Add(CS_0024_003C_003E8__locals14.subView);
		SubViewMap[CS_0024_003C_003E8__locals14.incId] = CS_0024_003C_003E8__locals14.subView;
		GetActionStack()?.Push(CS_0024_003C_003E8__locals14.subView);
		UiAsyncTask uiAsyncTask = new UiAsyncTask("RoverlikeActionSubView.Create", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass15_0._003C_003CAddSubView_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass15_0._003C_003CAddSubView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals14;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass15_0._003C_003CAddSubView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		if (IsHostReadyInternal)
		{
			TaskManager.RunTask(uiAsyncTask);
		}
		else
		{
			PendingTasks.Add(uiAsyncTask);
			PendingTaskMap[CS_0024_003C_003E8__locals14.incId] = uiAsyncTask;
		}
		return CS_0024_003C_003E8__locals14.incId;
	}

	public void FinishSubView(int incId)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.incId = incId;
		if (IsDisposed || !SubViewMap.TryGetValue(CS_0024_003C_003E8__locals8.incId, out CS_0024_003C_003E8__locals8.subView) || CS_0024_003C_003E8__locals8.subView.Finished)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals8.subView.State == ERoverlikeActionSubViewState.Wait)
		{
			FinishWaitingSubView(CS_0024_003C_003E8__locals8.subView);
			CheckAllFinished();
			return;
		}
		UiAsyncTask task = new UiAsyncTask("RoverlikeActionSubView.Finish", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003CFinishSubView_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass16_0._003C_003CFinishSubView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003CFinishSubView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskManager.RunTask(task);
	}

	public void FinishAllSubView()
	{
		if (IsDisposed)
		{
			return;
		}
		for (int num = SubViewStack.Count - 1; num >= 0; num--)
		{
			RoverlikeActionSubViewBase roverlikeActionSubViewBase = SubViewStack[num];
			if (!roverlikeActionSubViewBase.Finished)
			{
				if (roverlikeActionSubViewBase.State == ERoverlikeActionSubViewState.Wait)
				{
					FinishWaitingSubView(roverlikeActionSubViewBase);
				}
				else
				{
					roverlikeActionSubViewBase.SetState(ERoverlikeActionSubViewState.Finished);
					GetActionStack()?.Pop(roverlikeActionSubViewBase);
					RemoveFromStack(roverlikeActionSubViewBase);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("IncId", roverlikeActionSubViewBase.IncId);
					buffer[1] = ("Type", roverlikeActionSubViewBase.SubViewType.ToEnumString());
					buffer[2] = ("StackSize", SubViewStack.Count);
					instance.Info((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 完成行为子界面", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	public RoverlikeActionSubViewBase? GetCurrentSubView()
	{
		if (SubViewStack.Count == 0)
		{
			return null;
		}
		return SubViewStack[SubViewStack.Count - 1];
	}

	public RoverlikeActionSubViewBase? GetSubViewByIncId(int incId)
	{
		SubViewMap.TryGetValue(incId, out RoverlikeActionSubViewBase value);
		return value;
	}

	public bool HasSubViews()
	{
		return SubViewStack.Count > 0;
	}

	public void Dispose()
	{
		if (!IsDisposed)
		{
			IsDisposed = true;
			TaskManager.CancelAllTask();
			PendingTasks.Clear();
			PendingTaskMap.Clear();
			SubViewStack.Clear();
			SubViewMap.Clear();
			HostParentItem = null;
			IsHostReadyInternal = false;
			ActionTopPanel = null;
			OnAllSubViewsFinished = null;
		}
	}

	private RoverlikeActionSubViewBase? GetTopActiveSubView()
	{
		for (int num = SubViewStack.Count - 1; num >= 0; num--)
		{
			if (!SubViewStack[num].Finished)
			{
				return SubViewStack[num];
			}
		}
		return null;
	}

	private void CheckAllFinished()
	{
		if (SubViewStack.Count <= 0)
		{
			OnAllSubViewsFinished?.Invoke();
			UnregisterHost();
		}
	}

	private void FinishWaitingSubView(RoverlikeActionSubViewBase subView)
	{
		int incId = subView.IncId;
		if (PendingTaskMap.TryGetValue(incId, out UiAsyncTask value))
		{
			int num = -1;
			for (int i = 0; i < PendingTasks.Count; i++)
			{
				if (PendingTasks[i] == value)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				PendingTasks.RemoveAt(num);
			}
			PendingTaskMap.Remove(incId);
		}
		subView.SetState(ERoverlikeActionSubViewState.Finished);
		GetActionStack()?.Pop(subView);
		RemoveFromStack(subView);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("IncId", incId);
		buffer[1] = ("Type", subView.SubViewType.ToEnumString());
		buffer[2] = ("StackSize", SubViewStack.Count);
		instance.Info((ELogModule)339, (ELogAuthor)38, "[俯视角肉鸽] 取消未创建的子界面", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void RemoveFromStack(RoverlikeActionSubViewBase subView)
	{
		int num = -1;
		for (int i = 0; i < SubViewStack.Count; i++)
		{
			if (SubViewStack[i] == subView)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			SubViewStack.RemoveAt(num);
		}
		SubViewMap.Remove(subView.IncId);
	}

	private RoverlikeActionStack? GetActionStack()
	{
		return RoverlikeModel.Instance?.ActionStack;
	}
}
