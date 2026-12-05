using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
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
	private struct _003CLoadVideoMaterial_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGalleryOpDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGalleryOpDetailView solarSchoolGalleryOpDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					SolarSchoolGalleryOpDetailView solarSchoolGalleryOpDetailView2 = _003C_003E4__this;
					solarSchoolGalleryOpDetailView.CancelMaterialLoad();
					UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTexture");
					solarSchoolGalleryOpDetailView.MaterialLoadHandle = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						solarSchoolGalleryOpDetailView2.MaterialLoadHandle = -1;
						((UUIBatchGeometryRenderable)solarSchoolGalleryOpDetailView2.GetTexture(2)).SetCustomUIMaterial(material);
						loadPromise.TrySetResult();
					}), (EResourceLoadPriority)102, solarSchoolGalleryOpDetailView.MemoryTag);
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadVideoMaterial_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGalleryOpDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Invalid comparison between Unknown and I4
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGalleryOpDetailView solarSchoolGalleryOpDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011d;
					}
					solarSchoolGalleryOpDetailView.CaptionItem = new SolarSchoolShortCaptionItem();
					val2 = solarSchoolGalleryOpDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolGalleryOpDetailView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				solarSchoolGalleryOpDetailView.CaptionItem.SetNavCallbacks(solarSchoolGalleryOpDetailView.CloseSelf, solarSchoolGalleryOpDetailView.CloseSelf);
				if ((int)Info.Instance.PlatformType == 2)
				{
					val2 = solarSchoolGalleryOpDetailView.LoadVideoMaterial();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_011d;
				}
				goto IL_0124;
				IL_011d:
				val.GetResult();
				goto IL_0124;
				IL_0124:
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

	private int MaterialLoadHandle = -1;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadVideoMaterial_003Ed__10))]
	private UniTask LoadVideoMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadVideoMaterial_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadVideoMaterial_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelMaterialLoad()
	{
		if (MaterialLoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MaterialLoadHandle);
			MaterialLoadHandle = -1;
		}
	}

	private void OnVideoStart(string? _)
	{
		PlayAudio();
	}

	private void OnVideoEnd(string? _)
	{
		PlayAudio();
	}

	private string? GetAudioEventName()
	{
		string audioResource = Data.Config.AudioResource;
		if (string.IsNullOrEmpty(audioResource))
		{
			return null;
		}
		return AudioSystem.Instance.parseAudioEventPathInConfig(audioResource);
	}

	private void PlayAudio()
	{
		StopAudio();
		string audioEventName = GetAudioEventName();
		if (audioEventName != null)
		{
			AudioHandle = AudioSystem.Instance.PostEvent(audioEventName);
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)(isPaused ? 1 : 2), (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
	}

	private void SeekAudioToVideo()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (AudioHandle != 0)
		{
			string audioEventName = GetAudioEventName();
			FTimespan val = MediaPlayer?.GetPlayTime();
			if (audioEventName != null && !((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
			{
				int num = (int)UKismetMathLibrary.GetTotalMilliseconds(val);
				AudioSystem.Instance.SeekOnEvent(audioEventName, num, (Nullable)new SeekOnEventArgs
				{
					Handle = AudioHandle
				});
			}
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
		if (!IsPaused)
		{
			SeekAudioToVideo();
		}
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
		CancelMaterialLoad();
		MediaPlayer?.Clear();
		MediaPlayer = null;
	}
}
