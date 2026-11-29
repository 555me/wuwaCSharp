using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class UiBehaviorGachaSequence : IUiBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnUiCreateAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnUiCreateAsync_003Ed__8>(ref val, ref this);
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
	private struct _003CPreLoadLevelSequence_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public UiBehaviorGachaSequence _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiBehaviorGachaSequence uiBehaviorGachaSequence = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				if (roleId <= 0)
				{
					Log.Instance.Error((ELogModule)91, (ELogAuthor)59, "Invalid roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
				}
				else
				{
					if (!uiBehaviorGachaSequence.LevelSequenceActorCache.ContainsKey(roleId))
					{
						UniTask val2 = PersonalUtil.PreloadRoleSequence(roleId, uiBehaviorGachaSequence.LevelSequenceActorCache, uiBehaviorGachaSequence.MeshStreamTaskMap);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreLoadLevelSequence_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0103;
					}
					Log.Instance.Error((ELogModule)91, (ELogAuthor)59, "LevelSequenceActor already cached", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
				}
				goto end_IL_000e;
				IL_0103:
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
	private struct _003CPreloadLevelSequenceList_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> roleIdList;

		public UiBehaviorGachaSequence _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiBehaviorGachaSequence uiBehaviorGachaSequence = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = roleIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (current > 0 && !uiBehaviorGachaSequence.LevelSequenceActorCache.ContainsKey(current))
							{
								list.Add(uiBehaviorGachaSequence.PreLoadLevelSequence(current));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadLevelSequenceList_003Ed__15>(ref val2, ref this);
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

	private bool NeedProcessSkyBlending;

	private int OriginDepthOfFieldQuality;

	public ULevelSequencePlayer? RoleShowSequence;

	private BP_UpdateInteract_C? UpdateInteractBp;

	private AActor? SceneEmptyCamera;

	private AActor? SceneSequenceCamera;

	private readonly Dictionary<int, ALevelSequenceActor?> LevelSequenceActorCache = new Dictionary<int, ALevelSequenceActor>();

	private readonly Dictionary<int, int> MeshStreamTaskMap = new Dictionary<int, int>();

	[AsyncStateMachine(typeof(_003COnUiCreateAsync_003Ed__8))]
	public UniTask OnUiCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnUiCreateAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnUiCreateAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnUiStart()
	{
		NeedProcessSkyBlending = UKismetSystemLibrary.GetConsoleVariableIntValue("r.SkyBlending.AllowSettingLerpPerFrame") == 0;
		if (NeedProcessSkyBlending)
		{
			UKuroSequencePerformanceManager.SimpleExecuteCommand("r.SkyBlending.AllowSettingLerpPerFrame 1");
		}
		if (Info.Instance.IsMacPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion 0", (APlayerController)null);
		}
		if (Info.Instance.IsLowMemoryDevice)
		{
			OriginDepthOfFieldQuality = UKismetSystemLibrary.GetConsoleVariableIntValue("r.DepthOfFieldQuality");
			if (OriginDepthOfFieldQuality != 0)
			{
				UKuroSequencePerformanceManager.SimpleExecuteCommand("r.DepthOfFieldQuality 0");
			}
		}
		MenuController.Instance.CloseAllFilter();
	}

	public void OnUiShow()
	{
	}

	public void OnUiHide()
	{
	}

	public void BindUpdateInteractBp(BP_UpdateInteract_C bp)
	{
		UpdateInteractBp = bp;
		((AActor)UpdateInteractBp).SetTickableWhenPaused(true);
	}

	public void BindSceneSequenceCamera(AActor camera)
	{
		SceneSequenceCamera = camera;
	}

	public void BindEmptySequenceCamera(AActor camera)
	{
		SceneEmptyCamera = camera;
	}

	[AsyncStateMachine(typeof(_003CPreloadLevelSequenceList_003Ed__15))]
	public UniTask PreloadLevelSequenceList(List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadLevelSequenceList_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadLevelSequenceList_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreLoadLevelSequence_003Ed__16))]
	public UniTask PreLoadLevelSequence(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreLoadLevelSequence_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreLoadLevelSequence_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayRoleSequence(int roleId, int releaseRoleIdAfterPlay = 0)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (roleId <= 0)
		{
			return;
		}
		if (!LevelSequenceActorCache.TryGetValue(roleId, out ALevelSequenceActor sequenceActor) || sequenceActor == null)
		{
			Log.Instance.Error((ELogModule)91, (ELogAuthor)59, "UiBehaviorGachaSequence 未找到SequenceActor", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		else if (RoleShowSequence != null)
		{
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.PersonalRootView, show: true);
			UAkComponent val = null;
			TTimerAction val3 = default;
			AudioSystem.Instance.PostEvent("stop_gacha_role_audio", val, (Nullable)new PostEventArgs
			{
				CallbackMask = (ECallbackMask)1,
				CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0047: Unknown result type (might be due to invalid IL or missing references)
					//IL_004c: Unknown result type (might be due to invalid IL or missing references)
					//IL_004e: Expected Obj, but got Unknown
					//IL_0053: Expected Obj, but got Unknown
					if ((int)callbackType == 0)
					{
						ULevelSequencePlayer? roleShowSequence = RoleShowSequence;
						if (roleShowSequence != null)
						{
							((UMovieSceneSequencePlayer)roleShowSequence).Pause();
						}
						ULevelSequencePlayer? roleShowSequence2 = RoleShowSequence;
						if (roleShowSequence2 != null)
						{
							((UMovieSceneSequencePlayer)roleShowSequence2).GoToEndAndStop((EUpdatePositionMethod)0);
						}
						TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
						TTimerAction val2 = val3;
						if (val2 == null)
						{
							val3 = (float _) =>
							{
								StartPlaySequence(roleId, sequenceActor);
								UiLayer.Instance.SetShowMaskLayer(EUiViewName.PersonalRootView, show: false);
								if (releaseRoleIdAfterPlay > 0 && releaseRoleIdAfterPlay != roleId)
								{
									ReleaseLevelSequenceActor(releaseRoleIdAfterPlay);
								}
							};
							TTimerAction val4 = val3;
							val3 = val3;
							val2 = val4;
						}
						gameplayTimeInstance.Next(val2, (Stat)null, (string)null);
					}
				}
			});
		}
		else
		{
			StartPlaySequence(roleId, sequenceActor);
			if (releaseRoleIdAfterPlay > 0 && releaseRoleIdAfterPlay != roleId)
			{
				ReleaseLevelSequenceActor(releaseRoleIdAfterPlay);
			}
		}
	}

	private void StartPlaySequence(int roleId, ALevelSequenceActor sequenceActor)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected Obj, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		if (SceneSequenceCamera == null)
		{
			Log.Instance.Error((ELogModule)91, (ELogAuthor)59, "未设置SceneSequenceCamera", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(roleId);
		if (!gachaTextureInfo.HasValue)
		{
			return;
		}
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("PlaySequence");
		ULevelSequence sequence = sequenceActor.GetSequence();
		UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
		UKuroSequencePerformanceManager.OpenKuroPerformanceMode(sequence);
		CameraController.Instance.SetViewTarget(SceneSequenceCamera, "UiBehaviorGachaSequence", 0f, (EViewTargetBlendFunction)0);
		sequenceActor.bOverrideInstanceData = true;
		((AActor)sequenceActor).SetTickableWhenPaused(!GameModeModel.Instance.IsMulti);
		sequenceActor.AddBindingByTag(GachaScanView.SCENE_CAMERA_TAG, SceneSequenceCamera, false, true);
		UObject defaultInstanceData = sequenceActor.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		if (val == null)
		{
			return;
		}
		FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
		val.TransformOrigin = transformOrigin;
		GachaTextureInfo value = gachaTextureInfo.Value;
		if (value.BindPoint != null)
		{
			value = gachaTextureInfo.Value;
			if (value.BindPoint.Length > 0)
			{
				value = gachaTextureInfo.Value;
				val.TransformOriginActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(value.BindPoint).Value, (ECollectActorType)1);
				goto IL_017e;
			}
		}
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("KuroUiSceneRoot").Value, (ECollectActorType)1);
		if (actorWithTag != null)
		{
			FTransform transformOrigin2 = UKismetMathLibrary.Conv_TransformDoubleToTransform(actorWithTag.D_GetTransform());
			val.TransformOrigin = transformOrigin2;
		}
		goto IL_017e;
		IL_017e:
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(roleId);
		if (roleInfoById.HasValue)
		{
			BP_UpdateInteract_C? updateInteractBp = UpdateInteractBp;
			if (updateInteractBp != null)
			{
				RoleInfo value2 = roleInfoById.Value;
				updateInteractBp.UpdateGachaShowItem(roleId, (byte)value2.QualityId);
			}
			RoleShowSequence = sequenceActor.SequencePlayer;
			if (RoleShowSequence != null)
			{
				FFrameTime time = ((UMovieSceneSequencePlayer)RoleShowSequence).GetStartTime().Time;
				((UMovieSceneSequencePlayer)RoleShowSequence).SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
				{
					Frame = time,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)1
				});
				((UMovieSceneSequencePlayer)RoleShowSequence).PlayToWithEventSweep(new FMovieSceneSequencePlaybackParams
				{
					Frame = time,
					MarkedFrame = "A",
					PositionType = (EMovieScenePositionType)2,
					UpdateMethod = (EUpdatePositionMethod)0
				});
				PersonalUtil.ApplyTickableWhenPausedOnRuntimeBindings(sequenceActor);
			}
		}
	}

	public void PlayEmptySequence()
	{
		if (SceneEmptyCamera == null)
		{
			Log.Instance.Error((ELogModule)91, (ELogAuthor)59, "未设置SceneEmptyCamera", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StopCurrentSequence();
		UpdateInteractBp?.UpdateGachaShowItem(3, 4);
		CameraController.Instance.SetViewTarget(SceneEmptyCamera, "RoleNewJoinView.SceneEmptyCamera", 0f, (EViewTargetBlendFunction)0);
	}

	public void StopCurrentSequence()
	{
		if (RoleShowSequence != null)
		{
			((UMovieSceneSequencePlayer)RoleShowSequence).Pause();
			((UMovieSceneSequencePlayer)RoleShowSequence).GoToEndAndStop((EUpdatePositionMethod)0);
			AudioSystem.Instance.PostEvent("stop_gacha_role_audio");
		}
	}

	public void SetSequencePlayBackSetting(int roleId, FMovieSceneSequencePlaybackSettings setting)
	{
		if (!LevelSequenceActorCache.TryGetValue(roleId, out ALevelSequenceActor value) || value == null)
		{
			Log.Instance.Error((ELogModule)91, (ELogAuthor)59, "UiBehaviorGachaSequence 未找到SequenceActor", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		else
		{
			value.PlaybackSettings = setting;
		}
	}

	public void ReleaseLevelSequenceActor(int roleId)
	{
		LevelSequenceActorCache.TryGetValue(roleId, out ALevelSequenceActor value);
		if (value != null)
		{
			ULevelSequence sequence = value.GetSequence();
			if (sequence != null)
			{
				UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(sequence, false, true);
			}
			UKuroActorManager.DestroyActor((AActor)(object)value);
			LevelSequenceActorCache.Remove(roleId);
			if (MeshStreamTaskMap.ContainsKey(roleId))
			{
				MeshStreamController.Instance.RemoveMeshStreamTask(DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)MeshStreamTaskMap, roleId).Value);
				MeshStreamTaskMap.Remove(roleId);
			}
		}
	}

	public void OnDestroy()
	{
		StopCurrentSequence();
		UpdateInteractBp?.EndGachaScene();
		foreach (ALevelSequenceActor value in LevelSequenceActorCache.Values)
		{
			if (value != null)
			{
				ULevelSequence sequence = value.GetSequence();
				if (sequence != null)
				{
					UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(sequence, false, true);
				}
				UKuroActorManager.DestroyActor((AActor)(object)value);
			}
		}
		LevelSequenceActorCache.Clear();
		foreach (int value2 in MeshStreamTaskMap.Values)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(value2);
		}
		MeshStreamTaskMap.Clear();
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("PlaySequence");
		UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
		if (NeedProcessSkyBlending)
		{
			UKuroSequencePerformanceManager.SimpleExecuteCommand("r.SkyBlending.AllowSettingLerpPerFrame 0");
		}
		if (Info.Instance.IsMacPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion 1", (APlayerController)null);
		}
		if (Info.Instance.IsLowMemoryDevice && OriginDepthOfFieldQuality != 0)
		{
			UKuroSequencePerformanceManager.SimpleExecuteCommand($"r.DepthOfFieldQuality {OriginDepthOfFieldQuality}");
		}
		MenuController.Instance.OpenAllFilter();
	}
}
