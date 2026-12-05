using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayAudioPlayerWithProgress : UiPanelBase
{
	private class EInfoDisplayAudioPlayerWithProgressComponents
	{
		public const int TextTimer = 0;

		public const int SliderProgress = 1;

		public const int TogglePlay = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAudioPlayer_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayAudioPlayerWithProgress _003C_003E4__this;

		public string clipPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayAudioPlayerWithProgress infoDisplayAudioPlayerWithProgress = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				AUIBaseActor rootActor = infoDisplayAudioPlayerWithProgress.RootActor;
				UUIExtendToggle extendToggle = infoDisplayAudioPlayerWithProgress.GetExtendToggle(2);
				if (rootActor != null && extendToggle != null)
				{
					infoDisplayAudioPlayerWithProgress.AudioPlayer = new InfoDisplayAudioPlayerImpl((AActor)(object)rootActor, extendToggle);
					UniTask val2 = infoDisplayAudioPlayerWithProgress.AudioPlayer.SetAudioClipPathAndLoadAudio(clipPath);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAudioPlayer_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_009c:
				val.GetResult();
				infoDisplayAudioPlayerWithProgress.AudioDuration = infoDisplayAudioPlayerWithProgress.AudioPlayer.GetMaxDurationInSecond();
				infoDisplayAudioPlayerWithProgress.AudioPlayer.Start();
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

	private InfoDisplayAudioPlayerImpl? AudioPlayer;

	private UUIText? TextTimer;

	private UUISliderComponent? SliderProgress;

	private float AudioDuration = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISliderComponent));
		num2++;
		span[num2] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickPlayAudioBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		TextTimer = GetText(0);
		SliderProgress = GetSlider(1);
		if (TextTimer != null)
		{
			TextTimer.SetText("00:00/00:00", true);
		}
		if (SliderProgress != null)
		{
			SliderProgress.SetValue(0f, true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AudioPlayer?.Release();
	}

	public void Stop()
	{
		AudioPlayer?.Stop();
	}

	[AsyncStateMachine(typeof(_003CInitAudioPlayer_003Ed__9))]
	public UniTask InitAudioPlayer(string clipPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAudioPlayer_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.clipPath = clipPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAudioPlayer_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetOnAudioEnd(Action callback)
	{
		if (AudioPlayer != null)
		{
			AudioPlayer.OverrideEndCallBack = callback;
		}
	}

	public void SetOnPlay(Action callback)
	{
		if (AudioPlayer != null)
		{
			AudioPlayer.OnPlay = callback;
		}
	}

	public void SetOnPause(Action callback)
	{
		if (AudioPlayer != null)
		{
			AudioPlayer.OnPause = callback;
		}
	}

	public void Tick(float deltaTime)
	{
		AudioPlayer?.OnTick(deltaTime);
		InfoDisplayAudioPlayerImpl? audioPlayer = AudioPlayer;
		if (audioPlayer != null && audioPlayer.IsPlaying())
		{
			float currentRunningTimeInSecond = AudioPlayer.GetCurrentRunningTimeInSecond();
			TickTextTimer(currentRunningTimeInSecond);
			TickSliderProgress(currentRunningTimeInSecond);
		}
	}

	private void TickTextTimer(float playingTime)
	{
		if (TextTimer != null)
		{
			TextTimer.SetText(InfoDisplayModel.Instance.ConvertToHourMinuteString(playingTime), true);
		}
	}

	private void TickSliderProgress(float playingTime)
	{
		if (SliderProgress != null)
		{
			float maxValue = SliderProgress.GetMaxValue();
			SliderProgress.SetValue(playingTime / AudioDuration * maxValue, true);
		}
	}

	private void OnClickPlayAudioBtn(EToggleState toggleState)
	{
		AudioPlayer?.OnClickPlayAudioBtn();
	}
}
