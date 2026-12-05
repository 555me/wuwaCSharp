using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseSeqCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Render;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PersonalUtil
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public ULevelSequence levelSequence;

		public CustomPromise<bool> loadPromise;

		public UniTaskCompletionSource promise;

		internal void _003CPreloadRoleSequence_003Eb__0(ULevelSequence? sequence, string _)
		{
			UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(sequence, true, true);
			levelSequence = sequence;
			loadPromise.SetResult(true);
		}

		internal void _003CPreloadRoleSequence_003Eb__1()
		{
			promise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadRoleSequence_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<int, ALevelSequenceActor?> sequenceActorMap;

		public int roleId;

		private _003C_003Ec__DisplayClass0_0 _003C_003E8__1;

		public Dictionary<int, int> meshStreamTaskIdMap;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Expected Obj, but got Unknown
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Expected Obj, but got Unknown
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Expected Obj, but got Unknown
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c0;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass0_0();
				if (!sequenceActorMap.ContainsKey(roleId))
				{
					Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(roleId);
					if (gachaTextureInfo.HasValue)
					{
						GachaConfig instance = GachaConfig.Instance;
						GachaTextureInfo value = gachaTextureInfo.Value;
						if (instance.GetGachaSequenceConfigById(value.ShowSequence).HasValue)
						{
							_003C_003E8__1.loadPromise = new CustomPromise<bool>();
							_003C_003E8__1.levelSequence = null;
							string gachaSequencePath = GachaModel.Instance.GetGachaSequencePath(roleId);
							ResourceSystem.Instance.LoadAsync<ULevelSequence>(gachaSequencePath, (Action<ULevelSequence, string>)((ULevelSequence? sequence, string _) =>
							{
								UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(sequence, true, true);
								_003C_003E8__1.levelSequence = sequence;
								_003C_003E8__1.loadPromise.SetResult(true);
							}), 102, "Ui.GachaUi");
							val = _003C_003E8__1.loadPromise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadRoleSequence_003Ed__0>(ref val, ref this);
								return;
							}
							goto IL_0135;
						}
					}
				}
				goto end_IL_0007;
				IL_03c0:
				val2.GetResult();
				goto end_IL_0007;
				IL_0135:
				val.GetResult();
				ALevelSequenceActor val3 = (ALevelSequenceActor)ActorSystem.Instance.Spawn(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null);
				val3.SetSequence(_003C_003E8__1.levelSequence);
				UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)_003C_003E8__1.levelSequence, true);
				sequenceActorMap[roleId] = val3;
				FMovieSceneSequencePlaybackSettings val4 = new FMovieSceneSequencePlaybackSettings();
				val4.bRestoreState = true;
				val4.bPauseAtEnd = true;
				val3.PlaybackSettings = val4;
				TArray<USkeletalMesh> val5 = new TArray<USkeletalMesh>();
				_003C_003E8__1.promise = new UniTaskCompletionSource();
				FName sCENE_ROLE_TAG = GachaScanView.SCENE_ROLE_TAG;
				TArray<UObject> bindingByTagInTemplate = val3.GetBindingByTagInTemplate(sCENE_ROLE_TAG, true);
				for (int num2 = 0; num2 < bindingByTagInTemplate.Num(); num2++)
				{
					AActor val6 = (AActor)bindingByTagInTemplate.Get(num2);
					if (val6 == null)
					{
						continue;
					}
					TArray<UActorComponent> val7 = val6.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
					for (int num3 = 0; num3 < val7.Num(); num3++)
					{
						USkeletalMeshComponent val8 = (USkeletalMeshComponent)val7.Get(num3);
						((UActorComponent)val8).SetTickableWhenPaused(true);
						val5.Add(((USkinnedMeshComponent)val8).SkeletalMesh);
					}
					if (val7.Num() == 0)
					{
						ASkeletalMeshActor val9 = (ASkeletalMeshActor)(object)((val6 is ASkeletalMeshActor) ? val6 : null);
						if (val9 != null)
						{
							USkeletalMeshComponent skeletalMeshComponent = val9.SkeletalMeshComponent;
							if (skeletalMeshComponent != null)
							{
								((UActorComponent)skeletalMeshComponent).SetTickableWhenPaused(true);
								if (((USkinnedMeshComponent)skeletalMeshComponent).SkeletalMesh != null)
								{
									val5.Add(((USkinnedMeshComponent)skeletalMeshComponent).SkeletalMesh);
								}
							}
						}
					}
					if (val6 is BP_BaseRole_Seq_V2_C)
					{
						((AActor)(BP_BaseRole_Seq_V2_C)(object)val6).SetTickableWhenPaused(true);
						((FTickFunction)val6.PrimaryActorTick).bTickEvenWhenPaused = true;
					}
					if (val6 is BP_NpcCombinedMesh_C bP_NpcCombinedMesh_C)
					{
						((AActor)bP_NpcCombinedMesh_C).SetTickableWhenPaused(true);
						bP_NpcCombinedMesh_C.SetSkelTickableWhenPaused(bTickableWhenPaused: true);
						bP_NpcCombinedMesh_C.SkelTickableWhenPaused = true;
						USkeletalMeshComponent? skel_Main = bP_NpcCombinedMesh_C.Skel_Main;
						if (skel_Main != null)
						{
							((UActorComponent)skel_Main).SetTickableWhenPaused(true);
						}
						((FTickFunction)((AActor)bP_NpcCombinedMesh_C).PrimaryActorTick).bTickEvenWhenPaused = true;
					}
				}
				if (val5.Num() > 0)
				{
					MeshStreamTaskContext context = new MeshStreamTaskContext
					{
						SkeletalMeshes = val5,
						OnTaskFinish = () =>
						{
							_003C_003E8__1.promise.TrySetResult();
						}
					};
					int value2 = MeshStreamController.Instance.AddMeshStreamTask(context);
					meshStreamTaskIdMap[roleId] = value2;
					UniTask task = _003C_003E8__1.promise.Task;
					val2 = task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadRoleSequence_003Ed__0>(ref val2, ref this);
						return;
					}
					goto IL_03c0;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	[AsyncStateMachine(typeof(_003CPreloadRoleSequence_003Ed__0))]
	public static UniTask PreloadRoleSequence(int roleId, Dictionary<int, ALevelSequenceActor?> sequenceActorMap, Dictionary<int, int> meshStreamTaskIdMap)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadRoleSequence_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.roleId = roleId;
		obj.sequenceActorMap = sequenceActorMap;
		obj.meshStreamTaskIdMap = meshStreamTaskIdMap;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadRoleSequence_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void ApplyTickableWhenPausedOnRuntimeBindings(ALevelSequenceActor? sequenceActor, bool retryNextTick = true)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceActor == null || !((UnrealObject)sequenceActor).IsValid())
		{
			return;
		}
		TArray<UObject> bindingByTag = sequenceActor.GetBindingByTag(GachaScanView.SCENE_ROLE_TAG, true);
		if (bindingByTag.Num() == 0)
		{
			if (retryNextTick)
			{
				TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
				{
					ApplyTickableWhenPausedOnRuntimeBindings(sequenceActor, retryNextTick: false);
				}), (Stat)null, (string)null);
			}
			return;
		}
		for (int num = 0; num < bindingByTag.Num(); num++)
		{
			UObject val = bindingByTag.Get(num);
			AActor val2 = (AActor)(object)((val is AActor) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			val2.SetTickableWhenPaused(true);
			TArray<UActorComponent> val3 = val2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			for (int num2 = 0; num2 < val3.Num(); num2++)
			{
				UActorComponent val4 = val3.Get(num2);
				UActorComponent obj = ((val4 is USkeletalMeshComponent) ? val4 : null);
				if (obj != null)
				{
					obj.SetTickableWhenPaused(true);
				}
			}
			if (val2 is BP_NpcCombinedMesh_C bP_NpcCombinedMesh_C)
			{
				bP_NpcCombinedMesh_C.SetSkelTickableWhenPaused(bTickableWhenPaused: true);
			}
		}
	}

	public static void PlayRoleGachaSequence(IPersonalRoleSequencePlayContext context)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		AActor sceneSequenceCamera = context.SceneSequenceCamera;
		BP_UpdateInteract_C updateInteractBp = context.UpdateInteractBp;
		int roleConfigId = context.RoleConfigId;
		ALevelSequenceActor sequenceActor = context.SequenceActor;
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(roleConfigId);
		if (gachaTextureInfo.HasValue)
		{
			UKuroSequencePerformanceManager.OpenKuroPerformanceMode(sequenceActor.GetSequence());
			CameraController.Instance.SetViewTarget(sceneSequenceCamera, "RoleNewJoinView.SceneSequenceCamera", 0f, (EViewTargetBlendFunction)0);
			sequenceActor.bOverrideInstanceData = true;
			((AActor)sequenceActor).SetTickableWhenPaused(!GameModeModel.Instance.IsMulti);
			FName sCENE_CAMERA_TAG = GachaScanView.SCENE_CAMERA_TAG;
			sequenceActor.AddBindingByTag(sCENE_CAMERA_TAG, sceneSequenceCamera, false, true);
			UDefaultLevelSequenceInstanceData val = (UDefaultLevelSequenceInstanceData)sequenceActor.DefaultInstanceData;
			FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
			val.TransformOrigin = transformOrigin;
			GachaTextureInfo value = gachaTextureInfo.Value;
			if (!string.IsNullOrEmpty(value.BindPoint))
			{
				value = gachaTextureInfo.Value;
				val.TransformOriginActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(value.BindPoint).Value, (ECollectActorType)1);
			}
			else
			{
				FTransform transformOrigin2 = UKismetMathLibrary.Conv_TransformDoubleToTransform(UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("KuroUiSceneRoot").Value, (ECollectActorType)1).D_GetTransform());
				val.TransformOrigin = transformOrigin2;
			}
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(roleConfigId);
			RoleInfo value2 = roleInfoById.Value;
			updateInteractBp.UpdateGachaShowItem(roleConfigId, Convert.ToByte(value2.QualityId));
			ULevelSequencePlayer sequencePlayer = sequenceActor.SequencePlayer;
			FFrameTime time = ((UMovieSceneSequencePlayer)sequencePlayer).GetStartTime().Time;
			((UMovieSceneSequencePlayer)sequencePlayer).SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
			{
				Frame = time,
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)1
			});
			((UMovieSceneSequencePlayer)sequencePlayer).PlayTo(new FMovieSceneSequencePlaybackParams
			{
				Frame = time,
				MarkedFrame = "A",
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)0
			});
		}
	}
}
