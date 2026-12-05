using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class TaskGraph : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRun_003Eg__ScheduleTask_007C0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass6_0 _003C_003E4__this;

			private string _003CtaskToRunId_003E5__2;

			private IGraphNodeWithDependencies _003CtaskToRun_003E5__3;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_007b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_009d: Unknown result type (might be due to invalid IL or missing references)
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass6_0 obj = _003C_003E4__this;
				try
				{
					if (num != 0)
					{
						_003CtaskToRunId_003E5__2 = obj.priorityQueue.Pop();
						if (_003CtaskToRunId_003E5__2 == null)
						{
							throw new Exception("尝试调度一个Task的时候, 发现没货了!");
						}
						_003CtaskToRun_003E5__3 = obj._003C_003E4__this.GraphDependencyMap[_003CtaskToRunId_003E5__2];
					}
					try
					{
						Awaiter val;
						if (num == 0)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00d2;
						}
						obj.currentlyRunningTaskCount++;
						if (!_003CtaskToRun_003E5__3.Failed)
						{
							UniTask val2 = _003CtaskToRun_003E5__3.Run();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRun_003Eg__ScheduleTask_007C0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_00d2;
						}
						goto end_IL_0052;
						IL_00d2:
						val.GetResult();
						end_IL_0052:;
					}
					catch (Exception ex)
					{
						_003CtaskToRun_003E5__3.Failed = true;
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("error", ex.Message);
						buffer[1] = ("taskToRun", _003CtaskToRun_003E5__3);
						instance.Error((ELogModule)39, (ELogAuthor)73, "TaskGraph执行异常", (ReadOnlySpan<(string, object)>)buffer);
						throw;
					}
					finally
					{
						if (num < 0 && (obj.options?.ContinueEvenFail ?? (!_003CtaskToRun_003E5__3.Failed)))
						{
							obj.currentlyRunningTaskCount--;
							HashSet<string>.Enumerator enumerator = _003CtaskToRun_003E5__3.DependedOnBy.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									string current = enumerator.Current;
									IGraphNodeWithDependencies graphNodeWithDependencies = obj._003C_003E4__this.GraphDependencyMap[current];
									if (_003CtaskToRun_003E5__3.Failed)
									{
										graphNodeWithDependencies.Failed = true;
									}
									graphNodeWithDependencies.DependsOn.Remove(_003CtaskToRunId_003E5__2);
									if (graphNodeWithDependencies.DependsOn.Count == 0)
									{
										obj.priorityQueue.Push(current);
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CtaskToRunId_003E5__2 = null;
					_003CtaskToRun_003E5__3 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CtaskToRunId_003E5__2 = null;
				_003CtaskToRun_003E5__3 = null;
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

		public PriorityQueue<string> priorityQueue;

		public TaskGraph _003C_003E4__this;

		public int currentlyRunningTaskCount;

		public IRunOptions options;

		public UniTaskCompletionSource tcs;

		public List<Exception> errors;

		public int? concurrency;

		public Action _003C_003E9__2;

		public Action<Exception> _003C_003E9__3;

		internal void _003CRun_003Eb__2()
		{
			TrySchedulingTasks();
			[AsyncStateMachine(typeof(_003C_003CRun_003Eg__ScheduleTask_007C0_003Ed))]
			UniTask ScheduleTask()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CRun_003Eg__ScheduleTask_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CRun_003Eg__ScheduleTask_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			void TrySchedulingTasks()
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				UniTask task = tcs.Task;
				if (!UniTaskStatusExtensions.IsCompleted(task.Status))
				{
					if (priorityQueue.Empty && currentlyRunningTaskCount == 0)
					{
						if (errors.Count == 0)
						{
							tcs.TrySetResult();
						}
						else
						{
							tcs.TrySetException((Exception)new CompositeError(errors));
						}
					}
					else
					{
						while (!priorityQueue.Empty && (!concurrency.HasValue || currentlyRunningTaskCount < concurrency))
						{
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(ScheduleTask(), (Action)(() =>
							{
								TrySchedulingTasks();
							})), (Action<Exception>)((Exception ex) =>
							{
								errors.Add(ex);
								IRunOptions runOptions = options;
								if (runOptions != null && runOptions.ContinueEvenFail == true)
								{
									TrySchedulingTasks();
								}
								else
								{
									tcs.TrySetException(ex);
								}
							}), true);
						}
					}
				}
			}
		}

		internal void _003CRun_003Eb__3(Exception ex)
		{
			errors.Add(ex);
			IRunOptions runOptions = options;
			if (runOptions != null && runOptions.ContinueEvenFail == true)
			{
				TrySchedulingTasks();
			}
			else
			{
				tcs.TrySetException(ex);
			}
			[AsyncStateMachine(typeof(_003C_003CRun_003Eg__ScheduleTask_007C0_003Ed))]
			UniTask ScheduleTask()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CRun_003Eg__ScheduleTask_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CRun_003Eg__ScheduleTask_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			void TrySchedulingTasks()
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				UniTask task = tcs.Task;
				if (!UniTaskStatusExtensions.IsCompleted(task.Status))
				{
					if (priorityQueue.Empty && currentlyRunningTaskCount == 0)
					{
						if (errors.Count == 0)
						{
							tcs.TrySetResult();
						}
						else
						{
							tcs.TrySetException((Exception)new CompositeError(errors));
						}
					}
					else
					{
						while (!priorityQueue.Empty && (!concurrency.HasValue || currentlyRunningTaskCount < concurrency))
						{
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(ScheduleTask(), (Action)(() =>
							{
								TrySchedulingTasks();
							})), (Action<Exception>)((Exception ex2) =>
							{
								errors.Add(ex2);
								IRunOptions runOptions2 = options;
								if (runOptions2 != null && runOptions2.ContinueEvenFail == true)
								{
									TrySchedulingTasks();
								}
								else
								{
									tcs.TrySetException(ex2);
								}
							}), true);
						}
					}
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TaskGraph _003C_003E4__this;

		public IRunOptions options;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Expected Obj, but got Unknown
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TaskGraph taskGraph = _003C_003E4__this;
			try
			{
				_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals28;
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals28 = new _003C_003Ec__DisplayClass6_0();
					CS_0024_003C_003E8__locals28._003C_003E4__this = _003C_003E4__this;
					CS_0024_003C_003E8__locals28.options = options;
					CS_0024_003C_003E8__locals28.concurrency = CS_0024_003C_003E8__locals28.options?.Concurrency;
					if (CS_0024_003C_003E8__locals28.concurrency.HasValue && CS_0024_003C_003E8__locals28.concurrency < 0)
					{
						throw new Exception($"Concurrency需要是正数或者不传, 现在: {CS_0024_003C_003E8__locals28.options?.Concurrency}");
					}
					CS_0024_003C_003E8__locals28.priorityQueue = new PriorityQueue<string>((Comparison<string>)taskGraph.Compare);
					List<string>.Enumerator enumerator = taskGraph.NodesWithNoDependencies.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							CS_0024_003C_003E8__locals28.priorityQueue.Push(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					CS_0024_003C_003E8__locals28.currentlyRunningTaskCount = 0;
					CS_0024_003C_003E8__locals28.tcs = new UniTaskCompletionSource();
					CS_0024_003C_003E8__locals28.errors = new List<Exception>();
					TrySchedulingTasks();
					UniTask task = CS_0024_003C_003E8__locals28.tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__6>(ref val, ref this);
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
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003CRun_003Eg__ScheduleTask_007C0_003Ed))]
				UniTask ScheduleTask()
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass6_0._003C_003CRun_003Eg__ScheduleTask_007C0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals28;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003CRun_003Eg__ScheduleTask_007C0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}
				void TrySchedulingTasks()
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					//IL_006a: Unknown result type (might be due to invalid IL or missing references)
					//IL_008e: Unknown result type (might be due to invalid IL or missing references)
					UniTask task2 = CS_0024_003C_003E8__locals28.tcs.Task;
					if (!UniTaskStatusExtensions.IsCompleted(task2.Status))
					{
						if (CS_0024_003C_003E8__locals28.priorityQueue.Empty && CS_0024_003C_003E8__locals28.currentlyRunningTaskCount == 0)
						{
							if (CS_0024_003C_003E8__locals28.errors.Count == 0)
							{
								CS_0024_003C_003E8__locals28.tcs.TrySetResult();
							}
							else
							{
								CS_0024_003C_003E8__locals28.tcs.TrySetException((Exception)new CompositeError(CS_0024_003C_003E8__locals28.errors));
							}
						}
						else
						{
							while (!CS_0024_003C_003E8__locals28.priorityQueue.Empty && (!CS_0024_003C_003E8__locals28.concurrency.HasValue || CS_0024_003C_003E8__locals28.currentlyRunningTaskCount < CS_0024_003C_003E8__locals28.concurrency))
							{
								UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(ScheduleTask(), (Action)(() =>
								{
									TrySchedulingTasks();
								})), (Action<Exception>)((Exception ex) =>
								{
									CS_0024_003C_003E8__locals28.errors.Add(ex);
									IRunOptions runOptions = CS_0024_003C_003E8__locals28.options;
									if (runOptions != null && runOptions.ContinueEvenFail == true)
									{
										TrySchedulingTasks();
									}
									else
									{
										CS_0024_003C_003E8__locals28.tcs.TrySetException(ex);
									}
								}), true);
							}
						}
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

	private readonly Dictionary<string, IGraphNodeWithDependencies> GraphDependencyMap = new Dictionary<string, IGraphNodeWithDependencies>();

	private readonly List<string> NodesWithNoDependencies = new List<string>();

	public static bool VisualizeTaskGraph;

	static TaskGraph()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private int Compare(string a, string b)
	{
		Dictionary<string, int> nodeCumulativePriorities = TaskUtils.GetNodeCumulativePriorities(GraphDependencyMap, NodesWithNoDependencies);
		return nodeCumulativePriorities[a] - nodeCumulativePriorities[b];
	}

	public TaskGraph(Dictionary<string, IGraphNode> nodeMap, List<(string, string)> dependencies)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, IGraphNode> item3 in nodeMap)
		{
			GraphDependencyMap[item3.Key] = new GraphNodeWithDependenciesImpl
			{
				Run = item3.Value.Run,
				Priority = item3.Value.Priority,
				DependsOn = new HashSet<string>(),
				DependedOnBy = new HashSet<string>(),
				Failed = false
			};
		}
		foreach (var dependency in dependencies)
		{
			string item = dependency.Item1;
			string item2 = dependency.Item2;
			IGraphNodeWithDependencies? valueOrDefault = GraphDependencyMap.GetValueOrDefault(item);
			IGraphNodeWithDependencies valueOrDefault2 = GraphDependencyMap.GetValueOrDefault(item2);
			if (valueOrDefault == null)
			{
				throw new Exception("检查dependencies参数传入的被依赖ID: " + item + ", 不在nodeMap中");
			}
			if (valueOrDefault2 == null)
			{
				throw new Exception("检查dependencies参数传入的依赖ID " + item2 + ", 不在nodeMap中");
			}
			valueOrDefault.DependedOnBy.Add(item2);
			valueOrDefault2.DependsOn.Add(item);
		}
		NodesWithNoDependencies.AddRange(TaskUtils.GetNodesWithNoDependencies(GraphDependencyMap));
		if (NodesWithNoDependencies.Count == 0 && nodeMap.Count > 0)
		{
			throw new Exception("找不到Task执行起点, 可能有一个依赖链包含了所有的Task");
		}
		OneOf<IGraphNodeWithCyclicDependency, IGraphNodeWithNoCyclicDependency> val = TaskUtils.GraphHasCycles(GraphDependencyMap);
		if (val.IsT1 && val.AsT1.HasCycle)
		{
			throw new Exception("检测到了循环依赖:\n" + string.Join("\n", val.AsT1.Cycle));
		}
		if (val.IsT2 && val.AsT2.HasCycle)
		{
			throw new Exception("检测到了循环依赖:");
		}
		_ = VisualizeTaskGraph;
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__6))]
	public UniTask Run(IRunOptions? options = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.options = options;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		VisualizeTaskGraph = false;
	}
}
