using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Seq_BP.BPSeqDissolve;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class VideoBpController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadMp4Internal_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string id;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				if (num != 1)
				{
					string id = this.id;
					CustomPromise promise = new CustomPromise();
					Nullable videoData = VideoConfig.Instance.GetVideoData(id);
					UniTask promise2;
					if (!videoData.HasValue)
					{
						promise.SetResult();
						promise2 = promise.Promise;
						val = promise2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadMp4Internal_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
					ResourceSystem instance = ResourceSystem.Instance;
					VideoData value = videoData.Value;
					instance.LoadAsync<UMediaSource>(value.CgFile, (Action<UMediaSource, string>)((UMediaSource? mediaSource, string _) =>
					{
						//IL_0032: Unknown result type (might be due to invalid IL or missing references)
						//IL_0037: Unknown result type (might be due to invalid IL or missing references)
						//IL_005c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0061: Unknown result type (might be due to invalid IL or missing references)
						if (mediaSource == null)
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							ref(string, object) reference = ref buffer[0];
							VideoData value2 = videoData.Value;
							reference = ("配置名称", value2.CgName);
							ref(string, object) reference2 = ref buffer[1];
							value2 = videoData.Value;
							reference2 = ("视频路径", value2.CgFile);
							instance2.Error((ELogModule)136, (ELogAuthor)46, "PreloadMp4Internal mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer);
							promise.SetResult();
						}
						else
						{
							VideoBpModel.Instance.AddToPreloadMap(id, mediaSource);
							promise.SetResult();
						}
					}), (EResourceLoadPriority)102, "js_undefined");
					promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadMp4Internal_003Ed__6>(ref val, ref this);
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
				goto end_IL_0007;
				IL_00bb:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CPreloadMp4s_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<string> mp4s;

		public VideoBpController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoBpController videoBpController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask[] array = new UniTask[mp4s.Count];
					for (int i = 0; i < mp4s.Count; i++)
					{
						string id = mp4s[i];
						array[i] = videoBpController.PreloadMp4Internal(id);
					}
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadMp4s_003Ed__5>(ref val2, ref this);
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

	private static VideoBpController? _Instance;

	public static VideoBpController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	private BP_MediaDissolveManagea_C? SpawnOrGetBp()
	{
		return VideoBpModel.Instance.SpawnOrGetVideoBp();
	}

	public void RemoveBp()
	{
		VideoBpModel.Instance.RemoveOnVideoEnd();
	}

	public void RemovePreload()
	{
		VideoBpModel.Instance.RemovePreload();
	}

	[AsyncStateMachine(typeof(_003CPreloadMp4s_003Ed__5))]
	public UniTask PreloadMp4s(List<string> mp4s)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadMp4s_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mp4s = mp4s;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadMp4s_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadMp4Internal_003Ed__6))]
	private UniTask PreloadMp4Internal(string id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadMp4Internal_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadMp4Internal_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool PlayEffect(IPlayDissolveEffect inParams)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		BP_MediaDissolveManagea_C bp = SpawnOrGetBp();
		if (bp == null)
		{
			Log.Instance.Info((ELogModule)25, (ELogAuthor)46, "[VideoBp]生成VideoBp蓝图失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Nullable videoData = VideoConfig.Instance.GetVideoData(((PlayEffect2)inParams).Path);
		if (!videoData.HasValue)
		{
			Log.Instance.Info((ELogModule)25, (ELogAuthor)46, "[VideoBp]获取VideoData失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		IPlayDissolveEffectInActorPosConfig playInActorPos = inParams.PlayInActorPos;
		bool playInActorPos2 = playInActorPos != null;
		FVector2D aspectRatio = GetAspectRatioSize(playInActorPos);
		VideoBpModel.Instance.UpdateVideoBpAttach(playInActorPos2);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("视频", ((PlayEffect2)inParams).Path);
		buffer[1] = ("PlayInActorPos", playInActorPos2);
		buffer[2] = ("AspectRatio", ((object)aspectRatio/*cast due to constrained. prefix*/).ToString());
		instance.Info((ELogModule)136, (ELogAuthor)75, "[VideoBp]PlayEffect", (ReadOnlySpan<(string, object)>)buffer);
		VideoBpModel instance2 = VideoBpModel.Instance;
		VideoData value = videoData.Value;
		UMediaSource fromPreloadMap = instance2.GetFromPreloadMap(value.CgName);
		if (fromPreloadMap != null)
		{
			BP_MediaDissolveManagea_C bP_MediaDissolveManagea_C = bp;
			value = videoData.Value;
			bP_MediaDissolveManagea_C.PlayEffect(value.CgFile, new FVector2D(inParams.ScreenPos.X.GetValueOrDefault(), inParams.ScreenPos.Y.GetValueOrDefault()), inParams.Scale ?? 1f, inParams.FadeInTime ?? 1f, inParams.FadeOutTime ?? 1f, fromPreloadMap, inParams.IsFullScreenMask == true, playInActorPos2, aspectRatio);
			return true;
		}
		ResourceSystem instance3 = ResourceSystem.Instance;
		value = videoData.Value;
		instance3.LoadAsync<UMediaSource>(value.CgFile, (Action<UMediaSource, string>)((UMediaSource? loadedMediaSource, string _) =>
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			VideoData value2;
			if (loadedMediaSource == null)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				ref(string, object) reference = ref buffer2[0];
				value2 = videoData.Value;
				reference = ("配置名称", value2.CgName);
				ref(string, object) reference2 = ref buffer2[1];
				value2 = videoData.Value;
				reference2 = ("视频路径", value2.CgFile);
				instance4.Error((ELogModule)136, (ELogAuthor)46, "VideoBpController mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				BP_MediaDissolveManagea_C bP_MediaDissolveManagea_C2 = bp;
				value2 = videoData.Value;
				bP_MediaDissolveManagea_C2.PlayEffect(value2.CgFile, new FVector2D(inParams.ScreenPos.X.GetValueOrDefault(), inParams.ScreenPos.Y.GetValueOrDefault()), inParams.Scale ?? 1f, inParams.FadeInTime ?? 1f, inParams.FadeOutTime ?? 1f, loadedMediaSource, inParams.IsFullScreenMask == true, playInActorPos2, aspectRatio);
			}
		}), (EResourceLoadPriority)102, "js_undefined");
		return true;
	}

	private static FVector2D GetAspectRatioSize(IPlayDissolveEffectInActorPosConfig? config)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (config != null && (int)config.AspectRatio == 0)
		{
			return new FVector2D(1920f, 1080f);
		}
		return new FVector2D(2560f, 1080f);
	}

	public static VideoBpController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new VideoBpController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VideoBpController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
