using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MediaPlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPlatformVideoMaterialAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MediaPlayer _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MediaPlayer mediaPlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d8;
				}
				MediaPlayer mediaPlayer2 = _003C_003E4__this;
				mediaPlayer.CancelPlatformMaterialLoad();
				UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
				mediaPlayer.MaterialLoadPromise = loadPromise;
				mediaPlayer.MaterialLoadHandle = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(path, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
				{
					mediaPlayer2.MaterialLoadHandle = -1;
					mediaPlayer2.MaterialLoadPromise = null;
					if (material != null && mediaPlayer2.CgTexture != null && ((UnrealObject)mediaPlayer2.CgTexture).IsValid())
					{
						((UUIBatchGeometryRenderable)mediaPlayer2.CgTexture).SetCustomUIMaterial(material);
					}
					loadPromise.TrySetResult();
				}), (EResourceLoadPriority)102, "Ui.UiVideo");
				if (mediaPlayer.MaterialLoadHandle >= 0)
				{
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadPlatformVideoMaterialAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00d8;
				}
				mediaPlayer.MaterialLoadPromise = null;
				goto end_IL_000e;
				IL_00d8:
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
	private struct _003CLoadVideoAndPlay_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string videoName;

		public string videoPath;

		public MediaPlayer _003C_003E4__this;

		public bool isLooping;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MediaPlayer mediaPlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
				}
				string videoName = this.videoName;
				string videoPath = this.videoPath;
				MediaPlayer mediaPlayer2 = _003C_003E4__this;
				bool isLooping = this.isLooping;
				if (!string.IsNullOrEmpty(videoPath))
				{
					mediaPlayer.CleanVideo();
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					mediaPlayer.LoadHandle = ResourceSystem.Instance.LoadAsync<UMediaSource>(videoPath, (Action<UMediaSource, string>)((UMediaSource? mediaSource, string _) =>
					{
						if (mediaSource == null)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("配置名称", videoName);
							buffer[1] = ("视频路径", videoPath);
							instance.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer);
							promise.TrySetResult();
						}
						else
						{
							mediaPlayer2.LoadHandle = -1;
							if (!mediaPlayer2.MediaPlayerObj.OpenSource(mediaSource))
							{
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
								buffer2[0] = ("配置名称", videoName);
								buffer2[1] = ("视频路径", videoPath);
								instance2.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] 打开视频失败", (ReadOnlySpan<(string, object)>)buffer2);
								mediaPlayer2.MediaPlayerObj.Close();
								promise.TrySetResult();
							}
							else
							{
								mediaPlayer2.MediaPlayerObj.SetLooping(isLooping);
								mediaPlayer2.VideoName = videoName;
								promise.TrySetResult();
							}
						}
					}), 100, "Ui.UiVideo");
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadVideoAndPlay_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00f0;
				}
				goto end_IL_000e;
				IL_00f0:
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

	private const string VIDEO_MATERIAL_RECT_CLIP_ID = "M_VideoTextureMat_RectClip";

	private const string VIDEO_MATERIAL_TEXTURE_CLIP_ID = "M_VideoTextureMat_TextureClip";

	protected UUITexture? CgTexture;

	protected UMediaPlayer? MediaPlayerObj;

	protected string? VideoName;

	private int LoadHandle = -1;

	private int MaterialLoadHandle = -1;

	private UniTaskCompletionSource? MaterialLoadPromise;

	private Action<string?>? OnVideoEndCallback;

	private Action<string?>? OnVideoStartCallback;

	private FTimespan? StartSeekTime;

	public MediaPlayer(UUITexture texture)
	{
		CgTexture = texture;
		UTexture texture2 = ((UUITextureBase)CgTexture).GetTexture();
		UMediaTexture val = (UMediaTexture)(object)((texture2 is UMediaTexture) ? texture2 : null);
		MediaPlayerObj = ((val != null) ? val.GetMediaPlayer() : null);
		if (MediaPlayerObj == null)
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] 获取MediaPlayer异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MediaPlayerObj.OnMediaOpened.Add((Action<string>)OnMediaOpen);
		MediaPlayerObj.OnEndReached.Add((Action)OnVideoEnd);
		MediaPlayerObj.OnMediaOpenFailed.Add((Action<string>)OnVideoOpenFailed);
	}

	public void Clear()
	{
		CancelPlatformMaterialLoad();
		CleanVideo();
		UMediaPlayer? mediaPlayerObj = MediaPlayerObj;
		if (mediaPlayerObj != null)
		{
			mediaPlayerObj.OnMediaOpened.Remove((Action<string>)OnMediaOpen);
		}
		UMediaPlayer? mediaPlayerObj2 = MediaPlayerObj;
		if (mediaPlayerObj2 != null)
		{
			mediaPlayerObj2.OnEndReached.Remove((Action)OnVideoEnd);
		}
		UMediaPlayer? mediaPlayerObj3 = MediaPlayerObj;
		if (mediaPlayerObj3 != null)
		{
			mediaPlayerObj3.OnMediaOpenFailed.Remove((Action<string>)OnVideoOpenFailed);
		}
		UMediaPlayer? mediaPlayerObj4 = MediaPlayerObj;
		if (mediaPlayerObj4 != null)
		{
			mediaPlayerObj4.Close();
		}
		MediaPlayerObj = null;
	}

	private void OnMediaOpen(string _)
	{
		if ((UnrealScriptStructProxy)(object)StartSeekTime != (UnrealScriptStructProxy)null)
		{
			UMediaPlayer? mediaPlayerObj = MediaPlayerObj;
			if (mediaPlayerObj != null)
			{
				mediaPlayerObj.Seek(ref StartSeekTime);
			}
			StartSeekTime = null;
		}
		UMediaPlayer? mediaPlayerObj2 = MediaPlayerObj;
		if (mediaPlayerObj2 != null)
		{
			mediaPlayerObj2.Play();
		}
		OnVideoStartCallback?.Invoke(VideoName);
	}

	private void OnVideoEnd()
	{
		OnVideoEndCallback?.Invoke(VideoName);
	}

	private void OnVideoOpenFailed(string _)
	{
		Log.Instance.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] 视频文件打开失败", new ReadOnlySpan<(string, object)>(("视频名称", (object)VideoName)));
	}

	private void CleanVideo()
	{
		if (LoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandle);
			LoadHandle = -1;
		}
		if (MediaPlayerObj != null && !MediaPlayerObj.IsClosed())
		{
			MediaPlayerObj.Close();
		}
		VideoName = null;
	}

	public void PlayVideo(string videoName, string videoPath, bool isLooping = false)
	{
		if (string.IsNullOrEmpty(videoPath))
		{
			return;
		}
		CleanVideo();
		LoadHandle = ResourceSystem.Instance.LoadAsync<UMediaSource>(videoPath, (Action<UMediaSource, string>)((UMediaSource? mediaSource, string _) =>
		{
			if (mediaSource == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("配置名称", videoName);
				buffer2[1] = ("视频路径", videoPath);
				instance2.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				LoadHandle = -1;
				if (!MediaPlayerObj.OpenSource(mediaSource))
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("配置名称", videoName);
					buffer3[1] = ("视频路径", videoPath);
					instance3.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] 打开视频失败", (ReadOnlySpan<(string, object)>)buffer3);
					MediaPlayerObj.Close();
				}
				else
				{
					MediaPlayerObj.SetLooping(isLooping);
					VideoName = videoName;
				}
			}
		}), 100, "Ui.UiVideo");
		if (LoadHandle < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("配置名称", videoName);
			buffer[1] = ("视频路径", videoPath);
			instance.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadVideoAndPlay_003Ed__18))]
	public UniTask LoadVideoAndPlay(string videoName, string videoPath, bool isLooping = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadVideoAndPlay_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.videoName = videoName;
		obj.videoPath = videoPath;
		obj.isLooping = isLooping;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadVideoAndPlay_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopVideo(string videoName)
	{
		if (!(VideoName != videoName))
		{
			if (MediaPlayerObj.IsPlaying() || MediaPlayerObj.IsPaused())
			{
				MediaPlayerObj.Close();
			}
			VideoName = null;
		}
	}

	public void PauseVideo(string videoName)
	{
		if (!(VideoName != videoName) && MediaPlayerObj.IsPlaying())
		{
			MediaPlayerObj.Pause();
		}
	}

	public void ResumeVideo(string videoName)
	{
		if (!(VideoName != videoName) && MediaPlayerObj.IsPaused())
		{
			MediaPlayerObj.Play();
		}
	}

	public void BindCallbackOnVideoEnd(Action<string?> callback)
	{
		OnVideoEndCallback = callback;
	}

	public void BindCallbackOnVideoStart(Action<string?> callback)
	{
		OnVideoStartCallback = callback;
	}

	public float GetVideoAspect(int trackIndex = 0, int formatIndex = 0)
	{
		return MediaPlayerObj.GetVideoTrackAspectRatio(trackIndex, formatIndex);
	}

	public FTimespan? GetPlayTime()
	{
		UMediaPlayer? mediaPlayerObj = MediaPlayerObj;
		if (mediaPlayerObj == null)
		{
			return null;
		}
		return mediaPlayerObj.GetTime();
	}

	public void SetStartSeekTime(FTimespan? time)
	{
		StartSeekTime = time;
	}

	public UniTask ApplyRectClipVideoMaterialAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ApplyPlatformVideoMaterialAsync("M_VideoTextureMat_RectClip");
	}

	public UniTask ApplyTextureClipVideoMaterialAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ApplyPlatformVideoMaterialAsync("M_VideoTextureMat_TextureClip");
	}

	private UniTask ApplyPlatformVideoMaterialAsync(string materialId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsAndroidPlatform() || UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName().Contains("Vulkan"))
		{
			return UniTask.CompletedTask;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(materialId);
		if (string.IsNullOrEmpty(resourcePath))
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)38, "[MediaPlayer] 视频材质路径为空", new ReadOnlySpan<(string, object)>(("MaterialId", (object)materialId)));
			return UniTask.CompletedTask;
		}
		return LoadPlatformVideoMaterialAsync(resourcePath);
	}

	[AsyncStateMachine(typeof(_003CLoadPlatformVideoMaterialAsync_003Ed__30))]
	private UniTask LoadPlatformVideoMaterialAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPlatformVideoMaterialAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPlatformVideoMaterialAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPlatformMaterialLoad()
	{
		if (MaterialLoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MaterialLoadHandle);
			MaterialLoadHandle = -1;
		}
		UniTaskCompletionSource? materialLoadPromise = MaterialLoadPromise;
		if (materialLoadPromise != null)
		{
			materialLoadPromise.TrySetResult();
		}
		MaterialLoadPromise = null;
	}
}
