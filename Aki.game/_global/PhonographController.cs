using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class PhonographController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUnlockMusicRequest_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<int> itemList;

		public PhonographController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhonographController phonographController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				Awaiter<int?> val;
				PhantomMusicUnlockResponse val4;
				switch (num)
				{
				default:
				{
					PhantomMusicUnlockRequest val3 = PhantomMusicUnlockRequest.Create();
					val3.Items.AddRange((IEnumerable<int>)itemList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)25144, (IMessage)(object)val3, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CUnlockMusicRequest_003Ed__3>(ref val2, ref this);
						return;
					}
					goto IL_009d;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0152;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0152:
					result = val.GetResult().HasValue;
					goto end_IL_000e;
					IL_009d:
					val4 = (PhantomMusicUnlockResponse)val2.GetResult();
					if (val4 != null)
					{
						if ((int)val4.ErrorCode != 0)
						{
							val = UiManager.Instance.OpenViewAsync(EUiViewName.PhonographNewMusicView, new PhonographNewMusicViewOpenParam
							{
								UnlockMusicList = new List<int>(),
								CloseCallback = phonographController.OpenView
							}).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CUnlockMusicRequest_003Ed__3>(ref val, ref this);
								return;
							}
							goto IL_0152;
						}
						PhonographModel.Instance.NewMusicIds = new List<int>((IEnumerable<int>)val4.AddMusicIds);
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhonographNewMusicView, new PhonographNewMusicViewOpenParam
						{
							UnlockMusicList = new List<int>((IEnumerable<int>)val4.AddMusicIds),
							CloseCallback = phonographController.OpenView
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CUnlockMusicRequest_003Ed__3>(ref val, ref this);
							return;
						}
						break;
					}
					result = false;
					goto end_IL_000e;
				}
				result = val.GetResult().HasValue;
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

	private static PhonographController? _Instance;

	public static PhonographController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19275, (Action<IMessage, CallbackStatus>)OnPhantomMusicNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19275);
	}

	protected override bool OnLeaveLevel()
	{
		PhonographModel.Instance.GlobalMusicId = 0;
		StopMusic();
		return true;
	}

	[AsyncStateMachine(typeof(_003CUnlockMusicRequest_003Ed__3))]
	public UniTask<bool> UnlockMusicRequest(List<int> itemList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUnlockMusicRequest_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.itemList = itemList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUnlockMusicRequest_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendMusicSaveRequest(int musicId)
	{
		PhantomMusicSaveRequest val = PhantomMusicSaveRequest.Create();
		val.Music = musicId;
		Net.Instance.Call((ERequestMessageId)17072, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			PhantomMusicSaveResponse val2 = (PhantomMusicSaveResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 17072);
			}
		}), 0);
	}

	private void OnPhantomMusicNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhantomMusicNotify val = (PhantomMusicNotify)msg;
		Log.Instance.Info((ELogModule)34, (ELogAuthor)59, "Server Notify Post Audio", new ReadOnlySpan<(string, object)>(("musicId", (object)val.Music)));
		PhonographModel.Instance.GlobalMusicId = val.Music;
		PlayGlobalMusic(val.Music, isForce: true);
	}

	public void OpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.PhonographView);
	}

	public void SwitchMusicRequest(int musicId, Action callback)
	{
		PhantomMusicSwitchRequest val = PhantomMusicSwitchRequest.Create();
		val.MusicId = musicId;
		Net.Instance.Call((ERequestMessageId)23417, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			PhantomMusicSwitchResponse val2 = (PhantomMusicSwitchResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				ScrollingTipsController.Instance.ShowTipsById("PhonographSwitchMusicSuccess");
				PhonographModel.Instance.RecordMusicId = musicId;
				callback();
			}
		}), 0);
	}

	public int PlayMusic(int musicId, bool isGlobal = false)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (musicId != 0 && IsMusicAlbumExpired(musicId))
		{
			HandleTimeLimitMusicExpired(musicId);
			return 0;
		}
		if (isGlobal)
		{
			return PlayGlobalMusic(musicId);
		}
		AActor val = PhonographModel.Instance?.EntityActor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			AudioSystem.Instance.StopAll(val);
		}
		Nullable val2 = PhonographConfig.Instance?.GetMusicById(musicId);
		if (!val2.HasValue)
		{
			return 0;
		}
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return 0;
		}
		StopMusic(isEmit: false);
		int handleId = 0;
		AudioSystem instance = AudioSystem.Instance;
		PhonographMusic value = val2.Value;
		handleId = instance.PostEvent(value.MusicEvent, val, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				if ((int)callbackType == 1 && handleId == PhonographModel.Instance.CurrentMusicHandleId)
				{
					OnMusicEnd();
				}
			}
		});
		PhonographModel.Instance.CurrentMusicHandleId = handleId;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<float>(PhonographModel.Instance.GetMusicDuration(musicId), (Action<float>)((float d) =>
		{
			PhonographModel.Instance.CurrentPlayMusicTotalTime = (int)d;
			PhonographModel.Instance.CurrentPlayMusicTime = 0;
			PhonographModel.Instance.CurrentPlayMusicId = musicId;
		})));
		return handleId;
	}

	public int PlayGlobalMusic(int musicId, bool isForce = false)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (musicId == 0)
		{
			StopMusic(isEmit: false);
			return 0;
		}
		if (musicId == PhonographModel.Instance.GlobalMusicId && !isForce)
		{
			return 0;
		}
		Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
		if (!val.HasValue)
		{
			return 0;
		}
		StopMusic(isEmit: false);
		AudioSystem.Instance.SetRtpcValue("phonograph_switch_to_2d", 1f, (Nullable)null);
		int handleId = 0;
		AudioSystem instance = AudioSystem.Instance;
		PhonographMusic value = val.Value;
		handleId = instance.PostEvent(value.MusicEvent, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				if ((int)callbackType == 1 && handleId == PhonographModel.Instance.CurrentMusicHandleId)
				{
					OnMusicEnd();
				}
			}
		});
		PhonographModel.Instance.CurrentMusicHandleId = handleId;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<float>(PhonographModel.Instance.GetMusicDuration(musicId), (Action<float>)((float d) =>
		{
			PhonographModel.Instance.CurrentPlayMusicTotalTime = (int)d;
			PhonographModel.Instance.CurrentPlayMusicTime = 0;
			PhonographModel.Instance.CurrentPlayMusicId = musicId;
		})));
		return handleId;
	}

	private void OnMusicEnd()
	{
		int currentPlayMusicId = PhonographModel.Instance.CurrentPlayMusicId;
		if (currentPlayMusicId != 0 && IsMusicAlbumExpired(currentPlayMusicId))
		{
			HandleTimeLimitMusicExpired(currentPlayMusicId);
		}
		else
		{
			ContinuePlayAfterMusicEnd();
		}
	}

	public bool IsMusicAlbumExpired(int musicId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhonographConfig.Instance?.GetMusicById(musicId);
		if (!val.HasValue)
		{
			return false;
		}
		PhonographMusic value = val.Value;
		for (int i = 0; i < value.AlbumLength; i++)
		{
			if (MotorcycleMusicPlayerModel.Instance.ShouldFallbackForExpired(value.Album(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void ContinuePlayAfterMusicEnd()
	{
		if (PhonographModel.Instance.CurrentPlayMusicId == 0)
		{
			StopMusic();
		}
		else if (!PhonographModel.Instance.IsGlobal)
		{
			StopMusic();
		}
		else
		{
			PlayGlobalMusic(PhonographModel.Instance.GlobalMusicId, isForce: true);
		}
	}

	private void HandleTimeLimitMusicExpired(int expiredMusicId)
	{
		StopMusic();
		if (PhonographModel.Instance.GlobalMusicId == expiredMusicId)
		{
			PhonographModel.Instance.GlobalMusicId = 0;
			SendMusicSaveRequest(0);
		}
		if (PhonographModel.Instance.RecordMusicId == expiredMusicId)
		{
			PhonographModel.Instance.RecordMusicId = 0;
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("MotorMusic_TimeLimited_tips");
		if (UiManager.Instance.IsViewShow(EUiViewName.PhonographView))
		{
			EventSystem.Instance.Emit(EEventName.OnPhonographMusicForceRefresh, 1);
		}
	}

	public void StopMusic(bool isEmit = true)
	{
		AudioSystem.Instance.SetRtpcValue("phonograph_switch_to_2d", 0f, (Nullable)null);
		AActor val = PhonographModel.Instance?.EntityActor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			AudioSystem.Instance.StopAll(val);
		}
		if (PhonographModel.Instance.CurrentMusicHandleId != 0)
		{
			AudioSystem.Instance.ExecuteAction(PhonographModel.Instance.CurrentMusicHandleId, (EAudioActionType)0, (Nullable)null);
			PhonographModel.Instance.CurrentMusicHandleId = 0;
		}
		EventSystem.Instance.Emit(EEventName.OnPhonographPlayStop);
		PhonographModel.Instance.CurrentPlayMusicId = 0;
		PhonographModel.Instance.CurrentPlayMusicTime = 0;
		PhonographModel.Instance.CurrentPlayMusicTotalTime = 0;
		if (isEmit)
		{
			EventSystem.Instance.Emit(EEventName.OnPhonographSwitchMusic);
		}
	}

	public void PlayMusicByEntityId(int entityId)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		int playIdRecord = PhonographModel.Instance.GetPlayIdRecord(entityId);
		if (playIdRecord != 0)
		{
			AudioSystem.Instance.ExecuteAction(playIdRecord, (EAudioActionType)0, (Nullable)null);
		}
		int recordMusicId = PhonographModel.Instance.GetRecordMusicId(entityId);
		if (recordMusicId == 0)
		{
			return;
		}
		Nullable val = PhonographConfig.Instance?.GetMusicById(recordMusicId);
		if (!val.HasValue)
		{
			return;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(entityId);
		if (entityHandle != null)
		{
			WorldEntity? entity = entityHandle.Entity;
			BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent != null)
			{
				AudioSystem instance = AudioSystem.Instance;
				PhonographMusic value = val.Value;
				int musicId = instance.PostEvent(value.MusicEvent, baseActorComponent.Owner, (Nullable)null);
				PhonographModel.Instance.SetPlayIdRecord(entityId, musicId);
			}
		}
	}

	public void StopMusicByEntityId(int entityId)
	{
		int playIdRecord = PhonographModel.Instance.GetPlayIdRecord(entityId);
		if (playIdRecord != 0)
		{
			AudioSystem.Instance.ExecuteAction(playIdRecord, (EAudioActionType)0, (Nullable)null);
			PhonographModel.Instance.RemovePlayIdRecord(entityId);
		}
	}

	public static PhonographController GetOrCreateInstance()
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
		_Instance = new PhonographController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhonographController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
