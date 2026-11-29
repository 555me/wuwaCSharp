using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryOpDetailView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int Btn = 1;

		public const int Cg = 2;

		public const int PauseItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGalleryOpDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGalleryOpDetailView solarSchoolGalleryOpDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolGalleryOpDetailView.CaptionItem = new SolarSchoolShortCaptionItem();
					UniTask val = solarSchoolGalleryOpDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryOpDetailView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				solarSchoolGalleryOpDetailView.CaptionItem.SetNavCallbacks(solarSchoolGalleryOpDetailView.CloseSelf, solarSchoolGalleryOpDetailView.CloseSelf);
				solarSchoolGalleryOpDetailView.MediaPlayer = new MediaPlayer(solarSchoolGalleryOpDetailView.GetTexture(2));
				solarSchoolGalleryOpDetailView.MediaPlayer.BindCallbackOnVideoStart(solarSchoolGalleryOpDetailView.OnVideoStart);
				solarSchoolGalleryOpDetailView.MediaPlayer.BindCallbackOnVideoEnd(solarSchoolGalleryOpDetailView.OnVideoEnd);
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

	private SolarSchoolShortCaptionItem? CaptionItem;

	private SolarSchoolGalleryData? Data;

	private MediaPlayer? MediaPlayer;

	private bool IsPlaying;

	private bool IsPaused;

	private int AudioHandle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(BtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnVideoStart(string? _)
	{
		PlayAudio();
	}

	private void OnVideoEnd(string? _)
	{
		PlayAudio();
	}

	private void PlayAudio()
	{
		StopAudio();
		string audioResource = Data.Config.AudioResource;
		if (!string.IsNullOrEmpty(audioResource))
		{
			string text = AudioSystem.Instance.parseAudioEventPathInConfig(audioResource);
			if (text != null)
			{
				AudioHandle = AudioSystem.Instance.PostEvent(text);
			}
		}
	}

	private void StopAudio()
	{
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)null);
			AudioHandle = 0;
		}
	}

	private void SetAudioPaused(bool isPaused)
	{
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)(isPaused ? 1 : 2), (Nullable)null);
		}
	}

	private void BtnClick()
	{
		if (!IsPlaying)
		{
			UiAudioSystem.Instance.PlayViewBgm(this, string.Empty);
			MediaPlayer?.PlayVideo(Data.Config.Video, Data.Config.Video, isLooping: true);
			GetItem(3).SetUIActive(false);
			IsPlaying = true;
			return;
		}
		if (IsPaused)
		{
			MediaPlayer?.ResumeVideo(Data.Config.Video);
		}
		else
		{
			MediaPlayer?.PauseVideo(Data.Config.Video);
		}
		IsPaused = !IsPaused;
		SetAudioPaused(IsPaused);
		GetItem(3).SetUIActive(IsPaused);
	}

	public SolarSchoolGalleryOpDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnStart()
	{
		Data = OpenParam as SolarSchoolGalleryData;
	}

	protected override void OnBeforeDestroy()
	{
		StopAudio();
		MediaPlayer?.Clear();
		MediaPlayer = null;
	}
}
