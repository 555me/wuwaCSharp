using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public class VisualNovelBackground
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public int moveVersion;

		public VisualNovelBackground _003C_003E4__this;

		public VisualNovelTransform start;

		public VisualNovelTransform target;

		internal void _003CMoveAsync_003Eb__0(float progress)
		{
			if (moveVersion == _003C_003E4__this.MoveVersion)
			{
				_003C_003E4__this.ApplyLerp(start, target, progress);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelBackground _003C_003E4__this;

		public VisualNovelBackgroundMoveParameters parameters;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelBackground visualNovelBackground = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (!(parameters.Duration <= 0f))
				{
					_003C_003E8__1.moveVersion = ++visualNovelBackground.MoveVersion;
					_003C_003E8__1.start = visualNovelBackground.Transform;
					_003C_003E8__1.target = parameters.Target;
					UniTask val2 = visualNovelBackground.PlayTweenAsync(0f, 1f, parameters.Duration, (float progress) =>
					{
						if (_003C_003E8__1.moveVersion == _003C_003E8__1._003C_003E4__this.MoveVersion)
						{
							_003C_003E8__1._003C_003E4__this.ApplyLerp(_003C_003E8__1.start, _003C_003E8__1.target, progress);
						}
					}, parameters.Ease, parameters.Curve);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
				visualNovelBackground.SetTransformImmediately(parameters.Target);
				goto end_IL_000e;
				IL_012f:
				val.GetResult();
				if (_003C_003E8__1.moveVersion == visualNovelBackground.MoveVersion)
				{
					visualNovelBackground.ApplyTransform(_003C_003E8__1.target);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayTweenAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelBackground _003C_003E4__this;

		public Action<float> update;

		public float start;

		public float end;

		public float duration;

		public UCurveFloat curve;

		public LTweenEase ease;

		private LguiFloatTween _003Ctween_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelBackground visualNovelBackground = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015d;
				}
				visualNovelBackground.StopMoveTween();
				UniTaskCompletionSource promise = new UniTaskCompletionSource();
				_003Ctween_003E5__2 = new LguiFloatTween();
				_003Ctween_003E5__2.BindUpdateTween(update);
				_003Ctween_003E5__2.BindCompleteTween(() =>
				{
					promise.TrySetResult();
				});
				_003Ctween_003E5__2.PlayTween(start, end, duration, curve);
				if (curve == null)
				{
					_003Ctween_003E5__2.SetCurrentEase(ease);
				}
				ULTweener tweener = _003Ctween_003E5__2.GetTweener();
				if (tweener != null)
				{
					tweener.SetSpeed(visualNovelBackground.PlaybackRate);
					if (visualNovelBackground.IsPaused)
					{
						tweener.Pause();
					}
					visualNovelBackground.MoveTween = _003Ctween_003E5__2;
					visualNovelBackground.MovePromise = promise;
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTweenAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_015d;
				}
				update(end);
				_003Ctween_003E5__2.Destroy();
				goto end_IL_000e;
				IL_015d:
				val.GetResult();
				if (visualNovelBackground.MoveTween == _003Ctween_003E5__2)
				{
					visualNovelBackground.MoveTween = null;
					visualNovelBackground.MovePromise = null;
				}
				_003Ctween_003E5__2.Destroy();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctween_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctween_003E5__2 = null;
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

	private readonly UUIItem BackgroundItem;

	private readonly VisualNovelTransform OriginTransform;

	private FVector TempScale = new FVector(1f, 1f, 1f);

	private LguiFloatTween? MoveTween;

	private UniTaskCompletionSource? MovePromise;

	private float CurrentScale;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	private int MoveVersion;

	public VisualNovelTransform Transform => new VisualNovelTransform(BackgroundItem.GetAnchorOffsetX(), BackgroundItem.GetAnchorOffsetY(), CurrentScale);

	public VisualNovelBackground(UUIItem backgroundItem)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		BackgroundItem = backgroundItem;
		OriginTransform = new VisualNovelTransform(backgroundItem.GetAnchorOffsetX(), backgroundItem.GetAnchorOffsetY(), 1f);
		CurrentScale = OriginTransform.Scale;
	}

	[AsyncStateMachine(typeof(_003CMoveAsync_003Ed__12))]
	public UniTask MoveAsync(VisualNovelBackgroundMoveParameters parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual UniTask ApplyAsync(int backgroundId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void FinishChange()
	{
	}

	public virtual void Destroy()
	{
		StopMove();
	}

	public virtual void Reset()
	{
		SetTransformImmediately(OriginTransform);
	}

	public virtual void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		LguiFloatTween? moveTween = MoveTween;
		if (moveTween != null)
		{
			ULTweener? tweener = moveTween.GetTweener();
			if (tweener != null)
			{
				tweener.SetSpeed(PlaybackRate);
			}
		}
	}

	public virtual void SetPaused(bool paused)
	{
		if (IsPaused == paused)
		{
			return;
		}
		IsPaused = paused;
		ULTweener val = MoveTween?.GetTweener();
		if (val != null)
		{
			if (paused)
			{
				val.Pause();
			}
			else
			{
				val.Resume();
			}
		}
	}

	public void SetTransformImmediately(VisualNovelTransform transform)
	{
		StopMove();
		ApplyTransform(transform);
	}

	private void ApplyLerp(VisualNovelTransform start, VisualNovelTransform target, float progress)
	{
		float x = MathUtils.Instance.Lerp(start.X, target.X, progress);
		float y = MathUtils.Instance.Lerp(start.Y, target.Y, progress);
		float scale = MathUtils.Instance.Lerp(start.Scale, target.Scale, progress);
		ApplyTransform(x, y, scale);
	}

	private void ApplyTransform(VisualNovelTransform transform)
	{
		ApplyTransform(transform.X, transform.Y, transform.Scale);
	}

	private void ApplyTransform(float x, float y, float scale)
	{
		BackgroundItem.SetAnchorOffsetX(x);
		BackgroundItem.SetAnchorOffsetY(y);
		SetScale(scale);
	}

	private void SetScale(float scale)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CurrentScale = scale;
		TempScale.X = scale;
		TempScale.Y = scale;
		BackgroundItem.SetUIItemScale(TempScale);
	}

	[AsyncStateMachine(typeof(_003CPlayTweenAsync_003Ed__24))]
	private UniTask PlayTweenAsync(float start, float end, float duration, Action<float> update, LTweenEase ease, UCurveFloat? curve)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTweenAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.start = start;
		obj.end = end;
		obj.duration = duration;
		obj.update = update;
		obj.ease = ease;
		obj.curve = curve;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTweenAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopMoveTween()
	{
		LguiFloatTween? moveTween = MoveTween;
		UniTaskCompletionSource movePromise = MovePromise;
		MoveTween = null;
		MovePromise = null;
		moveTween?.KillTween();
		if (movePromise != null)
		{
			movePromise.TrySetResult();
		}
	}

	private void StopMove()
	{
		MoveVersion++;
		StopMoveTween();
	}
}
