using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.World.StepSequence;

public class StepSequence
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRaceStep_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ISequenceAbortSignal abortSignal;

		public UniTask stepResult;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				}
				Awaiter<int> val3;
				if (num != 1)
				{
					Nullable promise = abortSignal.Promise;
					if (!promise.HasValue)
					{
						val = stepResult.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRaceStep_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_007d;
					}
					UniTask val2 = UniTaskExtensions.ContinueWith<bool>(promise.Value, (Action<bool>)((bool _) =>
					{
					}));
					val3 = UniTask.WhenAny(new UniTask[2] { stepResult, val2 }).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CRaceStep_003Ed__6>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val3.GetResult() == 1;
				goto end_IL_0007;
				IL_007d:
				val.GetResult();
				result = false;
				end_IL_0007:;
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
	private struct _003CRun_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISequenceAbortSignal abortSignal;

		public StepSequence _003C_003E4__this;

		private SequenceContext _003Cctx_003E5__2;

		private bool _003Caborted_003E5__3;

		private int _003Ci_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			StepSequence stepSequence = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Cctx_003E5__2 = new SequenceContext(abortSignal);
					_003Caborted_003E5__3 = false;
					Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:开始执行", new ReadOnlySpan<(string, object)>(("步骤数", (object)stepSequence.Steps.Count)));
				}
				try
				{
					if (num == 0)
					{
						goto IL_0102;
					}
					_003Ci_003E5__4 = 0;
					goto IL_02c8;
					IL_0102:
					SequenceStep sequenceStep = default;
					bool result;
					try
					{
						Awaiter<bool> val;
						if (num != 0)
						{
							val = RaceStep(sequenceStep(_003Cctx_003E5__2), abortSignal).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__7>(ref val, ref this);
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
					catch (Exception ex)
					{
						Log.Instance.Error((ELogModule)83, (ELogAuthor)40, "StepSequence:步骤执行异常", new ReadOnlySpan<(string, object)>(("error", (object)(ex?.ToString() ?? ""))));
						_003Caborted_003E5__3 = true;
						goto end_IL_005f;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("步骤索引", _003Ci_003E5__4);
					buffer[1] = ("是否打断", result);
					instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:步骤race完成", (ReadOnlySpan<(string, object)>)buffer);
					if (result || abortSignal.Aborted)
					{
						Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:步骤被中断,停止推进", new ReadOnlySpan<(string, object)>(("步骤索引", (object)_003Ci_003E5__4)));
						_003Caborted_003E5__3 = true;
					}
					else
					{
						if (!_003Cctx_003E5__2.IsStopRequested)
						{
							_003Ci_003E5__4++;
							goto IL_02c8;
						}
						Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:请求提前结束,停止推进", new ReadOnlySpan<(string, object)>(("步骤索引", (object)_003Ci_003E5__4)));
					}
					goto end_IL_005f;
					IL_02c8:
					if (_003Ci_003E5__4 < stepSequence.Steps.Count)
					{
						sequenceStep = stepSequence.Steps[_003Ci_003E5__4];
						if (!abortSignal.Aborted)
						{
							Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:执行步骤", new ReadOnlySpan<(string, object)>(("步骤索引", (object)_003Ci_003E5__4)));
							result = false;
							goto IL_0102;
						}
						Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:步前检测到打断,停止推进", new ReadOnlySpan<(string, object)>(("步骤索引", (object)_003Ci_003E5__4)));
						_003Caborted_003E5__3 = true;
					}
					end_IL_005f:;
				}
				finally
				{
					if (num < 0)
					{
						if (_003Caborted_003E5__3)
						{
							Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:执行OnAbort收尾", default(ReadOnlySpan<(string, object)>));
							try
							{
								stepSequence.OnAbortHandler?.Invoke();
							}
							catch (Exception ex2)
							{
								Log.Instance.Error((ELogModule)83, (ELogAuthor)40, "StepSequence:OnAbort收尾异常", new ReadOnlySpan<(string, object)>(("error", (object)(ex2?.ToString() ?? ""))));
							}
						}
						Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:执行Finally收尾", default(ReadOnlySpan<(string, object)>));
						try
						{
							stepSequence.FinallyHandler?.Invoke();
						}
						catch (Exception ex3)
						{
							Log.Instance.Error((ELogModule)83, (ELogAuthor)40, "StepSequence:Finally收尾异常", new ReadOnlySpan<(string, object)>(("error", (object)(ex3?.ToString() ?? ""))));
						}
					}
				}
				Log.Instance.Info((ELogModule)83, (ELogAuthor)40, "StepSequence:结束", new ReadOnlySpan<(string, object)>(("是否被打断", (object)_003Caborted_003E5__3)));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cctx_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cctx_003E5__2 = null;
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

	private readonly List<SequenceStep> Steps = new List<SequenceStep>();

	private Action? OnAbortHandler;

	private Action? FinallyHandler;

	public StepSequence AddStep(SequenceStep step)
	{
		Steps.Add(step);
		return this;
	}

	public StepSequence SetOnAbort(Action handler)
	{
		OnAbortHandler = handler;
		return this;
	}

	public StepSequence SetFinally(Action handler)
	{
		FinallyHandler = handler;
		return this;
	}

	[AsyncStateMachine(typeof(_003CRaceStep_003Ed__6))]
	private static UniTask<bool> RaceStep(UniTask stepResult, ISequenceAbortSignal abortSignal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRaceStep_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.stepResult = stepResult;
		obj.abortSignal = abortSignal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRaceStep_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__7))]
	public UniTask Run(ISequenceAbortSignal abortSignal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.abortSignal = abortSignal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
