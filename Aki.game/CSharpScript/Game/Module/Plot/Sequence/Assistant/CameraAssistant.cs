using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.GamePlay.StreamingSource;
using AkiClient.Game.Aki.Sequence.Seq_BP.SeqStreamingSource;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.UiCamera;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class CameraAssistant : SeqBaseAssistant
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAllStopPromise_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CameraAssistant _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraAssistant cameraAssistant = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (cameraAssistant.Model.IsViewTargetControl)
				{
					if (cameraAssistant.DynamicStreamingSourceProxy != null && MovementLockController.Instance.LockMode == EMovementLockMode.StreamingSource)
					{
						cameraAssistant.ExitStreamingSourceBudgetMode();
						UniTask val2 = GameModeController.Instance.ResetStreamingSourceAttachment();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAllStopPromise_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_0099;
					}
					goto IL_00a0;
				}
				result = true;
				goto end_IL_000e;
				IL_00a0:
				result = true;
				goto end_IL_000e;
				IL_0099:
				val.GetResult();
				goto IL_00a0;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchToDynamicStreamingSource_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BP_KuroStreamingSourceProxy_Seq_C proxy;

		public CameraAssistant _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraAssistant cameraAssistant = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = GameModeController.Instance.SwitchStreamingSource((AActor)(object)proxy, waitForStreaming: false, bLockMovementDuringStreaming: false, EMovementLockMode.StreamingSource).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchToDynamicStreamingSource_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() && cameraAssistant.DynamicStreamingSourceProxy == proxy)
				{
					cameraAssistant.StreamingSourceBudgetToken = GameBudgetController.Instance.EnterMode((EGameBudgetMode)3);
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

	private bool ControllingView;

	private BP_StreamingSourceActor_C? PreLoadActor;

	private BP_StreamingSourceActor_C? CameraLoadActor;

	private readonly Dictionary<string, UMatineeCameraShake> CameraShake = new Dictionary<string, UMatineeCameraShake>();

	private readonly List<UMatineeCameraShake> DirectCameraShakes = new List<UMatineeCameraShake>();

	private readonly Vector FightCameraAnchorLocation = Vector.Create();

	private BP_KuroStreamingSourceProxy_Seq_C? DynamicStreamingSourceProxy;

	private GameBudgetModeToken StreamingSourceBudgetToken;

	private ALevelSequenceActor? RegisteredLevelSequenceActor;

	private readonly FightCameraDitherSuppressor DitherSuppressor = new FightCameraDitherSuppressor();

	private readonly PlotBlendOutUiHider BlendOutUiHider = new PlotBlendOutUiHider();

	public override void PreAllPlay(Action<bool>? callback = null)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		BlendOutUiHider.Release();
		UpdateFollowSequencePlayerCameraAnchor();
		if (!Model.IsViewTargetControl)
		{
			return;
		}
		float 相机过渡时间 = Model.SequenceData.相机过渡时间;
		BP_CineCamera_C cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
		UCineCameraComponent cineCameraComponent = ((ACineCameraActor)cineCamera).GetCineCameraComponent();
		if (相机过渡时间 > 0f)
		{
			if (Model.SequenceData.约束宽高比)
			{
				if (!((UCameraComponent)cineCameraComponent).bConstrainAspectRatio)
				{
					int num = 0;
					int num2 = 0;
					((APlayerController)Global.CharacterController).GetViewportSize(ref num, ref num2);
					float num3 = (float)num / (float)num2;
					((UCameraComponent)cineCameraComponent).bConstrainAspectRatio = true;
					cineCameraComponent.Filmback.SensorWidth = cineCameraComponent.Filmback.SensorHeight * num3;
				}
			}
			else if (((UCameraComponent)cineCameraComponent).bConstrainAspectRatio)
			{
				PlotController.Instance.ManualAdaptAspectRatio((int)(相机过渡时间 * 1000f));
			}
		}
		float cameraBlendInTime = Model.SequenceData.CameraBlendInTime;
		SequenceCameraPlayerComponent component = ((Entity)CameraController.Instance.MainModel.SequenceCamera).GetComponent<SequenceCameraPlayerComponent>();
		if (component != null && component.GetIsInCinematic() && component != null && component.GetIfNeedWaitInPlot())
		{
			component.StopSequence();
		}
		bool 使用UI黑边 = Model.SequenceData.使用UI黑边;
		bool flag = GameSettingsManager.Instance.GetCurrentValue(EFunction.FlowAdaptation) > 0;
		if ((使用UI黑边 && cameraBlendInTime > 0f) & flag)
		{
			Model.EnablingUiBlend = true;
			((UCameraComponent)cineCameraComponent).bConstrainAspectRatio = false;
			EnterMovieModeParams param = new EnterMovieModeParams
			{
				BlendTime = cameraBlendInTime
			};
			MovieModeController.Instance.EnterMovieMode(param, (bool success) =>
			{
				if (!success)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "进入UI黑边失败", default(ReadOnlySpan<(string, object)>));
					Model.EnablingUiBlend = false;
				}
			});
		}
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Sequence, cameraBlendInTime, (EViewTargetBlendFunction)0);
		ControllingView = true;
		if (Model.SequenceData.IsEnableDynamicStreamingSource)
		{
			DynamicStreamingSourceProxy = ActorSystem.Instance.Spawn<BP_KuroStreamingSourceProxy_Seq_C>(BP_KuroStreamingSourceProxy_Seq_C.StaticClass(), new FTransformDouble(), (AActor)null);
			UniTaskExtensions.Forget(SwitchToDynamicStreamingSource(DynamicStreamingSourceProxy));
		}
		if (PlotModel.Instance.PlotConfig.IsPreStreaming)
		{
			if (PreLoadActor == null)
			{
				PreLoadActor = ActorSystem.Instance.Spawn<BP_StreamingSourceActor_C>(BP_StreamingSourceActor_C.StaticClass(), new FTransformDouble(), (AActor)null);
			}
			if (CameraLoadActor == null)
			{
				CameraLoadActor = ActorSystem.Instance.Spawn<BP_StreamingSourceActor_C>(BP_StreamingSourceActor_C.StaticClass(), new FTransformDouble(), (AActor)null);
				cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
				((AActor)CameraLoadActor).K2_AttachToActor((AActor)(object)cineCamera, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
			}
		}
	}

	public override void PreEachPlay()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		if (!Model.IsViewTargetControl)
		{
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		BP_CineCamera_C cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
		FTransformDouble val2 = ((Model.SubSeqIndex != 0) ? ((AActor)cineCamera).D_GetTransform() : CameraModel.Instance.MainModel.CameraTransform.Value);
		ALevelSequenceActor curLevelSeqActor = Model.CurLevelSeqActor;
		CameraModel.Instance.MainModel.SequenceCamera.RegisterLevelSequenceActor(curLevelSeqActor);
		RegisteredLevelSequenceActor = curLevelSeqActor;
		if (Model.SequenceData.相机过渡时间 <= 0f || Model.SubSeqIndex != 0)
		{
			cineCamera.ResetSeqCineCamSetting();
		}
		val.Add((AActor)(object)cineCamera);
		curLevelSeqActor.SetBindingByTag(SequenceDefine.CAMERA_TAG, ref val, false, true);
		if (Model.SequenceData.混入到相机首帧 && Model.SubSeqIndex == 0)
		{
			Transform val3 = Transform.Create();
			FTransform val4 = val3.ToUeTransformOld();
			ULevelSequence sequence = Model.CurLevelSeqActor.GetSequence();
			if (!UKuroSequenceRuntimeFunctionLibrary.GetFrameTransformByTag((UMovieSceneSequence)(object)sequence, SequenceDefine.CAMERA_TAG, UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)sequence), ref val4))
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "未能获取到Sequence起始帧的相机Transform，无法启用起始帧过渡", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				val3.FromUeTransform(ref val4);
				val2 = val3.ToUeTransform();
				if (Model.RelativeTransform != null)
				{
					Transform val5 = Transform.Create();
					val3.ComposeTransforms(Model.RelativeTransform, val5);
					val2 = val5.ToUeTransform();
				}
			}
		}
		ActorExtensions.D_K2_SetActorTransform((AActor)(object)cineCamera, ref val2, false, (FHitResult)null, true);
		BP_KuroStreamingSourceProxy_Seq_C? dynamicStreamingSourceProxy = DynamicStreamingSourceProxy;
		if (dynamicStreamingSourceProxy != null && ((UnrealObject)dynamicStreamingSourceProxy).IsValid())
		{
			TArray<AActor> val6 = new TArray<AActor>();
			val6.Empty(true);
			val6.Add((AActor)(object)DynamicStreamingSourceProxy);
			Model.CurLevelSeqActor.SetBindingByTag(SequenceDefine.SeqStreamingSourceProxy_TAG, ref val6, false, true);
		}
	}

	public override void EachStop()
	{
		if (RegisteredLevelSequenceActor != null)
		{
			CameraModel.Instance?.MainModel.SequenceCamera?.UnregisterLevelSequenceActor(RegisteredLevelSequenceActor);
			RegisteredLevelSequenceActor = null;
		}
	}

	public override void AllStop(Action<bool>? callback = null)
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		EachStop();
		if (!Model.IsViewTargetControl || (Model.IsSeamless && FlowController.Instance.CollectSeamlessFinalize(ESeamlessFinalizeFlag.ExitMovieMode)))
		{
			return;
		}
		if (Model.Config.KeepCamera == true)
		{
			ControllingView = false;
			if (Model.EnablingUiBlend)
			{
				ExitMovieModeParams param = new ExitMovieModeParams
				{
					BlendTime = 0f
				};
				MovieModeController.Instance.ExitMovieMode(param);
				Model.EnablingUiBlend = false;
			}
			CameraModelInstance mainModel = CameraModel.Instance.MainModel;
			mainModel.SaveSeqCamera();
			SeqCameraThings savedSeqCameraThings = mainModel.GetSavedSeqCameraThings();
			if (savedSeqCameraThings == null)
			{
				Log.Instance.Error((ELogModule)28, (ELogAuthor)59, "读取Sequence相机信息时，信息不存在", default(ReadOnlySpan<(string, object)>));
			}
			CSharpScript.Game.Module.UiCamera.UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
			orCreateCamera.SetWorldLocation(savedSeqCameraThings.CameraLocation);
			orCreateCamera.SetWorldRotation(savedSeqCameraThings.CameraRotation);
			UiCameraDisplayComponent? uiCameraComponent = orCreateCamera.GetUiCameraComponent<UiCameraDisplayComponent>();
			uiCameraComponent.SetCameraAperture(savedSeqCameraThings.CurrentAperture);
			uiCameraComponent.SetCameraFocalDistance(savedSeqCameraThings.FocusSettings.ManualFocusDistance);
			uiCameraComponent.SetCameraFieldOfView(savedSeqCameraThings.FieldOfView);
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
			orCreateCamera.Enter(0f, (EViewTargetBlendFunction)0);
			return;
		}
		BP_CineCamera_C cineCamera = CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
		((ACineCameraActor)cineCamera).LookatTrackingSettings.bEnableLookAtTracking = false;
		if (Model.Config.ResetCamera == true)
		{
			CameraBlueprintFunctionLibrary.ResetFightCameraPitchAndArmLength();
		}
		else
		{
			FRotator rotation = ((AActor)CameraController.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera).K2_GetActorRotation();
			rotation.Roll = 0f;
			CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(rotation);
		}
		float cameraBlendOutTime = Model.SequenceData.CameraBlendOutTime;
		ControllingView = false;
		if (cameraBlendOutTime == 0f)
		{
			SequenceController.Instance.DisableMotionBlurAwhile();
		}
		else
		{
			DitherSuppressor.Begin(cameraBlendOutTime);
			if (!Model.EnablingUiBlend)
			{
				BlendOutUiHider.Begin(cameraBlendOutTime, ((ACineCameraActor)cineCamera).GetCineCameraComponent());
			}
		}
		if (Model.EnablingUiBlend)
		{
			ExitMovieModeParams param2 = new ExitMovieModeParams
			{
				BlendTime = cameraBlendOutTime
			};
			MovieModeController.Instance.ExitMovieMode(param2);
			Model.EnablingUiBlend = false;
		}
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, cameraBlendOutTime, (EViewTargetBlendFunction)0);
	}

	[AsyncStateMachine(typeof(_003CAllStopPromise_003Ed__13))]
	public override UniTask<bool> AllStopPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAllStopPromise_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAllStopPromise_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void End()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		ClearFightCameraAnchorOverride();
		ClearAllCameraShakes();
		if (!Model.IsViewTargetControl)
		{
			return;
		}
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitCameraGuideAtOnce();
		if (PreLoadActor != null)
		{
			UWorldPartitionStreamingSourceComponent? worldPartitionStreamingSource = PreLoadActor.WorldPartitionStreamingSource;
			if (worldPartitionStreamingSource != null)
			{
				worldPartitionStreamingSource.DisableStreamingSource();
			}
		}
		if (CameraLoadActor != null)
		{
			UWorldPartitionStreamingSourceComponent? worldPartitionStreamingSource2 = CameraLoadActor.WorldPartitionStreamingSource;
			if (worldPartitionStreamingSource2 != null)
			{
				worldPartitionStreamingSource2.DisableStreamingSource();
			}
		}
		if (DynamicStreamingSourceProxy != null)
		{
			GameModeModel.Instance?.DetachStreamingSourceFromActor();
			ActorSystem.Instance.Put("CameraAssistant.DestroySeqDynamicStreamingSourceProxy", (AActor)(object)DynamicStreamingSourceProxy, (TClearFunction)null);
			GameModeModel.Instance.AttachStreamingSourcesToActor(RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined());
			ExitStreamingSourceBudgetMode();
			DynamicStreamingSourceProxy = null;
			MovementLockController.Instance.Unlock();
		}
		((ACineCameraActor)CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera).LookatTrackingSettings.bEnableLookAtTracking = false;
		if (ControllingView && !FlowController.Instance.CollectSeamlessFinalize(ESeamlessFinalizeFlag.ExitSequenceCamera))
		{
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
		}
		if (Model.EnablingUiBlend && !FlowController.Instance.CollectSeamlessFinalize(ESeamlessFinalizeFlag.ExitMovieMode))
		{
			ExitMovieModeParams param = new ExitMovieModeParams
			{
				BlendTime = 0f
			};
			MovieModeController.Instance.ExitMovieMode(param);
			Model.EnablingUiBlend = false;
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchToDynamicStreamingSource_003Ed__15))]
	private UniTask SwitchToDynamicStreamingSource(BP_KuroStreamingSourceProxy_Seq_C proxy)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchToDynamicStreamingSource_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.proxy = proxy;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchToDynamicStreamingSource_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExitStreamingSourceBudgetMode()
	{
		GameBudgetController.Instance.ExitMode(StreamingSourceBudgetToken);
		StreamingSourceBudgetToken = default;
	}

	public void UpdateFollowSequencePlayerCameraAnchor()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (Model.State == ESequenceState.Playing)
		{
			SequencePlayOptions? playOptions = Model.PlayOptions;
			if (playOptions != null && playOptions.FollowSequencePlayer)
			{
				obj = Model.SeqMainCharacter;
				goto IL_0035;
			}
		}
		obj = null;
		goto IL_0035;
		IL_0035:
		AActor val = (AActor)obj;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			ClearFightCameraAnchorOverride();
			return;
		}
		FVectorDouble val2 = val.D_K2_GetActorLocation();
		if (val2.X == Model.HidePos.X && val2.Y == Model.HidePos.Y && val2.Z == Model.HidePos.Z)
		{
			ClearFightCameraAnchorOverride();
			return;
		}
		FightCameraAnchorLocation.FromUeVector(ref val2);
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.SetOverrideLocation(FightCameraAnchorLocation);
	}

	private static void ClearFightCameraAnchorOverride()
	{
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.ClearOverrideLocation();
	}

	public void CalcPreloadLocation()
	{
	}

	public void StartCameraShake(TSoftClassPtr<UMatineeCameraShake> cameraShakePtr)
	{
		TSoftClassPtr<UObject> val = cameraShakePtr.As<UObject>();
		if (!UKismetSystemLibrary.IsValidSoftClassReference(ref val))
		{
			return;
		}
		string path = ((FSoftObjectPtr)cameraShakePtr).ToAssetPathName();
		if (CameraShake.ContainsKey(path))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? shakeClass, string _) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			SequenceModel model = Model;
			if (model != null && model.IsPlaying && shakeClass != null)
			{
				UMatineeCameraShake val2 = Global.CharacterCameraManager.StartMatineeCameraShake(TSubclassOf<UMatineeCameraShake>.op_Implicit(shakeClass), 1f, (ECameraShakePlaySpace)0, default(FRotator), 1f);
				if (val2 != null)
				{
					CameraShake[path] = val2;
				}
			}
		}), 100, "js_undefined");
	}

	public void StopCameraShake(TSoftClassPtr<UMatineeCameraShake> cameraShakePtr)
	{
		TSoftClassPtr<UObject> val = cameraShakePtr.As<UObject>();
		if (!UKismetSystemLibrary.IsValidSoftClassReference(ref val))
		{
			foreach (KeyValuePair<string, UMatineeCameraShake> item in CameraShake)
			{
				UMatineeCameraShake value = item.Value;
				Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)value, true);
			}
			CameraShake.Clear();
		}
		else
		{
			string key = ((FSoftObjectPtr)cameraShakePtr).ToAssetPathName();
			if (CameraShake.TryGetValue(key, out UMatineeCameraShake value2))
			{
				Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)value2, true);
				CameraShake.Remove(key);
			}
		}
	}

	public void PlayCameraShake(TSubclassOf<UMatineeCameraShake> shakeClass, float scale = 1f)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!shakeClass.IsValid())
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "直接播放相机震动失败: 震屏配置无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DirectCameraShakes.RemoveAll((UMatineeCameraShake shake) => !((UnrealObject)shake).IsValid() || shake.OscillatorTimeRemaining <= 0f);
		UMatineeCameraShake val = Global.CharacterCameraManager.StartMatineeCameraShake(shakeClass, scale, (ECameraShakePlaySpace)0, default(FRotator), 1f);
		if (val != null)
		{
			DirectCameraShakes.Add(val);
		}
	}

	private void ClearAllCameraShakes()
	{
		if (CameraShake.Count == 0 && DirectCameraShakes.Count == 0)
		{
			return;
		}
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if (characterCameraManager == null)
		{
			CameraShake.Clear();
			DirectCameraShakes.Clear();
			return;
		}
		foreach (KeyValuePair<string, UMatineeCameraShake> item in CameraShake)
		{
			characterCameraManager.StopCameraShake((UCameraShakeBase)(object)item.Value, true);
		}
		CameraShake.Clear();
		if (DirectCameraShakes.Count == 0)
		{
			return;
		}
		foreach (UMatineeCameraShake directCameraShake in DirectCameraShakes)
		{
			if (((UnrealObject)directCameraShake).IsValid())
			{
				characterCameraManager.StopCameraShake((UCameraShakeBase)(object)directCameraShake, true);
			}
		}
		DirectCameraShakes.Clear();
	}
}
