using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsSequencePresentationService
{
	public const float SEQUENCE_TIMEOUT_SECONDS = 5f;

	private const float SEQUENCE_DISTANCE_FROM_MACHINE_CM = 0f;

	private const int MILLISECONDS_PER_SECOND = 1000;

	[StaticVariableRuleIgnore]
	private static readonly FName DART_TAG = new FName("Dart");

	[StaticVariableRuleIgnore]
	private static readonly FName DART_MALE_TAG = new FName("DartMale");

	[StaticVariableRuleIgnore]
	private static readonly FName DART_FEMALE_TAG = new FName("DartFemale");

	private readonly DartsBoardCameraController BoardCamera;

	private readonly DartsBoardLayoutRuntimeConfig BoardLayoutConfig;

	private readonly TArray<AActor> BindingActors = new TArray<AActor>();

	private DartsPresentationTask? ActiveTask;

	private ULevelSequence? ActiveSequence;

	private SimpleLevelSequenceActor? ActiveSequencePlayer;

	private AStaticMeshActor? ActiveDartActor;

	private AActor? ActivePlayerActor;

	private DartsCancellationToken? ActiveToken;

	private TimerHandle? TimeoutHandle;

	private Action? TokenCancelledCallback;

	private Action? SequenceFinishedCallback;

	private Action? SequenceStoppedCallback;

	private int Generation;

	private bool RestorePlayerGenderTags;

	private bool RestoreOpponentHologramTag;

	private bool RestoreGameplayUi;

	public DartsSequencePresentationService(DartsBoardCameraController boardCamera, DartsBoardLayoutRuntimeConfig boardLayoutConfig)
	{
		BoardCamera = boardCamera;
		BoardLayoutConfig = boardLayoutConfig;
	}

	public DartsPresentationTask Play(in DartsSequencePlayRequest request, DartsCancellationToken token)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		Cancel();
		ULevelSequence? sequence = request.Sequence;
		if (sequence == null || !((UnrealObject)sequence).IsValid())
		{
			return CompleteImmediately(EDartsPresentationCompletionReason.ResourceMissing);
		}
		if (token.IsCancelled)
		{
			return CompleteImmediately(EDartsPresentationCompletionReason.Cancelled);
		}
		DartsPresentationTask task = new DartsPresentationTask();
		ActiveTask = task;
		int generation = Generation;
		ActiveToken = token;
		TokenCancelledCallback = () =>
		{
			Complete(task, generation, EDartsPresentationCompletionReason.Cancelled);
		};
		token.AddListener(TokenCancelledCallback);
		if (!IsCurrent(task, generation))
		{
			return task;
		}
		TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Complete(task, generation, EDartsPresentationCompletionReason.Timeout);
		}), 5000f, (Stat)null, (string)null, true, 1f);
		try
		{
			Start(in request, task, generation);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Failed to start sequence", ex, default(ReadOnlySpan<(string, object)>));
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
		}
		return task;
	}

	public void Cancel()
	{
		Generation++;
		DartsPresentationTask? activeTask = ActiveTask;
		ActiveTask = null;
		Release();
		activeTask?.Cancel();
	}

	private void Start(in DartsSequencePlayRequest request, DartsPresentationTask task, int generation)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		ULevelSequence sequence = request.Sequence;
		if (sequence == null || !((UnrealObject)sequence).IsValid() || !IsCurrent(task, generation))
		{
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
			return;
		}
		ActiveSequence = sequence;
		RestorePlayerGenderTags = request.ApplyPlayerGender;
		RestoreOpponentHologramTag = request.ApplyOpponentHologram;
		ApplyTags(sequence, request.ApplyPlayerGender, request.ApplyOpponentHologram, request.UseOpponentHologram);
		if (!ValidateCameraBinding(sequence))
		{
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
			return;
		}
		SimpleLevelSequenceActor simpleLevelSequenceActor = new SimpleLevelSequenceActor(sequence);
		if (!simpleLevelSequenceActor.IsDirectorValid())
		{
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
			return;
		}
		ActiveSequencePlayer = simpleLevelSequenceActor;
		simpleLevelSequenceActor.UpdateSettings(false);
		if (!ApplySequenceOrigin(simpleLevelSequenceActor, sequence))
		{
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
			return;
		}
		if (request.PlayerActor != null && !BindPlayerActor(simpleLevelSequenceActor, sequence, request.PlayerActor))
		{
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
			return;
		}
		if (request.DartMesh != null && !BindDartActor(simpleLevelSequenceActor, sequence, request.DartMesh, ResolveDartBindingTag(request.DartBindingMode)))
		{
			Complete(task, generation, EDartsPresentationCompletionReason.ResourceMissing);
			return;
		}
		SequenceFinishedCallback = () =>
		{
			QueueComplete(task, generation, EDartsPresentationCompletionReason.Completed);
		};
		SequenceStoppedCallback = () =>
		{
			QueueComplete(task, generation, EDartsPresentationCompletionReason.Skipped);
		};
		simpleLevelSequenceActor.AddOnFinishedCallback(SequenceFinishedCallback);
		simpleLevelSequenceActor.AddOnStopCallback((bool _) =>
		{
			SequenceStoppedCallback();
		});
		DartsMainView gameplayView = GetGameplayView();
		RestoreGameplayUi = request.RestoreGameplayUiAfterPlay && (gameplayView?.IsUiActiveInHierarchy() ?? false);
		gameplayView?.SetUiActive(visibility: false);
		simpleLevelSequenceActor.PlayLoop(bReverse: false, 0, null, null, new RefCompDefine.PlayRateStruct(1f, (EKuroEasingFuncType)0, 0f, 0f));
	}

	private bool IsCurrent(DartsPresentationTask task, int generation)
	{
		if (generation == Generation)
		{
			return ActiveTask == task;
		}
		return false;
	}

	private void Complete(DartsPresentationTask task, int generation, EDartsPresentationCompletionReason reason)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (IsCurrent(task, generation))
		{
			ActiveTask = null;
			Release();
			task.TryComplete(reason);
		}
	}

	private void QueueComplete(DartsPresentationTask task, int generation, EDartsPresentationCompletionReason reason)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (IsCurrent(task, generation))
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				Complete(task, generation, reason);
			}), (Stat)null, (string)null);
		}
	}

	private void Release()
	{
		TimerHandle? timeoutHandle = TimeoutHandle;
		if (timeoutHandle != null)
		{
			timeoutHandle.Remove();
		}
		TimeoutHandle = null;
		if (ActiveToken != null && TokenCancelledCallback != null)
		{
			ActiveToken.RemoveListener(TokenCancelledCallback);
		}
		ActiveToken = null;
		TokenCancelledCallback = null;
		SimpleLevelSequenceActor activeSequencePlayer = ActiveSequencePlayer;
		ActiveSequencePlayer = null;
		if (activeSequencePlayer != null)
		{
			ALevelSequenceActor sequenceActor = activeSequencePlayer.GetSequenceActor();
			activeSequencePlayer.ClearOnFinishedCallback();
			activeSequencePlayer.ClearOnStopCallback();
			activeSequencePlayer.Clear();
			if (sequenceActor != null)
			{
				sequenceActor.ResetBindings();
			}
		}
		SequenceFinishedCallback = null;
		SequenceStoppedCallback = null;
		ReleaseDartActor();
		ReleasePlayerActor();
		if (RestoreGameplayUi)
		{
			GetGameplayView()?.SetUiActive(visibility: true);
			RestoreGameplayUi = false;
		}
		ULevelSequence activeSequence = ActiveSequence;
		ActiveSequence = null;
		if (activeSequence != null && ((UnrealObject)activeSequence).IsValid())
		{
			RestoreTags(activeSequence, RestorePlayerGenderTags, RestoreOpponentHologramTag);
		}
		RestorePlayerGenderTags = false;
		RestoreOpponentHologramTag = false;
	}

	private static void ApplyTags(ULevelSequence sequence, bool applyPlayerGender, bool applyOpponentHologram, bool useOpponentHologram)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (applyPlayerGender)
		{
			EPlayerGender ePlayerGender = PlayerInfoModel.Instance?.GetPlayerGender() ?? EPlayerGender.None;
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, SequenceDefine.MALE_TAG, ePlayerGender != EPlayerGender.Male);
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, SequenceDefine.FEMALE_TAG, ePlayerGender != EPlayerGender.Female);
		}
		if (applyOpponentHologram)
		{
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, DART_TAG, !useOpponentHologram);
		}
		MarkCompiledDataDirty((UMovieSceneSequence)(object)sequence);
	}

	private static void RestoreTags(ULevelSequence sequence, bool restorePlayerGenderTags, bool restoreOpponentHologramTag)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (restorePlayerGenderTags)
		{
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, SequenceDefine.MALE_TAG, false);
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, SequenceDefine.FEMALE_TAG, false);
		}
		if (restoreOpponentHologramTag)
		{
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)sequence, DART_TAG, false);
		}
		MarkCompiledDataDirty((UMovieSceneSequence)(object)sequence);
	}

	private static void MarkCompiledDataDirty(UMovieSceneSequence sequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		sequence.SequenceFlags = (EMovieSceneSequenceFlags)(sequence.SequenceFlags | 1);
		((UMovieSceneSignedObject)sequence).Signature = FGuid.NewGuid();
	}

	private static bool ValidateCameraBinding(ULevelSequence sequence)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((UMovieSceneSequence)sequence).HasBindingTag(SimpleLevelSequenceActorConstants.CAMERA_TAG, true))
		{
			return true;
		}
		Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Sequence uses legacy camera tag; add SequenceCamera binding tag", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private bool ApplySequenceOrigin(SimpleLevelSequenceActor sequencePlayer, ULevelSequence sequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = new FVectorDouble();
		sequence.D_GetCenterOffset(ref val);
		DartsValueResult<DartsBoardFrame> boardFrame = BoardCamera.GetBoardFrame(BoardLayoutConfig);
		if (!boardFrame.Success || boardFrame.Value == null)
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Failed to resolve board frame for sequence origin", new ReadOnlySpan<(string, object)>(("message", (object)boardFrame.Message)));
			return false;
		}
		FTransform transformOrigin = DartsSequenceOriginResolver.ResolveTransform(boardFrame.Value, val.ToVector(), 0f);
		ALevelSequenceActor sequenceActor = sequencePlayer.GetSequenceActor();
		UObject obj = ((sequenceActor != null) ? sequenceActor.DefaultInstanceData : null);
		UDefaultLevelSequenceInstanceData val2 = (UDefaultLevelSequenceInstanceData)(object)((obj is UDefaultLevelSequenceInstanceData) ? obj : null);
		if (val2 == null)
		{
			return false;
		}
		sequenceActor.bOverrideInstanceData = true;
		val2.TransformOriginActor = null;
		val2.TransformOrigin = transformOrigin;
		val2.ApplyWorldOrigin = true;
		return true;
	}

	private bool BindDartActor(SimpleLevelSequenceActor sequencePlayer, ULevelSequence sequence, UStaticMesh dartMesh, FName dartBindingTag)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor sequenceActor = sequencePlayer.GetSequenceActor();
		if (sequenceActor == null || !((UnrealObject)sequenceActor).IsValid() || !((UMovieSceneSequence)sequence).HasBindingTag(dartBindingTag, true))
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Sequence is missing dart binding tag", new ReadOnlySpan<(string, object)>(("tag", (object)dartBindingTag)));
			return false;
		}
		AStaticMeshActor val = ActorSystem.Instance.Spawn<AStaticMeshActor>(AStaticMeshActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null);
		UStaticMeshComponent val2 = ((val != null) ? val.StaticMeshComponent : null);
		if (val == null || !((UnrealObject)val).IsValid() || val2 == null || !((UnrealObject)val2).IsValid())
		{
			if (val != null && ((UnrealObject)val).IsValid())
			{
				ActorSystem.Instance.Put("DartsSequencePresentationService.BindDartActorFailed", (AActor)(object)val, (TClearFunction)null);
			}
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Failed to create sequence dart actor", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		((AActor)val).SetActorHiddenInGame(true);
		((USceneComponent)val2).SetMobility((EComponentMobility)2);
		((UPrimitiveComponent)val2).SetCollisionEnabled((ECollisionEnabled)0);
		((UPrimitiveComponent)val2).SetSimulatePhysics(false);
		val2.SetStaticMesh(dartMesh);
		((USceneComponent)val2).SetVisibility(true, true);
		((AActor)val).SetActorHiddenInGame(false);
		BindingActors.Empty(true);
		BindingActors.Add((AActor)(object)val);
		ActiveDartActor = val;
		sequenceActor.SetBindingByTag(dartBindingTag, ref BindingActors, false, true);
		BindingActors.Empty(true);
		TArray<UObject> bindingByTag = sequenceActor.GetBindingByTag(dartBindingTag, true);
		bool flag = false;
		for (int i = 0; i < bindingByTag.Num(); i++)
		{
			if ((object)bindingByTag.Get(i) == val)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Dart binding result does not contain runtime actor", new ReadOnlySpan<(string, object)>(("bindingCount", (object)bindingByTag.Num())));
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("actor", ((UnrealUObject)val).GetName());
		buffer[1] = ("mesh", ((UnrealUObject)dartMesh).GetName());
		buffer[2] = ("tag", dartBindingTag);
		buffer[3] = ("bindingCount", bindingByTag.Num());
		instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Bound runtime dart actor to sequence", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private bool BindPlayerActor(SimpleLevelSequenceActor sequencePlayer, ULevelSequence sequence, AActor playerActor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor sequenceActor = sequencePlayer.GetSequenceActor();
		if (sequenceActor == null || !((UnrealObject)sequenceActor).IsValid() || !((UnrealObject)playerActor).IsValid())
		{
			return false;
		}
		FName val = ResolvePlayerGenderTag();
		if (!((UMovieSceneSequence)sequence).HasBindingTag(val, true))
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Sequence is missing player gender binding tag", new ReadOnlySpan<(string, object)>(("genderTag", (object)val)));
			return false;
		}
		BindingActors.Empty(true);
		BindingActors.Add(playerActor);
		sequenceActor.SetBindingByTag(val, ref BindingActors, false, true);
		BindingActors.Empty(true);
		ResetPlayerSequenceAnimation(playerActor);
		RemoveInactivePlayerBindings(sequenceActor);
		TArray<UObject> bindingByTag = sequenceActor.GetBindingByTag(val, true);
		for (int i = 0; i < bindingByTag.Num(); i++)
		{
			if ((object)bindingByTag.Get(i) == playerActor)
			{
				ActivePlayerActor = playerActor;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("actor", ((UnrealUObject)playerActor).GetName());
				buffer[1] = ("genderTag", val);
				buffer[2] = ("bindingCount", bindingByTag.Num());
				instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Bound runtime player actor to sequence", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("genderTag", val);
		buffer2[1] = ("bindingCount", bindingByTag.Num());
		instance2.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Player binding result does not contain runtime actor", (ReadOnlySpan<(string, object)>)buffer2);
		return false;
	}

	private static void ResetPlayerSequenceAnimation(AActor playerActor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = playerActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		UActorComponent obj = ((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
		UAnimInstance val = ((obj != null) ? ((USkeletalMeshComponent)obj).GetLinkedAnimGraphInstanceByTag(SequenceDefine.ABP_Base_Name) : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Failed to reset player sequence animation: linked ABP is unavailable", new ReadOnlySpan<(string, object)>(("actor", (object)((UnrealUObject)playerActor).GetName())));
			return;
		}
		val.Montage_MuteAllMontage();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("actor", ((UnrealUObject)playerActor).GetName());
		buffer[1] = ("linkTag", SequenceDefine.ABP_Base_Name);
		instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsSequencePresentationService] Reset player sequence animation through linked ABP", (ReadOnlySpan<(string, object)>)buffer);
	}

	private static void RemoveInactivePlayerBindings(ALevelSequenceActor sequenceActor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		FName val = ResolveInactivePlayerGenderTag();
		TArray<UObject> bindingByTag = sequenceActor.GetBindingByTag(val, true);
		for (int i = 0; i < bindingByTag.Num(); i++)
		{
			UObject val2 = bindingByTag.Get(i);
			AActor val3 = (AActor)(object)((val2 is AActor) ? val2 : null);
			if (val3 == null)
			{
				continue;
			}
			ULevelSequencePlayer sequencePlayer = sequenceActor.SequencePlayer;
			TArray<FMovieSceneObjectBindingID> val4 = ((sequencePlayer != null) ? ((UMovieSceneSequencePlayer)sequencePlayer).GetObjectBindings((UObject)(object)val3) : null);
			if (val4 == null)
			{
				continue;
			}
			for (int j = 0; j < val4.Num(); j++)
			{
				FMovieSceneObjectBindingID val5 = val4.Get(j);
				if ((UnrealScriptStructProxy)(object)val5 != (UnrealScriptStructProxy)null)
				{
					sequenceActor.RemoveBinding(val5, val3);
				}
			}
		}
	}

	private static FName ResolveDartBindingTag(EDartsSequenceDartBindingMode mode)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (mode != EDartsSequenceDartBindingMode.PlayerGender)
		{
			return DART_TAG;
		}
		if ((PlayerInfoModel.Instance?.GetPlayerGender() ?? EPlayerGender.None) != EPlayerGender.Female)
		{
			return DART_MALE_TAG;
		}
		return DART_FEMALE_TAG;
	}

	private static FName ResolvePlayerGenderTag()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		if (instance == null || instance.GetPlayerGender() != EPlayerGender.Female)
		{
			return SequenceDefine.MALE_TAG;
		}
		return SequenceDefine.FEMALE_TAG;
	}

	private static FName ResolveInactivePlayerGenderTag()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		if (instance == null || instance.GetPlayerGender() != EPlayerGender.Female)
		{
			return SequenceDefine.FEMALE_TAG;
		}
		return SequenceDefine.MALE_TAG;
	}

	private void ReleaseDartActor()
	{
		BindingActors.Empty(true);
		AStaticMeshActor activeDartActor = ActiveDartActor;
		ActiveDartActor = null;
		if (activeDartActor != null && ((UnrealObject)activeDartActor).IsValid())
		{
			((AActor)activeDartActor).SetActorHiddenInGame(true);
			ActorSystem.Instance.Put("DartsSequencePresentationService.ReleaseDartActor", (AActor)(object)activeDartActor, (TClearFunction)null);
		}
	}

	private void ReleasePlayerActor()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		BindingActors.Empty(true);
		AActor activePlayerActor = ActivePlayerActor;
		ActivePlayerActor = null;
		if (activePlayerActor != null && ((UnrealObject)activePlayerActor).IsValid())
		{
			FHitResult val = new FHitResult();
			activePlayerActor.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val, true);
		}
	}

	private static DartsPresentationTask CompleteImmediately(EDartsPresentationCompletionReason reason)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(reason);
		return dartsPresentationTask;
	}

	private static DartsMainView? GetGameplayView()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.DartsMainView) as DartsMainView;
	}

	static DartsSequencePresentationService()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
