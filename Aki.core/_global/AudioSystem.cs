using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Utils;

public class AudioSystem : Singleton, ITickable
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPostEventInternal_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

			public int handle;

			private Awaiter<int> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass11_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<int> val;
					if (num != 0)
					{
						val = obj._003C_003E4__this.PostEventImpl(obj.@event, obj.target, obj.args.GetValueOrDefault(), handle).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003C_003CPostEventInternal_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					int result = val.GetResult();
					if (result != 0)
					{
						obj._003C_003E4__this.HandleToPlayingId[handle] = result;
						obj._003C_003E4__this.PlayingIdToHandle[result] = handle;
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

		public AudioSystem _003C_003E4__this;

		public string @event;

		public Nullable target;

		public PostEventArgs? args;

		[AsyncStateMachine(typeof(_003C_003CPostEventInternal_003Eb__0_003Ed))]
		internal UniTask _003CPostEventInternal_003Eb__0(int handle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPostEventInternal_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.handle = handle;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPostEventInternal_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAudioEvent_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UAkAudioEvent> _003C_003Et__builder;

		public AudioSystem _003C_003E4__this;

		public string @event;

		private Awaiter<UAkAudioEvent?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AudioSystem audioSystem = _003C_003E4__this;
			UAkAudioEvent result;
			try
			{
				Awaiter<UAkAudioEvent> val;
				if (num != 0)
				{
					val = audioSystem.AudioEventPool.GetAudioEvent(@event).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAkAudioEvent>, _003CGetAudioEvent_003Ed__28>(ref val, ref this);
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
	private struct _003CPostEventImpl_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public string @event;

		public AudioSystem _003C_003E4__this;

		public PostEventArgs args;

		public Nullable target;

		private Awaiter<UAkAudioEvent?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AudioSystem audioSystem = _003C_003E4__this;
			int result;
			try
			{
				Awaiter<UAkAudioEvent> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (!string.IsNullOrEmpty(@event))
				{
					val = audioSystem.AudioEventPool.GetAudioEvent(@event).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAkAudioEvent>, _003CPostEventImpl_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[Core.AudioSystem] 空的音频事件event参数", default(ReadOnlySpan<(string, object)>));
				result = 0;
				goto end_IL_000e;
				IL_00a8:
				UAkAudioEvent result2 = val.GetResult();
				string text;
				int num2;
				if (result2 == null || !((UnrealObject)result2).IsValid())
				{
					result = 0;
				}
				else
				{
					if (!string.IsNullOrEmpty(args.ExternalSourceName) && !string.IsNullOrEmpty(args.ExternalSourceMediaName))
					{
						UWwiseExternalSourceStatics.SetExternalSourceMediaByName(args.ExternalSourceName, args.ExternalSourceMediaName);
					}
					ECallbackMask eCallbackMask = (args.CallbackMask ?? ECallbackMask.EndOfEvent) | ECallbackMask.EndOfEvent;
					text = @event.ToLower();
					FOnAkPostEventCallback val2 = audioSystem.CreateCallbackDelegate(text, args.CallbackHandler);
					if (!target.HasValue || !target.Value.HasValue)
					{
						num2 = result2.PostOnActor((AActor)null, ref val2, (int)eCallbackMask, false);
						goto IL_0317;
					}
					if (target.Value.IsT3)
					{
						FTransformDouble asT = target.Value.AsT3;
						FVectorDouble location = asT.GetLocation();
						FQuat rotation = asT.GetRotation();
						FRotator val3 = rotation.Rotator();
						num2 = result2.D_PostAtLocation(location, val3, ref val2, (int)eCallbackMask, (UObject)(object)Info.Instance.World);
						goto IL_0317;
					}
					if (target.Value.IsT1)
					{
						AActor asT2 = target.Value.AsT1;
						bool valueOrDefault = args.StopWhenOwnerDestroyed == true;
						num2 = result2.PostOnActor(((UnrealObject)asT2).IsValid() ? asT2 : null, ref val2, (int)eCallbackMask, valueOrDefault);
						goto IL_0317;
					}
					if (target.Value.IsT2)
					{
						UAkComponent asT3 = target.Value.AsT2;
						bool valueOrDefault2 = args.StopWhenOwnerDestroyed == true;
						num2 = result2.PostOnComponent(((UnrealObject)asT3).IsValid() ? asT3 : null, ref val2, (int)eCallbackMask, valueOrDefault2);
						goto IL_0317;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Event", @event);
					buffer[1] = ("Args", args);
					buffer[2] = ("Reason", "目标对象无效");
					instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] PostEvent 执行失败", buffer);
					result = 0;
				}
				goto end_IL_000e;
				IL_0317:
				if (num2 == 0)
				{
					string item = "Global";
					if (target.HasValue)
					{
						if (target.Value.IsT3)
						{
							item = ((object)target.Value.AsT3/*cast due to constrained. prefix*/).ToString();
						}
						else if (target.Value.IsT1)
						{
							item = (((UnrealObject)target.Value.AsT1).IsValid() ? ((UnrealUObject)target.Value.AsT1).GetName() : "InValid Object");
						}
						else if (target.Value.IsT2)
						{
							item = (((UnrealObject)target.Value.AsT2).IsValid() ? ((UnrealUObject)target.Value.AsT2).GetName() : "InValid Object");
						}
						else
						{
							item = "Unknown";
						}
					}
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("Event", @event);
					buffer2[1] = ("Target", item);
					buffer2[2] = ("Args", args);
					buffer2[3] = ("Reason", "SoundEngine 内部异常，可能是播放时TargetObject已销毁");
					instance2.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] PostEvent 执行失败", buffer2);
					result = 0;
				}
				else
				{
					if (text == "play_external_vo_subtitle_assist")
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("PlayingId", num2);
						buffer3[1] = ("Event", @event);
						instance3.Info((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] EndOfEvent 回调注册", buffer3);
					}
					result = num2;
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

	public const int INVALID_PLAYING_ID = 0;

	public const int INVALID_AUDIO_EVENT_VALUE = 0;

	private readonly AudioEventPool AudioEventPool = new AudioEventPool();

	private readonly ExecutionQueue ExecutionQueue = new ExecutionQueue();

	private readonly Dictionary<int, int> HandleToPlayingId = new Dictionary<int, int>();

	private readonly Dictionary<int, int> PlayingIdToHandle = new Dictionary<int, int>();

	private static AudioSystem? _instance;

	public static AudioSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AudioSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Tick(float delta)
	{
		AudioEventPool.Tick(delta);
	}

	public int PostEvent(string @event)
	{
		return PostEventInternal(@event, null);
	}

	public int PostEvent(string @event, AActor? target = null, PostEventArgs? args = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SharpherealAssert.Ensure(target == null || ((UnrealObject)target).IsValid());
		return PostEventInternal(@event, OneOf<AActor, UAkComponent, FTransformDouble>.op_Implicit(target), args);
	}

	public int PostEvent(string @event, UAkComponent? target = null, PostEventArgs? args = null)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return PostEventInternal(@event, OneOf<AActor, UAkComponent, FTransformDouble>.op_Implicit(target), args);
	}

	public int PostEvent(string @event, Nullable target = null, PostEventArgs? args = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = target;
		return PostEventInternal(@event, val.HasValue ? new Nullable(OneOf<AActor, UAkComponent, FTransformDouble>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null), args);
	}

	private int PostEventInternal(string @event, Nullable target, PostEventArgs? args = null)
	{
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.@event = @event;
		CS_0024_003C_003E8__locals8.target = target;
		CS_0024_003C_003E8__locals8.args = args;
		if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals8.@event) || CS_0024_003C_003E8__locals8.@event == "None" || CS_0024_003C_003E8__locals8.@event == "none")
		{
			return 0;
		}
		return ExecutionQueue.Enqueue([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_0._003C_003CPostEventInternal_003Eb__0_003Ed))] (int handle) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass11_0._003C_003CPostEventInternal_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj.handle = handle;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_0._003C_003CPostEventInternal_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	[AsyncStateMachine(typeof(_003CPostEventImpl_003Ed__12))]
	private UniTask<int> PostEventImpl(string @event, Nullable target, PostEventArgs args, int handle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPostEventImpl_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj.@event = @event;
		obj.target = target;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPostEventImpl_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FOnAkPostEventCallback CreateCallbackDelegate(string @event, Action<EAkCallbackType, UAkCallbackInfo?>? handler)
	{
		Action<EAkCallbackType, UAkCallbackInfo?> callback = null;
		callback = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			handler?.Invoke(callbackType, callbackInfo);
			if ((int)callbackType == 0)
			{
				DelegateUtils.ReleaseManualReleaseDelegate((Delegate)callback);
				int playingID = ((UAkEventCallbackInfo)((callbackInfo is UAkEventCallbackInfo) ? callbackInfo : null)).PlayingID;
				int? num = null;
				if (PlayingIdToHandle.TryGetValue(playingID, out var value))
				{
					num = value;
					PlayingIdToHandle.Remove(playingID);
					HandleToPlayingId.Remove(num.Value);
				}
				if (@event == "play_external_vo_subtitle_assist")
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("PlayingId", playingID);
					buffer[1] = ("Event", @event);
					instance.Info((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] EndOfEvent 回调执行", buffer);
				}
			}
		};
		return DelegateUtils.ToManualReleaseDelegate<FOnAkPostEventCallback>((Delegate)callback);
	}

	public void ExecuteAction(string @event, EAudioActionType action, ExecuteActionArgs? args = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(@event))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[Core.AudioSystem] 空的音频事件event参数", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool withActor = args.HasValue && args.Value.Actor != null;
		ExecutionQueue.Enqueue((int handle) =>
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			if (withActor && !((UnrealObject)args.Value.Actor).IsValid())
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] 绑定的 Actor 已失效，跳过执行", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			ExecuteActionArgs valueOrDefault = args.GetValueOrDefault();
			UKuroAudioStatics.ExecuteActionOnEventName(@event, action, valueOrDefault.Actor, valueOrDefault.TransitionDuration ?? 500, (EAudioFadeCurve)(((Nullable)valueOrDefault.TransitionFadeCurve) ?? 4));
			return UniTask.CompletedTask;
		});
	}

	public void ExecuteAction(int handle, EAudioActionType action, ExecuteActionArgs? args = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((int)action == 0 && ExecutionQueue.Cancel(handle))
		{
			return;
		}
		ExecutionQueue.Enqueue((int h) =>
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int? num = null;
			if (HandleToPlayingId.TryGetValue(handle, out var value))
			{
				num = value;
			}
			if (num.HasValue)
			{
				ExecuteActionArgs valueOrDefault = args.GetValueOrDefault();
				UKuroAudioStatics.ExecuteActionOnPlayingId(num.Value, action, valueOrDefault.TransitionDuration ?? 500, (EAudioFadeCurve)(((Nullable)valueOrDefault.TransitionFadeCurve) ?? 4));
			}
			return UniTask.CompletedTask;
		});
	}

	public void SeekOnEvent(string @event, int position, SeekOnEventArgs? args = null)
	{
		if (string.IsNullOrEmpty(@event))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[Core.AudioSystem] 空的音频事件event参数", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool withActor = args.HasValue && args.Value.Actor != null;
		ExecutionQueue.Enqueue((int handle) =>
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			if (withActor && !((UnrealObject)args.Value.Actor).IsValid())
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] 绑定的 Actor 已失效，跳过执行", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			SeekOnEventArgs valueOrDefault = args.GetValueOrDefault();
			if (!valueOrDefault.Handle.HasValue)
			{
				UKuroAudioStatics.SeekOnEventName(@event, position, valueOrDefault.Actor, 0, valueOrDefault.SnapToMarker == true);
			}
			else
			{
				int? num = null;
				if (HandleToPlayingId.TryGetValue(valueOrDefault.Handle.Value, out var value))
				{
					num = value;
				}
				if (num.HasValue)
				{
					UKuroAudioStatics.SeekOnEventName(@event, position, valueOrDefault.Actor, num.Value, valueOrDefault.SnapToMarker == true);
				}
			}
			return UniTask.CompletedTask;
		});
	}

	public int? GetSourcePlayPosition(int handle, bool needLog = false)
	{
		int? num = null;
		if (!HandleToPlayingId.TryGetValue(handle, out var value))
		{
			if (needLog)
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)32, "[Core.AudioSystem] GetSourcePlayPosition", ("playingId", (object)num));
			}
			return null;
		}
		num = value;
		int sourcePlayPosition = UKuroAudioStatics.GetSourcePlayPosition(num.Value, false);
		if ((sourcePlayPosition == -1) & needLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("playingId", num);
			buffer[1] = ("position", sourcePlayPosition);
			instance.Error((ELogModule)34, (ELogAuthor)32, "[Core.AudioSystem] GetSourcePlayPosition", buffer);
		}
		if (sourcePlayPosition != -1)
		{
			return sourcePlayPosition;
		}
		return null;
	}

	public int? GetSourcePlayPositionWithExtrapolation(int handle, bool needLog = false)
	{
		int? num = null;
		if (!HandleToPlayingId.TryGetValue(handle, out var value))
		{
			if (needLog)
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "[Core.AudioSystem] GetSourcePlayPositionWithExtrapolation", ("playingId", (object)num));
			}
			return null;
		}
		num = value;
		int sourcePlayPosition = UKuroAudioStatics.GetSourcePlayPosition(num.Value, false);
		if ((sourcePlayPosition == -1) & needLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("playingId", num);
			buffer[1] = ("position", sourcePlayPosition);
			instance.Warn((ELogModule)34, (ELogAuthor)32, "[Core.AudioSystem] GetSourcePlayPosition", buffer);
		}
		if (sourcePlayPosition > 0)
		{
			return sourcePlayPosition;
		}
		return null;
	}

	public void SetSwitch(string group, string state, AActor actor)
	{
		if (!AudioDefine.SwitchGroups.TryGetValue(group, out IReadOnlySet<string> value))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)3, "AudioDefine.SwitchGroups不存在group的定义", ("group", (object)group));
			return;
		}
		if (value.Count > 0 && !value.Contains(state))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("group", group);
			buffer[1] = ("state", state);
			instance.Error((ELogModule)34, (ELogAuthor)3, "AudioDefine.SwitchGroups的group不存在state的定义", buffer);
			return;
		}
		ExecutionQueue.Enqueue((int handle) =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] 绑定的 Actor 已失效，跳过执行", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			UKuroAudioStatics.SetSwitch(group, state, actor);
			return UniTask.CompletedTask;
		});
	}

	public void SetState(string group, string state, bool check = true)
	{
		if (check)
		{
			if (!AudioDefine.StateGroups.TryGetValue(group, out IReadOnlySet<string> value))
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)3, "AudioDefine.StateGroups不存在group的定义", ("group", (object)group));
				return;
			}
			if (value.Count > 0 && !value.Contains(state))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("group", group);
				buffer[1] = ("state", state);
				instance.Error((ELogModule)34, (ELogAuthor)3, "AudioDefine.StateGroups的group不存在state的定义", buffer);
				return;
			}
		}
		ExecutionQueue.Enqueue((int handle) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			UKuroAudioStatics.SetState(group, state);
			return UniTask.CompletedTask;
		});
	}

	public void SetRtpcValue(string rtpc, float value, SetRtpcValueArgs? args = null)
	{
		SetRtpcValueArgs actualArgs = args.GetValueOrDefault();
		bool withActor = args.HasValue && actualArgs.Actor != null;
		ExecutionQueue.Enqueue((int handle) =>
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (withActor && !((UnrealObject)actualArgs.Actor).IsValid())
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] 绑定的 Actor 已失效，跳过执行", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			UKuroAudioStatics.SetRtpcValue(rtpc, value, actualArgs.Actor, actualArgs.TransitionDuration.GetValueOrDefault(), (EAudioFadeCurve)(((Nullable)actualArgs.TransitionFadeCurve) ?? 4));
			return UniTask.CompletedTask;
		});
	}

	public void StopAll(AActor actor)
	{
		ExecutionQueue.Enqueue((int handle) =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] 绑定的 Actor 已失效，跳过执行", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			UKuroAudioStatics.StopAll(actor);
			return UniTask.CompletedTask;
		});
	}

	public UAkComponent? GetAkComponent(OneOf<AActor, USceneComponent> target, string? socketName = null, Action<AActor, UAkComponent>? onCreated = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FName socketName2 = FName.NAME_None;
		if (!string.IsNullOrEmpty(socketName))
		{
			socketName2 = FNameUtil.GetDynamicFName(socketName) ?? FName.NAME_None;
		}
		return GetAkComponentInternal(target, socketName2, onCreated);
	}

	public UAkComponent? GetAkComponent(OneOf<AActor, USceneComponent> target, Nullable socketName = null, Action<AActor, UAkComponent>? onCreated = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return GetAkComponentInternal(target, socketName ?? FName.NAME_None, onCreated);
	}

	private UAkComponent? GetAkComponentInternal(OneOf<AActor, USceneComponent> target, FName socketName, Action<AActor, UAkComponent>? onCreated = null)
	{
		UAkComponent val = null;
		bool flag = false;
		if (target.IsT1)
		{
			val = UKuroAudioStatics.GetAkComponent(target.AsT1.RootComponent, ref socketName, ref flag);
		}
		else if (target.IsT2)
		{
			val = UKuroAudioStatics.GetAkComponent(target.AsT2, ref socketName, ref flag);
		}
		if (!flag)
		{
			return val;
		}
		AActor val2 = ((val != null) ? ((UActorComponent)val).GetOwner() : null);
		if (onCreated != null && val2 != null && val != null)
		{
			onCreated(val2, val);
		}
		return val;
	}

	public void PreloadAudioEvent(string @event)
	{
		AudioEventPool.PreloadAudioEvent(@event);
	}

	public void ReleaseAudioEvent(string @event)
	{
		AudioEventPool.ReleaseAudioEvent(@event);
	}

	[AsyncStateMachine(typeof(_003CGetAudioEvent_003Ed__28))]
	public UniTask<UAkAudioEvent?> GetAudioEvent(string @event)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAudioEvent_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UAkAudioEvent>.Create();
		obj._003C_003E4__this = this;
		obj.@event = @event;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAudioEvent_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public string? parseAudioEventPathInConfig(string path)
	{
		Match match = Regex.Match(path, "^/Game/Aki/WwiseAudio/Events/(?<name>\\w+)");
		if (!match.Success)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", path);
			buffer[1] = ("reason", "未在 /Game/Aki/WwiseAudio/Events/ 路径下或命名不符合规范");
			instance.Warn((ELogModule)34, (ELogAuthor)57, "[Core.AudioSystem] 非法的 AudioEvent 路径", buffer);
		}
		if (!match.Success)
		{
			return null;
		}
		return match.Groups["name"].Value;
	}

	public string? parseAudioEventPath(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return null;
		}
		string[] array = source.Split('.');
		if (array.Length == 0)
		{
			return null;
		}
		return array[^1].ToLower();
	}

	public string? parseAudioEventPath(TSoftObjectPtr<UAkAudioEvent> source)
	{
		string source2 = ((FSoftObjectPtr)source).ToAssetPathName();
		return parseAudioEventPath(source2);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AudioSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AudioSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
