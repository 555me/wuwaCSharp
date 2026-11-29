using System;
using System.Threading;
using System.Threading.Tasks.Sources;
using Cysharp.Threading.Tasks;
using Sharphereal.Core;
using Sharphereal.UniTaskExtensions.Threading.Tasks.Internal;

namespace Sharphereal.UniTaskExtensions.Threading.Tasks;

public static class UniTaskEx
{
	private sealed class YieldPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<YieldPromise>
	{
		private static TaskPool<YieldPromise> pool;

		private YieldPromise? nextNode;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object?> core;

		public ref YieldPromise NextNode => ref nextNode;

		static YieldPromise()
		{
			TaskPool.RegisterSizeGetter(typeof(YieldPromise), (Func<int>)(() => pool.Size));
		}

		private YieldPromise()
		{
		}

		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return (IUniTaskSource)(object)AutoResetUniTaskCompletionSource.CreateFromCanceled(cancellationToken, ref token);
			}
			YieldPromise yieldPromise = default;
			if (!pool.TryPop(ref yieldPromise))
			{
				yieldPromise = new YieldPromise();
			}
			yieldPromise.cancellationToken = cancellationToken;
			yieldPromise.cancelImmediately = cancelImmediately;
			if (cancelImmediately && cancellationToken.CanBeCanceled)
			{
				yieldPromise.cancellationTokenRegistration = CancellationTokenExtensions.RegisterWithoutCaptureExecutionContext(cancellationToken, (Action<object>)((object state) =>
				{
					YieldPromise yieldPromise2 = (YieldPromise)state;
					yieldPromise2.core.TrySetCanceled(yieldPromise2.cancellationToken);
				}), (object)yieldPromise);
			}
			TickHelper.AddAction(timing, yieldPromise);
			token = yieldPromise.core.Version;
			return (IUniTaskSource)(object)yieldPromise;
		}

		public void GetResult(short token)
		{
			try
			{
				core.GetResult(token);
			}
			finally
			{
				if (!cancelImmediately || !cancellationToken.IsCancellationRequested)
				{
					TryReturn();
				}
			}
		}

		public UniTaskStatus GetStatus(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return core.GetStatus(token);
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return core.UnsafeGetStatus();
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
			core.OnCompleted(continuation, state, token);
		}

		public bool MoveNext()
		{
			if (cancellationToken.IsCancellationRequested)
			{
				core.TrySetCanceled(cancellationToken);
				return false;
			}
			core.TrySetResult((object)null);
			return false;
		}

		private bool TryReturn()
		{
			core.Reset();
			cancellationToken = default;
			cancellationTokenRegistration.Dispose();
			cancelImmediately = false;
			return pool.TryPush(this);
		}
	}

	private sealed class NextFramePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<NextFramePromise>
	{
		private static TaskPool<NextFramePromise> pool;

		private NextFramePromise? nextNode;

		private int frameCount;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		public ref NextFramePromise NextNode => ref nextNode;

		static NextFramePromise()
		{
			TaskPool.RegisterSizeGetter(typeof(NextFramePromise), (Func<int>)(() => pool.Size));
		}

		private NextFramePromise()
		{
		}

		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return (IUniTaskSource)(object)AutoResetUniTaskCompletionSource.CreateFromCanceled(cancellationToken, ref token);
			}
			NextFramePromise nextFramePromise = default;
			if (!pool.TryPop(ref nextFramePromise))
			{
				nextFramePromise = new NextFramePromise();
			}
			nextFramePromise.frameCount = (TickHelper.IsMainThread ? Time.frameCount : (-1));
			nextFramePromise.cancellationToken = cancellationToken;
			nextFramePromise.cancelImmediately = cancelImmediately;
			if (cancelImmediately && cancellationToken.CanBeCanceled)
			{
				nextFramePromise.cancellationTokenRegistration = CancellationTokenExtensions.RegisterWithoutCaptureExecutionContext(cancellationToken, (Action<object>)((object state) =>
				{
					NextFramePromise nextFramePromise2 = (NextFramePromise)state;
					nextFramePromise2.core.TrySetCanceled(nextFramePromise2.cancellationToken);
				}), (object)nextFramePromise);
			}
			TickHelper.AddAction(timing, nextFramePromise);
			token = nextFramePromise.core.Version;
			return (IUniTaskSource)(object)nextFramePromise;
		}

		public void GetResult(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				core.GetResult(token);
			}
			finally
			{
				if (!cancelImmediately || !cancellationToken.IsCancellationRequested)
				{
					TryReturn();
				}
			}
		}

		public UniTaskStatus GetStatus(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return core.GetStatus(token);
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return core.UnsafeGetStatus();
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
			core.OnCompleted(continuation, state, token);
		}

		public bool MoveNext()
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (cancellationToken.IsCancellationRequested)
			{
				core.TrySetCanceled(cancellationToken);
				return false;
			}
			if (frameCount == Time.frameCount)
			{
				return true;
			}
			core.TrySetResult(AsyncUnit.Default);
			return false;
		}

		private bool TryReturn()
		{
			core.Reset();
			cancellationToken = default;
			cancellationTokenRegistration.Dispose();
			return pool.TryPush(this);
		}
	}

	private sealed class DelayFramePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayFramePromise>
	{
		private static TaskPool<DelayFramePromise> pool;

		private DelayFramePromise? nextNode;

		private int initialFrame;

		private int delayFrameCount;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private int currentFrameCount;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		public ref DelayFramePromise NextNode => ref nextNode;

		static DelayFramePromise()
		{
			TaskPool.RegisterSizeGetter(typeof(DelayFramePromise), (Func<int>)(() => pool.Size));
		}

		private DelayFramePromise()
		{
		}

		public static IUniTaskSource Create(int delayFrameCount, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return (IUniTaskSource)(object)AutoResetUniTaskCompletionSource.CreateFromCanceled(cancellationToken, ref token);
			}
			DelayFramePromise delayFramePromise = default;
			if (!pool.TryPop(ref delayFramePromise))
			{
				delayFramePromise = new DelayFramePromise();
			}
			delayFramePromise.delayFrameCount = delayFrameCount;
			delayFramePromise.cancellationToken = cancellationToken;
			delayFramePromise.initialFrame = (TickHelper.IsMainThread ? Time.frameCount : (-1));
			delayFramePromise.cancelImmediately = cancelImmediately;
			if (cancelImmediately && cancellationToken.CanBeCanceled)
			{
				delayFramePromise.cancellationTokenRegistration = CancellationTokenExtensions.RegisterWithoutCaptureExecutionContext(cancellationToken, (Action<object>)((object state) =>
				{
					DelayFramePromise delayFramePromise2 = (DelayFramePromise)state;
					delayFramePromise2.core.TrySetCanceled(delayFramePromise2.cancellationToken);
				}), (object)delayFramePromise);
			}
			TickHelper.AddAction(timing, delayFramePromise);
			token = delayFramePromise.core.Version;
			return (IUniTaskSource)(object)delayFramePromise;
		}

		public void GetResult(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				core.GetResult(token);
			}
			finally
			{
				if (!cancelImmediately || !cancellationToken.IsCancellationRequested)
				{
					TryReturn();
				}
			}
		}

		public UniTaskStatus GetStatus(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return core.GetStatus(token);
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return core.UnsafeGetStatus();
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
			core.OnCompleted(continuation, state, token);
		}

		public bool MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			if (cancellationToken.IsCancellationRequested)
			{
				core.TrySetCanceled(cancellationToken);
				return false;
			}
			if (currentFrameCount == 0)
			{
				if (delayFrameCount == 0)
				{
					core.TrySetResult(AsyncUnit.Default);
					return false;
				}
				if (initialFrame == Time.frameCount)
				{
					return true;
				}
			}
			if (++currentFrameCount >= delayFrameCount)
			{
				core.TrySetResult(AsyncUnit.Default);
				return false;
			}
			return true;
		}

		private bool TryReturn()
		{
			core.Reset();
			currentFrameCount = 0;
			delayFrameCount = 0;
			cancellationToken = default;
			cancellationTokenRegistration.Dispose();
			cancelImmediately = false;
			return pool.TryPush(this);
		}
	}

	private sealed class DelayPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayPromise>
	{
		private static TaskPool<DelayPromise> pool;

		private DelayPromise? nextNode;

		private int initialFrame;

		private float delayTimeSpan;

		private float elapsed;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object?> core;

		public ref DelayPromise NextNode => ref nextNode;

		static DelayPromise()
		{
			TaskPool.RegisterSizeGetter(typeof(DelayPromise), (Func<int>)(() => pool.Size));
		}

		private DelayPromise()
		{
		}

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return (IUniTaskSource)(object)AutoResetUniTaskCompletionSource.CreateFromCanceled(cancellationToken, ref token);
			}
			DelayPromise delayPromise = default;
			if (!pool.TryPop(ref delayPromise))
			{
				delayPromise = new DelayPromise();
			}
			delayPromise.elapsed = 0f;
			delayPromise.delayTimeSpan = (float)delayTimeSpan.TotalSeconds;
			delayPromise.cancellationToken = cancellationToken;
			delayPromise.initialFrame = (TickHelper.IsMainThread ? Time.frameCount : (-1));
			delayPromise.cancelImmediately = cancelImmediately;
			if (cancelImmediately && cancellationToken.CanBeCanceled)
			{
				delayPromise.cancellationTokenRegistration = CancellationTokenExtensions.RegisterWithoutCaptureExecutionContext(cancellationToken, (Action<object>)((object state) =>
				{
					DelayPromise delayPromise2 = (DelayPromise)state;
					delayPromise2.core.TrySetCanceled(delayPromise2.cancellationToken);
				}), (object)delayPromise);
			}
			TickHelper.AddAction(timing, delayPromise);
			token = delayPromise.core.Version;
			return (IUniTaskSource)(object)delayPromise;
		}

		public void GetResult(short token)
		{
			try
			{
				core.GetResult(token);
			}
			finally
			{
				if (!cancelImmediately || !cancellationToken.IsCancellationRequested)
				{
					TryReturn();
				}
			}
		}

		public UniTaskStatus GetStatus(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return core.GetStatus(token);
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return core.UnsafeGetStatus();
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
			core.OnCompleted(continuation, state, token);
		}

		public bool MoveNext()
		{
			if (cancellationToken.IsCancellationRequested)
			{
				core.TrySetCanceled(cancellationToken);
				return false;
			}
			if (elapsed == 0f && initialFrame == Time.frameCount)
			{
				return true;
			}
			elapsed += Time.deltaTime;
			if (elapsed >= delayTimeSpan)
			{
				core.TrySetResult((object)null);
				return false;
			}
			return true;
		}

		private bool TryReturn()
		{
			core.Reset();
			delayTimeSpan = 0f;
			elapsed = 0f;
			cancellationToken = default;
			cancellationTokenRegistration.Dispose();
			cancelImmediately = false;
			return pool.TryPush(this);
		}
	}

	private sealed class DelayIgnoreTimeScalePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayIgnoreTimeScalePromise>
	{
		private static TaskPool<DelayIgnoreTimeScalePromise> pool;

		private DelayIgnoreTimeScalePromise? nextNode;

		private float delayFrameTimeSpan;

		private float elapsed;

		private int initialFrame;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object?> core;

		public ref DelayIgnoreTimeScalePromise NextNode => ref nextNode;

		static DelayIgnoreTimeScalePromise()
		{
			TaskPool.RegisterSizeGetter(typeof(DelayIgnoreTimeScalePromise), (Func<int>)(() => pool.Size));
		}

		private DelayIgnoreTimeScalePromise()
		{
		}

		public static IUniTaskSource Create(TimeSpan delayFrameTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return (IUniTaskSource)(object)AutoResetUniTaskCompletionSource.CreateFromCanceled(cancellationToken, ref token);
			}
			DelayIgnoreTimeScalePromise delayIgnoreTimeScalePromise = default;
			if (!pool.TryPop(ref delayIgnoreTimeScalePromise))
			{
				delayIgnoreTimeScalePromise = new DelayIgnoreTimeScalePromise();
			}
			delayIgnoreTimeScalePromise.elapsed = 0f;
			delayIgnoreTimeScalePromise.delayFrameTimeSpan = (float)delayFrameTimeSpan.TotalSeconds;
			delayIgnoreTimeScalePromise.initialFrame = (TickHelper.IsMainThread ? Time.frameCount : (-1));
			delayIgnoreTimeScalePromise.cancellationToken = cancellationToken;
			delayIgnoreTimeScalePromise.cancelImmediately = cancelImmediately;
			if (cancelImmediately && cancellationToken.CanBeCanceled)
			{
				delayIgnoreTimeScalePromise.cancellationTokenRegistration = CancellationTokenExtensions.RegisterWithoutCaptureExecutionContext(cancellationToken, (Action<object>)((object state) =>
				{
					DelayIgnoreTimeScalePromise delayIgnoreTimeScalePromise2 = (DelayIgnoreTimeScalePromise)state;
					delayIgnoreTimeScalePromise2.core.TrySetCanceled(delayIgnoreTimeScalePromise2.cancellationToken);
				}), (object)delayIgnoreTimeScalePromise);
			}
			TickHelper.AddAction(timing, delayIgnoreTimeScalePromise);
			token = delayIgnoreTimeScalePromise.core.Version;
			return (IUniTaskSource)(object)delayIgnoreTimeScalePromise;
		}

		public void GetResult(short token)
		{
			try
			{
				core.GetResult(token);
			}
			finally
			{
				if (!cancelImmediately || !cancellationToken.IsCancellationRequested)
				{
					TryReturn();
				}
			}
		}

		public UniTaskStatus GetStatus(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return core.GetStatus(token);
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return core.UnsafeGetStatus();
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
			core.OnCompleted(continuation, state, token);
		}

		public bool MoveNext()
		{
			if (cancellationToken.IsCancellationRequested)
			{
				core.TrySetCanceled(cancellationToken);
				return false;
			}
			if (elapsed == 0f && initialFrame == Time.frameCount)
			{
				return true;
			}
			elapsed += Time.unscaledDeltaTime;
			if (elapsed >= delayFrameTimeSpan)
			{
				core.TrySetResult((object)null);
				return false;
			}
			return true;
		}

		private bool TryReturn()
		{
			core.Reset();
			delayFrameTimeSpan = 0f;
			elapsed = 0f;
			cancellationToken = default;
			cancellationTokenRegistration.Dispose();
			cancelImmediately = false;
			return pool.TryPush(this);
		}
	}

	private sealed class DelayRealtimePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayRealtimePromise>
	{
		private static TaskPool<DelayRealtimePromise> pool;

		private DelayRealtimePromise nextNode;

		private long delayTimeSpanTicks;

		private ValueStopwatch stopwatch;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		public ref DelayRealtimePromise NextNode => ref nextNode;

		static DelayRealtimePromise()
		{
			TaskPool.RegisterSizeGetter(typeof(DelayRealtimePromise), (Func<int>)(() => pool.Size));
		}

		private DelayRealtimePromise()
		{
		}

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return (IUniTaskSource)(object)AutoResetUniTaskCompletionSource.CreateFromCanceled(cancellationToken, ref token);
			}
			DelayRealtimePromise delayRealtimePromise = default;
			if (!pool.TryPop(ref delayRealtimePromise))
			{
				delayRealtimePromise = new DelayRealtimePromise();
			}
			delayRealtimePromise.stopwatch = ValueStopwatch.StartNew();
			delayRealtimePromise.delayTimeSpanTicks = delayTimeSpan.Ticks;
			delayRealtimePromise.cancellationToken = cancellationToken;
			delayRealtimePromise.cancelImmediately = cancelImmediately;
			if (cancelImmediately && cancellationToken.CanBeCanceled)
			{
				delayRealtimePromise.cancellationTokenRegistration = CancellationTokenExtensions.RegisterWithoutCaptureExecutionContext(cancellationToken, (Action<object>)((object state) =>
				{
					DelayRealtimePromise delayRealtimePromise2 = (DelayRealtimePromise)state;
					delayRealtimePromise2.core.TrySetCanceled(delayRealtimePromise2.cancellationToken);
				}), (object)delayRealtimePromise);
			}
			TickHelper.AddAction(timing, delayRealtimePromise);
			token = delayRealtimePromise.core.Version;
			return (IUniTaskSource)(object)delayRealtimePromise;
		}

		public void GetResult(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				core.GetResult(token);
			}
			finally
			{
				if (!cancelImmediately || !cancellationToken.IsCancellationRequested)
				{
					TryReturn();
				}
			}
		}

		public UniTaskStatus GetStatus(short token)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return core.GetStatus(token);
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return core.UnsafeGetStatus();
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
			core.OnCompleted(continuation, state, token);
		}

		public bool MoveNext()
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (cancellationToken.IsCancellationRequested)
			{
				core.TrySetCanceled(cancellationToken);
				return false;
			}
			if (stopwatch.IsInvalid)
			{
				core.TrySetResult(AsyncUnit.Default);
				return false;
			}
			if (stopwatch.ElapsedTicks >= delayTimeSpanTicks)
			{
				core.TrySetResult(AsyncUnit.Default);
				return false;
			}
			return true;
		}

		private bool TryReturn()
		{
			core.Reset();
			stopwatch = default;
			cancellationToken = default;
			cancellationTokenRegistration.Dispose();
			cancelImmediately = false;
			return pool.TryPush(this);
		}
	}

	public static YieldAwaitable Yield()
	{
		return new YieldAwaitable(PlayerLoopTiming.PrePhysics);
	}

	public static YieldAwaitable Yield(PlayerLoopTiming timing)
	{
		return new YieldAwaitable(timing);
	}

	public static UniTask Yield(CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		short token;
		return new UniTask(YieldPromise.Create(PlayerLoopTiming.PrePhysics, cancellationToken, cancelImmediately, out token), token);
	}

	public static UniTask Yield(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		short token;
		return new UniTask(YieldPromise.Create(timing, cancellationToken, cancelImmediately, out token), token);
	}

	public static UniTask NextFrame()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		short token;
		return new UniTask(NextFramePromise.Create(PlayerLoopTiming.PrePhysics, CancellationToken.None, cancelImmediately: false, out token), token);
	}

	public static UniTask NextFrame(PlayerLoopTiming timing)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		short token;
		return new UniTask(NextFramePromise.Create(timing, CancellationToken.None, cancelImmediately: false, out token), token);
	}

	public static UniTask NextFrame(CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		short token;
		return new UniTask(NextFramePromise.Create(PlayerLoopTiming.PrePhysics, cancellationToken, cancelImmediately, out token), token);
	}

	public static UniTask NextFrame(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		short token;
		return new UniTask(NextFramePromise.Create(timing, cancellationToken, cancelImmediately, out token), token);
	}

	public static YieldAwaitable WaitForEndOfFrame()
	{
		return Yield(PlayerLoopTiming.PostUpdateWork);
	}

	public static UniTask WaitForEndOfFrame(CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return Yield(PlayerLoopTiming.PostUpdateWork, cancellationToken, cancelImmediately);
	}

	public static UniTask WaitForSeconds(float duration, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return Delay((int)Math.Round(1000f * duration), ignoreTimeScale, delayTiming, cancellationToken, cancelImmediately);
	}

	public static UniTask WaitForSeconds(int duration, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Delay(1000 * duration, ignoreTimeScale, delayTiming, cancellationToken, cancelImmediately);
	}

	public static UniTask DelayFrame(int delayFrameCount, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (delayFrameCount < 0)
		{
			throw new ArgumentOutOfRangeException("Delay does not allow minus delayFrameCount. delayFrameCount:" + delayFrameCount);
		}
		short token;
		return new UniTask(DelayFramePromise.Create(delayFrameCount, delayTiming, cancellationToken, cancelImmediately, out token), token);
	}

	public static UniTask Delay(int millisecondsDelay, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Delay(TimeSpan.FromMilliseconds((double)millisecondsDelay), ignoreTimeScale, delayTiming, cancellationToken, cancelImmediately);
	}

	public static UniTask Delay(TimeSpan delayTimeSpan, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		DelayType delayType = (ignoreTimeScale ? DelayType.UnscaledDeltaTime : DelayType.DeltaTime);
		return Delay(delayTimeSpan, delayType, delayTiming, cancellationToken, cancelImmediately);
	}

	public static UniTask Delay(int millisecondsDelay, DelayType delayType, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Delay(TimeSpan.FromMilliseconds((double)millisecondsDelay), delayType, delayTiming, cancellationToken, cancelImmediately);
	}

	public static UniTask Delay(TimeSpan delayTimeSpan, DelayType delayType, PlayerLoopTiming delayTiming = PlayerLoopTiming.PrePhysics, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (delayTimeSpan < TimeSpan.Zero)
		{
			throw new ArgumentOutOfRangeException("Delay does not allow minus delayTimeSpan. delayTimeSpan:" + delayTimeSpan);
		}
		short token;
		short token2;
		short token3;
		return delayType switch
		{
			DelayType.UnscaledDeltaTime => new UniTask(DelayIgnoreTimeScalePromise.Create(delayTimeSpan, delayTiming, cancellationToken, cancelImmediately, out token), token), 
			DelayType.Realtime => new UniTask(DelayRealtimePromise.Create(delayTimeSpan, delayTiming, cancellationToken, cancelImmediately, out token2), token2), 
			_ => new UniTask(DelayPromise.Create(delayTimeSpan, delayTiming, cancellationToken, cancelImmediately, out token3), token3), 
		};
	}
}
