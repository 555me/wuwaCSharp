using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayAudioPlayerImpl
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAudio_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public InfoDisplayAudioPlayerImpl _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayAudioPlayerImpl infoDisplayAudioPlayerImpl = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					InfoDisplayAudioPlayerImpl infoDisplayAudioPlayerImpl2 = _003C_003E4__this;
					infoDisplayAudioPlayerImpl.ResetSpectrum();
					UniTaskCompletionSource<bool> promise = new UniTaskCompletionSource<bool>();
					AudioController.Instance.LoadAndAddCallback(infoDisplayAudioPlayerImpl.AudioClipPath, (Action)(() =>
					{
						if (AudioController.Instance.GetAudioEvent(infoDisplayAudioPlayerImpl2.AudioClipPath, true) == null)
						{
							Log.Instance.Error((ELogModule)163, (ELogAuthor)75, "音频加载失败，请检查配置", new ReadOnlySpan<(string, object)>(("audioPath:", (object)infoDisplayAudioPlayerImpl2.AudioClipPath)));
							infoDisplayAudioPlayerImpl2.AudioEventLoaded = false;
							promise.TrySetResult(false);
						}
						else
						{
							UAkAudioEvent audioEvent = AudioController.Instance.GetAudioEvent(infoDisplayAudioPlayerImpl2.AudioClipPath, true);
							if (audioEvent != null)
							{
								infoDisplayAudioPlayerImpl2.MaxDuration = audioEvent.MaximumDuration;
							}
							infoDisplayAudioPlayerImpl2.AudioEventLoaded = true;
							promise.TrySetResult(true);
						}
					}), (PlayResult)null);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadAudio_003Ed__25>(ref val, ref this);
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
	private struct _003CSetAudioClipPathAndLoadAudio_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string audioPath;

		public InfoDisplayAudioPlayerImpl _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayAudioPlayerImpl infoDisplayAudioPlayerImpl = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				if (!string.IsNullOrEmpty(audioPath))
				{
					infoDisplayAudioPlayerImpl.AudioClipPath = audioPath;
					val = infoDisplayAudioPlayerImpl.LoadAudio().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetAudioClipPathAndLoadAudio_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				goto end_IL_000e;
				IL_0083:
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

	private const int MS_PER_SECOND = 1000;

	private readonly UUIExtendToggle? TogglePlay;

	private readonly AActor? RootActor;

	private float CurrentRunningTime;

	private readonly int PlayFlag = 1;

	private bool PlayState;

	private float MaxDuration;

	private string AudioClipPath = "";

	private bool PauseState;

	private bool AudioEventLoaded;

	private FOnAkPostEventCallback? AudioDelegate;

	public Action? OverrideEndCallBack;

	public Action? OnPlay;

	public Action? OnPause;

	public InfoDisplayAudioPlayerImpl(AActor rootActor, UUIExtendToggle togglePlay)
	{
		RootActor = rootActor;
		TogglePlay = togglePlay;
	}

	public void Start()
	{
		InternalPlay();
	}

	public void Stop()
	{
		Release();
	}

	public void Release()
	{
		ResetSpectrum();
		if (AudioDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(EndCallBack));
			AudioDelegate = null;
		}
	}

	public void SetSpectrumCallBack(Action<TArray<float>, float> spectrumCall)
	{
	}

	[AsyncStateMachine(typeof(_003CSetAudioClipPathAndLoadAudio_003Ed__19))]
	public UniTask SetAudioClipPathAndLoadAudio(string audioPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetAudioClipPathAndLoadAudio_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.audioPath = audioPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetAudioClipPathAndLoadAudio_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnClickPlayAudioBtn()
	{
		InternalPlay();
	}

	public void OnTick(float deltaTime)
	{
		if (IsPlaying())
		{
			RefreshPlayInfo(deltaTime);
		}
	}

	public bool IsPlaying()
	{
		if (PlayState)
		{
			return !PauseState;
		}
		return false;
	}

	public float GetMaxDurationInSecond()
	{
		return MaxDuration;
	}

	public float GetCurrentRunningTimeInSecond()
	{
		return CurrentRunningTime / 1000f;
	}

	[AsyncStateMachine(typeof(_003CLoadAudio_003Ed__25))]
	private UniTask<bool> LoadAudio()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAudio_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAudio_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InternalPlay()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!AudioEventLoaded)
		{
			return;
		}
		if (PlayState)
		{
			if (PauseState)
			{
				ResumeMusic();
			}
			else
			{
				PauseMusic();
			}
		}
		else
		{
			if (AudioDelegate == null)
			{
				AudioDelegate = DelegateUtils.ToManualReleaseDelegate<FOnAkPostEventCallback>((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(EndCallBack));
			}
			PlayAudio(AudioClipPath);
			PlayState = true;
			PauseState = false;
		}
		if (TogglePlay != null)
		{
			TogglePlay.SetToggleState((EToggleState)(!PauseState), false, false, false);
		}
		if (PauseState)
		{
			if (OnPause != null)
			{
				OnPause();
			}
		}
		else if (OnPlay != null)
		{
			OnPlay();
		}
	}

	private void PauseMusic()
	{
		PauseState = true;
		UAkAudioEvent audioEvent = AudioController.Instance.GetAudioEvent(AudioClipPath, false);
		if (audioEvent != null && RootActor != null)
		{
			AudioController.Instance.ExecuteActionOnEvent(audioEvent, (EAkActionOnEventType)1, RootActor);
		}
	}

	private void ResumeMusic()
	{
		PauseState = false;
		UAkAudioEvent audioEvent = AudioController.Instance.GetAudioEvent(AudioClipPath, false);
		if (audioEvent != null && RootActor != null)
		{
			AudioController.Instance.ExecuteActionOnEvent(audioEvent, (EAkActionOnEventType)2, RootActor);
		}
	}

	private void EndCallBack(EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)callbackType != 0 || !PlayState)
		{
			return;
		}
		if (RootActor != null)
		{
			AudioController.Instance.StopAudio(RootActor);
		}
		if (OverrideEndCallBack != null)
		{
			OverrideEndCallBack();
		}
		else
		{
			string audioClipPath = AudioClipPath;
			if (AudioController.Instance.GetAudioEvent(audioClipPath, false) != null)
			{
				PlayAudio(audioClipPath);
			}
		}
		CurrentRunningTime = 0f;
	}

	private void PlayAudio(string audioPath)
	{
		if (RootActor != null)
		{
			AudioController.Instance.PlayAudioByEventPath(audioPath, RootActor, (int?)PlayFlag, AudioDelegate, (bool?)null, true, "");
		}
	}

	private void RefreshPlayInfo(float deltaTime)
	{
		CurrentRunningTime += deltaTime;
		if (CurrentRunningTime >= MaxDuration * 1000f)
		{
			CurrentRunningTime = MaxDuration * 1000f;
		}
	}

	private void ResetSpectrum()
	{
		if (RootActor != null)
		{
			AudioController.Instance.StopAudio(RootActor);
		}
		CurrentRunningTime = 0f;
		PlayState = false;
		AudioEventLoaded = false;
	}
}
