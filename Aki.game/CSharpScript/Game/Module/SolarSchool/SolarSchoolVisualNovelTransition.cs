using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelTransition
{
	private delegate UniTask TransitionHandler(IVisualNovelTransitionConfigBase transition, EVisualNovelPlaybackMode playbackMode);

	private delegate UniTask TypedTransitionHandler<in TTransition>(TTransition transition, EVisualNovelPlaybackMode playbackMode) where TTransition : IVisualNovelTransitionConfigBase;

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public SolarSchoolVisualNovelTransition _003C_003E4__this;

		public bool applied;

		public UTexture background;

		public int backgroundId;

		public VisualNovelDate date;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IVisualNovelPerformanceTransition performance;

		public SolarSchoolVisualNovelTransition _003C_003E4__this;

		public EVisualNovelPlaybackMode playbackMode;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelTransition solarSchoolVisualNovelTransition = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				IVisualNovelTransitionPerformanceSolarSchool transitionPerformanceConfig = performance.TransitionPerformanceConfig;
				if (transitionPerformanceConfig == null)
				{
					LogInvalidConfig("视觉小说 Transition 配置类型不受第二索拉学院支持", ((object)performance.TransitionPerformanceConfig)?.GetType().Name);
				}
				else
				{
					if (transitionPerformanceConfig.TransitionConfig != null && solarSchoolVisualNovelTransition.TransitionHandlers.TryGetValue(((object)transitionPerformanceConfig.TransitionConfig).GetType(), out TransitionHandler value))
					{
						UniTask val2 = value(transitionPerformanceConfig.TransitionConfig, playbackMode);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00d7;
					}
					LogInvalidConfig("第二索拉学院视觉小说收到不支持的 TransitionConfig", ((object)transitionPerformanceConfig.TransitionConfig)?.GetType().Name);
				}
				goto end_IL_000e;
				IL_00d7:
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
	private struct _003CPlayLocationAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelTransition _003C_003E4__this;

		public EVisualNovelPlaybackMode playbackMode;

		public IVisualNovelTransitionLocation location;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private Nullable _003Cconfig_003E5__2;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelTransition solarSchoolVisualNovelTransition = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				if ((uint)(num - 1) <= 1u)
				{
					goto IL_019d;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				solarSchoolVisualNovelTransition.CompletionRequested = playbackMode == EVisualNovelPlaybackMode.Skip;
				_003Cconfig_003E5__2 = ConfigAvgLocationChangeById.GetConfig(location.LocationId, true);
				if (_003Cconfig_003E5__2.HasValue)
				{
					_003C_003E8__1.backgroundId = location.TransitionBackgroundId.GetValueOrDefault();
					_003C_003E8__1.date = solarSchoolVisualNovelTransition.Context.Date;
					val = solarSchoolVisualNovelTransition.RootView.LoadVisualNovelBackgroundAsync(_003C_003E8__1.backgroundId, _003C_003E8__1.date).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CPlayLocationAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_011b;
				}
				goto end_IL_000e;
				IL_019d:
				SolarSchoolLocationChangeLoadingParam param = default;
				try
				{
					Awaiter<bool> val2;
					Awaiter<int?> val3;
					if (num != 1)
					{
						if (num == 2)
						{
							val2 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_029b;
						}
						EUiViewName solarSchoolLocationChangeLoadingView = EUiViewName.SolarSchoolLocationChangeLoadingView;
						val3 = UiManager.Instance.OpenViewAsync(solarSchoolLocationChangeLoadingView, param, ELayerType.Pop).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPlayLocationAsync_003Ed__13>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					int? result = val3.GetResult();
					ApplyLocation();
					if (result.HasValue)
					{
						val2 = UiManager.Instance.CloseViewByIdAsync(result.Value).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayLocationAsync_003Ed__13>(ref val2, ref this);
							return;
						}
						goto IL_029b;
					}
					goto end_IL_019d;
					IL_029b:
					val2.GetResult();
					end_IL_019d:;
				}
				finally
				{
					if (num < 0)
					{
						solarSchoolVisualNovelTransition.LoadingView = null;
						solarSchoolVisualNovelTransition.SequencePlayer = null;
					}
				}
				goto end_IL_000e;
				IL_011b:
				UTexture result2 = val.GetResult();
				_003C_003E8__1.background = result2;
				if (!solarSchoolVisualNovelTransition.Context.IsStopped)
				{
					_003C_003E8__1.applied = false;
					if (!solarSchoolVisualNovelTransition.CompletionRequested)
					{
						param = new SolarSchoolLocationChangeLoadingParam
						{
							Config = _003Cconfig_003E5__2.Value,
							Transition = solarSchoolVisualNovelTransition,
							CoveredCallback = ApplyLocation
						};
						goto IL_019d;
					}
					ApplyLocation();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cconfig_003E5__2 = null;
			_003C_003Et__builder.SetResult();
			void ApplyLocation()
			{
				if (!(((_003C_003Ec__DisplayClass13_0)(object)this)._003C_003E4__this.Context.IsStopped | ((_003C_003Ec__DisplayClass13_0)(object)this).applied))
				{
					((_003C_003Ec__DisplayClass13_0)(object)this).applied = true;
					if (((_003C_003Ec__DisplayClass13_0)(object)this).background != null)
					{
						((_003C_003Ec__DisplayClass13_0)(object)this)._003C_003E4__this.RootView.SetVisualNovelBackground(((_003C_003Ec__DisplayClass13_0)(object)this).backgroundId, ((_003C_003Ec__DisplayClass13_0)(object)this).date, ((_003C_003Ec__DisplayClass13_0)(object)this).background);
					}
				}
			}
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

	private readonly Action<VisualNovelDate, bool>? SetTime;

	private readonly Dictionary<Type, TransitionHandler> TransitionHandlers = new Dictionary<Type, TransitionHandler>();

	private readonly VisualNovelContext Context;

	private readonly SolarSchoolRootView RootView;

	private SolarSchoolLocationChangeLoadingView? LoadingView;

	private UMovieSceneSequencePlayer? SequencePlayer;

	private bool CompletionRequested;

	public bool IsLoadingSequencePlaying
	{
		get
		{
			UMovieSceneSequencePlayer? sequencePlayer = SequencePlayer;
			if (sequencePlayer == null)
			{
				return false;
			}
			return sequencePlayer.IsPlaying();
		}
	}

	public SolarSchoolVisualNovelTransition(Action<VisualNovelDate, bool>? setTime, VisualNovelContext context, SolarSchoolRootView rootView)
	{
		SetTime = setTime;
		Context = context;
		RootView = rootView;
		RegisterTransition<IVisualNovelTransitionTime>((TypedTransitionHandler<IVisualNovelTransitionTime>)((IVisualNovelTransitionTime transition, EVisualNovelPlaybackMode _) =>
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			IVisualNovelDate endDate = transition.EndDate;
			VisualNovelDate date = Context.Date;
			VisualNovelDate arg = ((endDate != null) ? new VisualNovelDate(endDate.Month, endDate.Day, transition.EndPeriodId) : new VisualNovelDate(date.Month, date.Day, transition.EndPeriodId));
			SetTime?.Invoke(arg, transition.IsFullScreen == true);
			return UniTask.CompletedTask;
		}));
		RegisterTransition<IVisualNovelTransitionLocation>((TypedTransitionHandler<IVisualNovelTransitionLocation>)PlayLocationAsync);
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__12))]
	public UniTask PlayAsync(IVisualNovelPerformanceTransition performance, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.performance = performance;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayLocationAsync_003Ed__13))]
	private UniTask PlayLocationAsync(IVisualNovelTransitionLocation location, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLocationAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.location = location;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLocationAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnLoadingViewReady(SolarSchoolLocationChangeLoadingView view)
	{
		LoadingView = view;
	}

	public void UpdateLoadingSequence()
	{
		if (SequencePlayer != null)
		{
			return;
		}
		SolarSchoolLocationChangeLoadingView? loadingView = LoadingView;
		AActor obj = ((loadingView != null) ? ((UActorComponent)loadingView.GetRootItem()).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		object obj3;
		if (obj2 == null)
		{
			obj3 = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj2).GetSequencePlayerByKey("Start");
			obj3 = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		ULevelSequencePlayer val = (ULevelSequencePlayer)obj3;
		if (val != null)
		{
			SequencePlayer = (UMovieSceneSequencePlayer?)(object)val;
			SetPlaybackRate(Context.PlaybackRate);
			if (Context.IsPaused)
			{
				SetPaused(paused: true);
			}
			if (CompletionRequested)
			{
				Finish();
			}
		}
	}

	public void SetPlaybackRate(float playbackRate)
	{
		UMovieSceneSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null)
		{
			sequencePlayer.SetPlayRate(playbackRate);
		}
	}

	public void SetPaused(bool paused)
	{
		if (SequencePlayer != null)
		{
			if (paused)
			{
				SequencePlayer.Pause();
			}
			else
			{
				SequencePlayer.Play();
			}
		}
	}

	public void Finish()
	{
		CompletionRequested = true;
		LoadingView?.UiViewSequence?.StopSequenceByKey("Start", needEvent: true, toLastFrame: true);
	}

	private void RegisterTransition<TTransition>(TypedTransitionHandler<TTransition> handler) where TTransition : IVisualNovelTransitionConfigBase
	{
		TransitionHandlers[typeof(TTransition)] = (IVisualNovelTransitionConfigBase transition, EVisualNovelPlaybackMode playbackMode) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return handler((TTransition)(object)transition, playbackMode);
		};
	}

	private static void LogInvalidConfig(string message, string? configType = null)
	{
		Log instance = Log.Instance;
		(string, object) reference = ("configType", configType ?? string.Empty);
		instance.Error((ELogModule)353, (ELogAuthor)44, message, new ReadOnlySpan<(string, object)>(in reference));
	}
}
