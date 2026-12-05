using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public abstract class VisualNovelCharacter
{
	protected enum TweenDomain
	{
		Visibility,
		Transform,
		Color,
		Effect
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public VisualNovelCharacter _003C_003E4__this;

		public LguiFloatTween tween;

		public UniTaskCompletionSource promise;

		internal void _003CPlayTweenAsync_003Eb__0()
		{
			if (_003C_003E4__this.ActiveTweens.ContainsKey(tween))
			{
				promise.TrySetResult();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTweenAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacter _003C_003E4__this;

		public float duration;

		public Action<float> update;

		public float end;

		public TweenDomain domain;

		public float start;

		public UCurveFloat curve;

		public LTweenEase ease;

		private _003C_003Ec__DisplayClass49_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected Obj, but got Unknown
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacter visualNovelCharacter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ea;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass49_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (duration <= 0f)
				{
					update(end);
				}
				else
				{
					_003C_003E8__1.promise = new UniTaskCompletionSource();
					_003C_003E8__1.tween = new LguiFloatTween();
					_003C_003E8__1.tween.BindUpdateTween(update);
					_003C_003E8__1.tween.BindCompleteTween(() =>
					{
						if (_003C_003E8__1._003C_003E4__this.ActiveTweens.ContainsKey(_003C_003E8__1.tween))
						{
							_003C_003E8__1.promise.TrySetResult();
						}
					});
					visualNovelCharacter.ActiveTweens[_003C_003E8__1.tween] = (domain, _003C_003E8__1.promise);
					_003C_003E8__1.tween.PlayTween(start, end, duration, curve);
					if (curve == null)
					{
						_003C_003E8__1.tween.SetCurrentEase(ease);
					}
					ULTweener tweener = _003C_003E8__1.tween.GetTweener();
					if (tweener != null)
					{
						tweener.SetSpeed(visualNovelCharacter.PlaybackRate);
						if (visualNovelCharacter.IsPaused)
						{
							tweener.Pause();
						}
						UniTask task = _003C_003E8__1.promise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTweenAsync_003Ed__49>(ref val, ref this);
							return;
						}
						goto IL_01ea;
					}
					visualNovelCharacter.ActiveTweens.Remove(_003C_003E8__1.tween);
					update(end);
					_003C_003E8__1.tween.Destroy();
				}
				goto end_IL_000e;
				IL_01ea:
				val.GetResult();
				visualNovelCharacter.ActiveTweens.Remove(_003C_003E8__1.tween);
				_003C_003E8__1.tween.Destroy();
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

	private readonly Dictionary<LguiFloatTween, (TweenDomain Domain, UniTaskCompletionSource Promise)> ActiveTweens = new Dictionary<LguiFloatTween, (TweenDomain, UniTaskCompletionSource)>();

	private float PlaybackRate = 1f;

	private bool IsPaused;

	private UniTaskCompletionSource? ExitCompletion;

	protected VisualNovelCharacterState? State;

	public abstract int? CharacterId { get; protected set; }

	public int VisibilityVersion { get; protected set; }

	public int TransformVersion { get; protected set; }

	public int EffectVersion { get; protected set; }

	public bool IsExiting { get; private set; }

	public VisualNovelCharacterState? GetState()
	{
		return State?.Clone();
	}

	public int GetAvgTalkerId()
	{
		return State?.AvgTalkerId ?? 0;
	}

	public bool BeginExit()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		if (IsExiting)
		{
			return false;
		}
		IsExiting = true;
		ExitCompletion = new UniTaskCompletionSource();
		return true;
	}

	public UniTask WaitForExitAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource? exitCompletion = ExitCompletion;
		if (exitCompletion == null)
		{
			return UniTask.CompletedTask;
		}
		return exitCompletion.Task;
	}

	public void EndExit()
	{
		UniTaskCompletionSource? exitCompletion = ExitCompletion;
		ExitCompletion = null;
		IsExiting = false;
		if (exitCompletion != null)
		{
			exitCompletion.TrySetResult();
		}
	}

	public abstract bool Load(int characterId);

	public abstract void ApplyState(VisualNovelCharacterState state);

	public abstract VisualNovelTransform GetTransform();

	public abstract void Modify(float? x, float? y, float? scale, int? animationId, Nullable visualEffect, bool? hidePortrait);

	public abstract void SetSpeaking(bool speaking);

	public abstract UniTask ShowAsync(float duration);

	public abstract UniTask HideAsync(float duration);

	public abstract UniTask MoveAsync(VisualNovelCharacterMoveParameters parameters);

	public abstract UniTask PlayEffectAsync(EVisualNovelPortraitEffectType effect, float distance);

	public abstract void FinishShow(int version);

	public abstract void FinishHide(int version);

	public abstract void FinishMove(int version);

	public abstract void FinishEffect(int version);

	public abstract void SetTemporarilyHidden(bool hidden);

	public abstract void Reset();

	public abstract void Destroy();

	public virtual void SetVoice(VisualNovelAudioEvent voice)
	{
	}

	public virtual void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		foreach (LguiFloatTween key in ActiveTweens.Keys)
		{
			ULTweener? tweener = key.GetTweener();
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
		foreach (LguiFloatTween key in ActiveTweens.Keys)
		{
			ULTweener tweener = key.GetTweener();
			if (paused)
			{
				if (tweener != null)
				{
					tweener.Pause();
				}
			}
			else if (tweener != null)
			{
				tweener.Resume();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTweenAsync_003Ed__49))]
	protected UniTask PlayTweenAsync(TweenDomain domain, float start, float end, float duration, Action<float> update, LTweenEase ease = (LTweenEase)0, UCurveFloat? curve = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTweenAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.domain = domain;
		obj.start = start;
		obj.end = end;
		obj.duration = duration;
		obj.update = update;
		obj.ease = ease;
		obj.curve = curve;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTweenAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void StopTweens(TweenDomain? domain = null, System.Action? beforeComplete = null)
	{
		List<(LguiFloatTween, UniTaskCompletionSource)> list = new List<(LguiFloatTween, UniTaskCompletionSource)>();
		foreach (var (item, tuple2) in ActiveTweens)
		{
			if (!domain.HasValue || tuple2.Item1 == domain.Value)
			{
				list.Add((item, tuple2.Item2));
			}
		}
		foreach (var item3 in list)
		{
			LguiFloatTween item2 = item3.Item1;
			ActiveTweens.Remove(item2);
		}
		foreach (var item4 in list)
		{
			item4.Item1.KillTween();
		}
		beforeComplete?.Invoke();
		foreach (var item5 in list)
		{
			item5.Item2.TrySetResult();
		}
	}
}
