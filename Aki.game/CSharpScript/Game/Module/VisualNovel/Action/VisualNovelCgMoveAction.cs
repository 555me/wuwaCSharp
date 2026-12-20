using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelCgMoveAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCgMoveAction _003C_003E4__this;

		private float _003Cduration_003E5__2;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCgMoveAction visualNovelCgMoveAction = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e2;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0285;
				}
				visualNovelCgMoveAction.IsCompleted = false;
				IVisualNovelPortraitTransform targetTransform = visualNovelCgMoveAction.Performance.TargetTransform;
				if (targetTransform != null)
				{
					VisualNovelTransform visualNovelTransform = visualNovelCgMoveAction.Context.View.CgTransform;
					IVisualNovelPortraitTransform startTransform = visualNovelCgMoveAction.Performance.StartTransform;
					if (startTransform != null)
					{
						visualNovelTransform = VisualNovelTransform.Merge(visualNovelTransform, startTransform.PosX, startTransform.PosY, startTransform.Scale);
						visualNovelCgMoveAction.Context.View.SetCgTransform(visualNovelTransform);
					}
					visualNovelCgMoveAction.Target = VisualNovelTransform.Merge(visualNovelTransform, targetTransform.PosX, targetTransform.PosY, targetTransform.Scale);
					_003Cduration_003E5__2 = VisualNovelPerformanceUtility.ResolveDuration(visualNovelCgMoveAction.Performance.Duration.GetValueOrDefault(), visualNovelCgMoveAction.Context.PlaybackMode);
					val = VisualNovelPerformanceUtility.LoadCustomCurveAsync(visualNovelCgMoveAction.Performance.EaseCurve).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CExecuteCoreAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_01e2;
				}
				Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说 CgMove 缺少 TargetTransform", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01e2:
				UCurveFloat result = val.GetResult();
				if (!visualNovelCgMoveAction.IsCompleted)
				{
					LTweenEase ease = VisualNovelPerformanceUtility.ResolveEase(visualNovelCgMoveAction.Performance.EaseCurve);
					VisualNovelCgMoveParameters parameters = new VisualNovelCgMoveParameters(visualNovelCgMoveAction.Target, _003Cduration_003E5__2, ease, result);
					UniTask val3 = visualNovelCgMoveAction.Context.View.PlayCgMoveAsync(parameters);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__4>(ref val2, ref this);
						return;
					}
					goto IL_0285;
				}
				goto end_IL_000e;
				IL_0285:
				val2.GetResult();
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

	private readonly IVisualNovelPerformanceCgMove Performance;

	private VisualNovelTransform Target;

	private bool IsCompleted;

	public VisualNovelCgMoveAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceCgMove)performance;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__4))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		FinishPerformance();
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			FinishPerformance();
		}
	}

	private void FinishPerformance()
	{
		IsCompleted = true;
		if (Context.IsReady)
		{
			Context.View.SetCgTransform(Target);
		}
	}
}
