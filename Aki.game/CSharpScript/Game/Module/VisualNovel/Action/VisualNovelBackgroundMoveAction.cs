using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelBackgroundMoveAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelBackgroundMoveAction _003C_003E4__this;

		private float _003Cduration_003E5__2;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelBackgroundMoveAction visualNovelBackgroundMoveAction = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fb;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0299;
				}
				visualNovelBackgroundMoveAction.IsCompleted = false;
				IVisualNovelPortraitTransform targetTransform = visualNovelBackgroundMoveAction.Performance.TargetTransform;
				if (targetTransform == null)
				{
					Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说 BackgroundMove 缺少 TargetTransform", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					visualNovelBackgroundMoveAction.Background = visualNovelBackgroundMoveAction.Context.Scene.GetBackground();
					if (visualNovelBackgroundMoveAction.Background != null)
					{
						VisualNovelTransform visualNovelTransform = visualNovelBackgroundMoveAction.Background.Transform;
						IVisualNovelPortraitTransform startTransform = visualNovelBackgroundMoveAction.Performance.StartTransform;
						if (startTransform != null)
						{
							visualNovelTransform = VisualNovelTransform.Merge(visualNovelTransform, startTransform.PosX, startTransform.PosY, startTransform.Scale);
							visualNovelBackgroundMoveAction.Background.SetTransformImmediately(visualNovelTransform);
						}
						visualNovelBackgroundMoveAction.Target = VisualNovelTransform.Merge(visualNovelTransform, targetTransform.PosX, targetTransform.PosY, targetTransform.Scale);
						_003Cduration_003E5__2 = VisualNovelPerformanceUtility.ResolveDuration(visualNovelBackgroundMoveAction.Performance.Duration.GetValueOrDefault(), visualNovelBackgroundMoveAction.Context.PlaybackMode);
						val = VisualNovelPerformanceUtility.LoadCustomCurveAsync(visualNovelBackgroundMoveAction.Performance.EaseCurve).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CExecuteCoreAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_01fb;
					}
				}
				goto end_IL_000e;
				IL_0299:
				val2.GetResult();
				goto end_IL_000e;
				IL_01fb:
				UCurveFloat result = val.GetResult();
				if (!visualNovelBackgroundMoveAction.IsCompleted)
				{
					LTweenEase ease = VisualNovelPerformanceUtility.ResolveEase(visualNovelBackgroundMoveAction.Performance.EaseCurve);
					VisualNovelBackgroundMoveParameters parameters = new VisualNovelBackgroundMoveParameters(visualNovelBackgroundMoveAction.Target, _003Cduration_003E5__2, ease, result);
					UniTask val3 = visualNovelBackgroundMoveAction.Background.MoveAsync(parameters);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__5>(ref val2, ref this);
						return;
					}
					goto IL_0299;
				}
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

	private readonly IVisualNovelPerformanceBackgroundMove Performance;

	private VisualNovelTransform Target;

	private VisualNovelBackground? Background;

	private bool IsCompleted;

	public VisualNovelBackgroundMoveAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceBackgroundMove)performance;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__5))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__5>(ref obj);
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
		Background?.SetTransformImmediately(Target);
	}
}
