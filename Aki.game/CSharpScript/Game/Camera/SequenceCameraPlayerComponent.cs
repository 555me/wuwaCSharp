using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.NewWorld.Character.Common.Controller;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SequenceCameraPlayerComponent : EntityComponent
{
	private const string PROFILE_KEY1 = "SequenceCameraPlayerComponent_CheckCameraLocation";

	private const string PROFILE_KEY2 = "SequenceCameraPlayerComponent_ProcessHideShelterCharacter";

	private const double RELATIVE_LENGTH = 10000.0;

	private const float MINI_FRAME_ABSTRACT_DELTA = 0.05f;

	[StaticVariableRuleIgnore]
	private static readonly Stat SequenceTransformStat = Stat.Create("SequenceTransformStat", "", "");

	private static readonly FName SequenceCamera = new FName("SequenceCamera");

	private static readonly FName RoleTag = new FName("Role");

	private CameraModelInstance? CameraModelInstanceInternal;

	private SequenceCameraDisplayComponent? DisplayComponent;

	private readonly TArray<AActor> IgnoreActors = new TArray<AActor>();

	private ULevelSequence? CameraSequence;

	private ALevelSequenceActor? CameraSequenceActor;

	private float PlayedTime;

	private float TimeLength;

	private float PlaySpeed = 1f;

	private float SequenceCameraBlendInTime = 1f;

	private float SequenceCameraBlendOutTime = 1f;

	private float BlendingOutRestTime;

	private UDefaultLevelSequenceInstanceData? LevelSequenceData;

	private UKuroAnimInstanceRole? AnimInstance;

	private Nullable OriginRootTransform;

	private Nullable OriginMeshRelativeTransform;

	private BaseMoveComponent? CharacterMoveComponent;

	private bool IsInCinematic;

	private bool IsHideHud;

	private float HideHudTime;

	private readonly TArray<AActor> BindingActors = new TArray<AActor>();

	private readonly TArray<AActor> BindingCharacterActors = new TArray<AActor>();

	private Nullable ResetAdditiveRotation;

	private bool ResetFightCameraOnStop;

	private Nullable RecoverRotation;

	private bool IsRecoverRotation;

	private TsBaseCharacter? Target;

	private TsBaseCharacter? Character;

	private TsBaseCharacter? OldCharacter;

	private UTraceSphereElement? SphereSingle;

	private UTraceSphereElement? SphereMultiply;

	private FName SocketName = FNameUtil.EMPTY;

	private FName LockSocketName = FNameUtil.EMPTY;

	private AActor? TransformOriginActor;

	private readonly Vector RelativeLocation = Vector.Create(10000.0, 10000.0, 10000.0);

	private bool ShowLog;

	private float CheckRadius;

	private bool IsEnableCollision = true;

	private bool IsSeparateSequencePlayerLogicEnabled;

	private bool NeedWaitInPlot;

	private bool IsPlayCameraSequenceEnabled = true;

	private bool IsEnableFrameAbstract;

	private float FrameAbstractDelta;

	private int FrameAbstractTime;

	private UMovieSceneTrack? CameraTransformTrack;

	private Nullable FrameAbstractRelativeCameraTransform;

	private readonly bool DebugFrameAbstract;

	private bool IsAttachToActor;

	private readonly HashSet<ESequenceCameraDitherEffectEnum> DitherEffectEnableSet = new HashSet<ESequenceCameraDitherEffectEnum>();

	private Entity? BindSkillEntity;

	private long? BindSkillId;

	private readonly Rotator MeshRotator = Rotator.Create(0f, -90f, 0f);

	private readonly Vector TmpVector = Vector.Create();

	private FTransformDouble TmpTransformDouble = new FTransformDouble();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private UTraceSphereElement? CameraSphereTrace;

	private UTraceSphereElement? CameraCheckSphereTrace;

	private bool IsHit;

	private readonly Vector HitLocation = Vector.Create();

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Rotator CameraRotation = Rotator.Create();

	private readonly Rotator CameraRotationInGravity = Rotator.Create();

	private Nullable SocketTransform;

	private readonly Vector SourceLocation = Vector.Create();

	private readonly Vector SourceForward = Vector.Create();

	private readonly Vector HorizontalVector = Vector.Create();

	private readonly Vector Up = Vector.Create();

	public bool IsDitherEffectEnabled => DitherEffectEnableSet.Count > 0;

	public CameraModelInstance? CameraModel => CameraModelInstanceInternal;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedAfterTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	public void SetPlayCameraSequenceEnabled(bool enabled)
	{
		IsPlayCameraSequenceEnabled = enabled;
	}

	public void SetSeparateSequencePlayerLogicEnabled(bool enabled)
	{
		IsSeparateSequencePlayerLogicEnabled = enabled;
	}

	public void SetPawn(APawn? pawn)
	{
		if (pawn is TsBaseCharacter character)
		{
			SetCharacter(character);
		}
	}

	public void SetCharacter(TsBaseCharacter character)
	{
		TsBaseCharacter? oldCharacter = OldCharacter;
		if (oldCharacter != null && ((UnrealObject)oldCharacter).IsValid())
		{
			OldCharacter = character;
		}
		else
		{
			Character = character;
		}
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstanceInternal = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		return ((EntityComponent)this).OnCreate(args);
	}

	public bool PlayCameraSequence(SSequenceCamera_Settings settings, bool resetFightCamera, FRotator additiveRotation, TsBaseCharacter target, FName socketName, FName lockSocketName, FVector relativeLocation, float radius, bool isShowLine, bool ignoreCharacterCollision = false, bool disableMovementInput = true, bool disableLookAtInput = true, bool disableMotionBlur = false, bool isIgnoreInitialSphereDetect = false, SSequenceCamera_SpecificConfig? specificConfig = null, int? skillEntityId = null, long? skillId = null)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPlayCameraSequenceEnabled)
		{
			return false;
		}
		if (IsInCinematic)
		{
			if (!CheckBreakSequence(Character, target))
			{
				return false;
			}
			StopSequence();
		}
		if (((AActor)DisplayComponent.CineCamera).GetAttachParentActor() != null)
		{
			((AActor)DisplayComponent.CineCamera).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		ShowLog = isShowLine;
		RelativeLocation.FromUeVector(ref relativeLocation);
		CheckRadius = radius;
		OldCharacter = Character;
		Character = target;
		LockSocketName = lockSocketName;
		SocketName = socketName;
		IsEnableFrameAbstract = settings.FrameAbstract.EnableFrameAbstract && settings.FrameAbstract.EnableFrameAbstractDelta > 0.05f;
		FrameAbstractDelta = settings.FrameAbstract.EnableFrameAbstractDelta;
		FrameAbstractTime = -1;
		CameraTransformTrack = (IsEnableFrameAbstract ? SequenceUtils.GetLevelSequenceTransformTrack(settings.CameraSequence, SequenceCamera) : null);
		IsAttachToActor = IsEnableFrameAbstract;
		if (!IsAttachToActor && !FNameUtil.IsEmpty((Nullable)SocketName))
		{
			AActor? transformOriginActor = TransformOriginActor;
			if (transformOriginActor == null || !((UnrealObject)transformOriginActor).IsValid())
			{
				TransformOriginActor = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
				if (TransformOriginActor.K2_GetRootComponent() == null)
				{
					AActor? transformOriginActor2 = TransformOriginActor;
					TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass());
					FTransformDouble val2 = TransformOriginActor.D_GetTransform();
					transformOriginActor2.D_AddComponentByClass(val, false, ref val2, false, default(FName));
				}
			}
			TransformOriginActor.K2_AttachToComponent((USceneComponent)(object)((ACharacter)Character).Mesh, SocketName, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		}
		SetupCameraSequence(settings, disableMovementInput, disableLookAtInput, specificConfig);
		bool flag = Play(isIgnoreInitialSphereDetect, ignoreCharacterCollision);
		ResetFightCameraOnStop = resetFightCamera;
		ResetAdditiveRotation = additiveRotation;
		if (flag)
		{
			BindSkillEndEvent(settings.IsFinishBySkillInterrupt, skillEntityId, skillId);
			HideHud(settings);
			EventSystem.Instance.Emit(EEventName.OnSequenceCameraStatus, p1: true, CameraModelInstanceInternal.CameraName);
			CameraNearClipController.Instance.EnableSequenceCameraPlayerComponentNearClip(1f);
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "进入Sequence相机，最小近裁面", default(ReadOnlySpan<(string, object)>));
			if (disableMotionBlur)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.Amount 0", (APlayerController)null);
			}
		}
		EventSystem.Instance.Emit<ULevelSequence, AActor, ALevelSequenceActor, FTransformDouble, bool, bool, string>(EEventName.PlayCameraLevelSequence, settings.CameraSequence, (AActor)(object)target, CameraSequenceActor, CameraUtility.GetRootTransform((ACharacter?)(object)target), flag, settings.IsStopModify, CameraModelInstanceInternal.CameraName);
		return flag;
	}

	private void BindSkillEndEvent(bool isFinishBySkillInterrupt, int? skillEntityId, long? skillId)
	{
		UnBindSkillEndEvent();
		if (skillEntityId.HasValue && skillId.HasValue && isFinishBySkillInterrupt)
		{
			Entity val = EntitySystem.Instance.Get(skillEntityId.Value);
			if (val != null)
			{
				BindSkillEntity = val;
				BindSkillId = skillId;
				EventSystem.Instance.AddWithTarget<int, int>(val, EEventName.CharInterruptSkill, OnCharInterruptSkill);
			}
		}
	}

	private void UnBindSkillEndEvent()
	{
		if (BindSkillEntity != null && EventSystem.Instance.HasWithTarget<int, int>(BindSkillEntity, EEventName.CharInterruptSkill, OnCharInterruptSkill))
		{
			EventSystem.Instance.RemoveWithTarget<int, int>(BindSkillEntity, EEventName.CharInterruptSkill, OnCharInterruptSkill);
		}
		BindSkillEntity = null;
		BindSkillId = null;
	}

	private void OnCharInterruptSkill(int skillEntityId, int skillId)
	{
		if (BindSkillEntity != null && ((ObjectBase)BindSkillEntity).Id == skillEntityId && BindSkillId == skillId)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)104, "绑定的技能被打断，停止Sequence相机", default(ReadOnlySpan<(string, object)>));
			StopSequence();
		}
	}

	public void StopSequence()
	{
		SequenceStopInternal();
	}

	public void SetBlendTime(float inBlendIn, float inBlendOut)
	{
		SequenceCameraBlendInTime = inBlendIn;
		SequenceCameraBlendOutTime = inBlendOut;
	}

	public ALevelSequenceActor? GetCurrentLevelSequenceActor()
	{
		return CameraSequenceActor;
	}

	public bool GetIsInCinematic()
	{
		return IsInCinematic;
	}

	public TsBaseCharacter? GetCharacter()
	{
		return Character;
	}

	public void ResetCameraRatioSetting()
	{
		SequenceCameraDisplayComponent? displayComponent = DisplayComponent;
		object obj;
		if (displayComponent == null)
		{
			obj = null;
		}
		else
		{
			BP_CineCamera_C? cineCamera = displayComponent.CineCamera;
			obj = ((cineCamera != null) ? ((ACineCameraActor)cineCamera).GetCineCameraComponent() : null);
		}
		UCineCameraComponent val = (UCineCameraComponent)obj;
		if (val != null)
		{
			string defaultFilmbackPresetName = val.GetDefaultFilmbackPresetName();
			if (!string.IsNullOrEmpty(defaultFilmbackPresetName))
			{
				val.SetFilmbackPresetByName(defaultFilmbackPresetName);
			}
			((UCameraComponent)val).bConstrainAspectRatio = false;
		}
	}

	protected override bool OnStart()
	{
		InitTraceElements();
		DisplayComponent = ((EntityComponent)this).Entity.GetComponent<SequenceCameraDisplayComponent>();
		return ((EntityComponent)DisplayComponent).Valid;
	}

	private void InitTraceElements()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		SphereSingle = new UTraceSphereElement();
		((UTraceBaseElement)SphereSingle).bIsSingle = true;
		((UTraceBaseElement)SphereSingle).bIgnoreSelf = true;
		((UTraceBaseElement)SphereSingle).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		SphereMultiply = new UTraceSphereElement();
		((UTraceBaseElement)SphereMultiply).bIsSingle = false;
		((UTraceBaseElement)SphereMultiply).bIgnoreSelf = true;
		((UTraceBaseElement)SphereMultiply).ActorsToIgnore.Empty(true);
		for (int i = 0; i < IgnoreActors.Num(); i++)
		{
			((UTraceBaseElement)SphereMultiply).ActorsToIgnore.Add(IgnoreActors.Get(i));
		}
		((UTraceBaseElement)SphereMultiply).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)SphereMultiply).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		((UTraceBaseElement)SphereMultiply).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		CameraSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraSphereTrace).bIsSingle = true;
		((UTraceBaseElement)CameraSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraSphereTrace).bTraceComplex = true;
		((UTraceBaseElement)CameraSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		CameraCheckSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraCheckSphereTrace).bIsSingle = true;
		((UTraceBaseElement)CameraCheckSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraCheckSphereTrace).bTraceComplex = true;
		if (ShowLog)
		{
			((UTraceBaseElement)CameraCheckSphereTrace).DrawTime = 5f;
			((UTraceBaseElement)CameraCheckSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)2);
		}
		((UTraceBaseElement)CameraCheckSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
	}

	protected override bool OnEnd()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		UnBindSkillEndEvent();
		DisplayComponent = null;
		BindingActors.Empty(true);
		if (CameraSequenceActor != null)
		{
			UnregisterMainLevelSequenceActor(CameraSequenceActor);
			ULevelSequencePlayer sequencePlayer = CameraSequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)sequencePlayer).OnStop).Clear();
			}
			ULevelSequencePlayer sequencePlayer2 = CameraSequenceActor.SequencePlayer;
			if (sequencePlayer2 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer2).Stop();
			}
			ALevelSequenceActor tmp = CameraSequenceActor;
			ULevelSequence sequence = CameraSequence;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("SequenceCameraPlayerComponent.OnEnd", (AActor)(object)tmp, (TClearFunction)null);
				CharacterLevelSeqController.Instance.RePrewarm(sequence);
			}), (Stat)null, (string)null);
			CameraSequenceActor = null;
		}
		CameraSequence = null;
		LevelSequenceData = null;
		AnimInstance = null;
		OriginRootTransform = null;
		CharacterMoveComponent = null;
		SequenceCameraBlendInTime = 1f;
		SequenceCameraBlendOutTime = 1f;
		NeedWaitInPlot = false;
		IsInCinematic = false;
		if (IsHideHud)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleViewRoot(EBattleUiVisibleReason.CameraSeq);
			UiLayer.Instance.SetLayerRenderable(ELayerType.Float, show: true, "SeqCamera");
			UiLayer.Instance.SetLayerRenderable(ELayerType.Pop, show: true, "SeqCamera");
			UiLayer.Instance.SetLayerRenderable(ELayerType.Guide, show: true, "SeqCamera");
			EventSystem.Instance.Emit(EEventName.OnCameraSequenceSetUiVisible, p1: true, CameraModelInstanceInternal.CameraName);
		}
		return true;
	}

	protected override void OnAfterTick(float delta)
	{
		if (CameraSequenceActor != null)
		{
			TsBaseCharacter? character = Character;
			if (character == null || !((UnrealObject)character).IsValid() || !((UnrealObject)GetTargetCharacter()).IsValid())
			{
				StopSequence();
				return;
			}
			int entityIdNoBlueprint = Character.GetEntityIdNoBlueprint();
			if (entityIdNoBlueprint == 0 || EntitySystem.Instance.Get(entityIdNoBlueprint) == null)
			{
				StopSequence();
				return;
			}
		}
		if (LevelSequenceData == null || AnimInstance == null || !OriginRootTransform.HasValue)
		{
			if (BlendingOutRestTime > 0f)
			{
				BlendingOutRestTime = Math.Max(0f, BlendingOutRestTime - delta * 0.001f);
				ProcessSocketTransform();
				CheckCollision(isBlendOut: true);
			}
			return;
		}
		ProcessPlatformMoving();
		ProcessTimeScale();
		PlayedTime += delta * 0.001f * PlaySpeed;
		((UMovieSceneSequencePlayer)CameraSequenceActor.SequencePlayer).PlayToSeconds(PlayedTime);
		ProcessSocketTransform();
		ProcessIkOffset();
		ProcessMeshPosition();
		CheckCollision(isBlendOut: false);
		ProcessDitherEffect();
		UpdateSeparateSequencePlayers();
		if (PlayedTime >= TimeLength)
		{
			SequenceStopInternal();
		}
		else if (IsHideHud && HideHudTime > 0f && PlayedTime >= HideHudTime)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleViewRoot(EBattleUiVisibleReason.CameraSeq);
			UiLayer.Instance.SetLayerRenderable(ELayerType.Float, show: true, "SeqCamera");
			UiLayer.Instance.SetLayerRenderable(ELayerType.Pop, show: true, "SeqCamera");
			UiLayer.Instance.SetLayerRenderable(ELayerType.Guide, show: true, "SeqCamera");
			EventSystem.Instance.Emit(EEventName.OnCameraSequenceSetUiVisible, p1: true, CameraModelInstanceInternal.CameraName);
			IsHideHud = false;
		}
	}

	private void ProcessTimeScale()
	{
		TsBaseCharacter? character = Character;
		float? num;
		if (character == null)
		{
			num = null;
		}
		else
		{
			Entity? entityNoBlueprint = character.GetEntityNoBlueprint();
			num = ((entityNoBlueprint == null) ? ((float?)null) : entityNoBlueprint.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale);
		}
		PlaySpeed = num ?? 1f;
	}

	private TsBaseCharacter GetTargetCharacter()
	{
		return (((object)Target) ?? ((object)CameraController.Instance.GetCharacter())) as TsBaseCharacter;
	}

	private void UpdateSeparateSequencePlayers()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = Character;
		if (character != null && ((UnrealObject)character).IsValid())
		{
			UpdateSeparateSequencePlayersFromMain(character, LockSocketName, IsEnableCollision);
		}
	}

	private void UpdateSeparateSequencePlayersFromMain(TsBaseCharacter character, FName lockSocketName, bool isEnableCollision)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (CameraModelInstanceInternal?.CameraName != "MainCamera")
		{
			return;
		}
		CSharpScript.Game.Camera.CameraModel.Instance?.ModelIterator((CameraModelInstance cameraModelInstance) =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			if (!(cameraModelInstance.CameraName == "MainCamera"))
			{
				(cameraModelInstance.SequenceCamera?.PlayerComponent)?.UpdateFromMainSequence(character, lockSocketName, isEnableCollision);
			}
		});
	}

	public void UpdateFromMainSequence(TsBaseCharacter character, FName lockSocketName, bool isEnableCollision)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSeparateSequencePlayerLogicEnabled || CameraModelInstanceInternal?.CameraName == "MainCamera" || !((UnrealObject)character).IsValid())
		{
			return;
		}
		SequenceCameraDisplayComponent? displayComponent = DisplayComponent;
		if (displayComponent != null)
		{
			BP_CineCamera_C? cineCamera = displayComponent.CineCamera;
			if (((cineCamera != null) ? new bool?(((UnrealObject)cineCamera).IsValid()) : ((bool?)null)) == true)
			{
				Character = character;
				LockSocketName = lockSocketName;
				IsEnableCollision = isEnableCollision;
				ProcessSocketTransform();
				CheckCollision(isBlendOut: false);
			}
		}
	}

	private void RegisterMainLevelSequenceActor(ALevelSequenceActor levelSequenceActor)
	{
		if (CameraModelInstanceInternal?.CameraName == "MainCamera")
		{
			CameraModelInstanceInternal.SequenceCamera?.RegisterLevelSequenceActor(levelSequenceActor);
		}
	}

	private void UnregisterMainLevelSequenceActor(ALevelSequenceActor levelSequenceActor)
	{
		if (CameraModelInstanceInternal?.CameraName == "MainCamera")
		{
			CameraModelInstanceInternal.SequenceCamera?.UnregisterLevelSequenceActor(levelSequenceActor);
		}
	}

	private void SetupCameraSequence(SSequenceCamera_Settings settings, bool disableMovementInput = true, bool disableLookAtInput = true, SSequenceCamera_SpecificConfig? specificConfig = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		IsEnableCollision = true;
		SequenceCameraBlendInTime = settings.BlendInTime;
		SequenceCameraBlendOutTime = settings.BlendOutTime;
		NeedWaitInPlot = settings.NeedWaitInPlot;
		CameraSequence = settings.CameraSequence;
		if (CameraSequence == null)
		{
			return;
		}
		ResetCameraRatioSetting();
		DisplayComponent?.CineCamera?.ResetSeqCineCamSetting();
		FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
		val.bDisableMovementInput = disableMovementInput;
		val.bDisableLookAtInput = disableLookAtInput;
		CameraSequenceActor = CharacterLevelSeqController.Instance.TakeLevelSeqActor(CameraSequence);
		if (CameraSequenceActor != null)
		{
			if (!CharacterLevelSeqController.IsPrewarmPlaybackSettings(disableMovementInput, disableLookAtInput))
			{
				CameraSequenceActor.PlaybackSettings = val;
			}
		}
		else
		{
			if (CameraSequenceActor == null)
			{
				AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
				CameraSequenceActor = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
			}
			CameraSequenceActor.PlaybackSettings = val;
			CameraSequenceActor.SetSequence(CameraSequence);
		}
		RegisterMainLevelSequenceActor(CameraSequenceActor);
		FQualifiedFrameTime startTime = ((UMovieSceneSequencePlayer)CameraSequenceActor.SequencePlayer).GetStartTime();
		PlayedTime = ((float)startTime.Time.FrameNumber.Value + startTime.Time.SubFrame) * (float)startTime.Rate.Denominator / (float)startTime.Rate.Numerator;
		FQualifiedFrameTime endTime = ((UMovieSceneSequencePlayer)CameraSequenceActor.SequencePlayer).GetEndTime();
		TimeLength = ((float)endTime.Time.FrameNumber.Value + endTime.Time.SubFrame) * (float)endTime.Rate.Denominator / (float)endTime.Rate.Numerator;
		if (settings.EnableSpecificSequenceTime)
		{
			TimeLength = Math.Min(TimeLength, settings.SpecificSequenceTime);
		}
		IsRecoverRotation = false;
		if ((UnrealScriptStructProxy)(object)specificConfig != (UnrealScriptStructProxy)null)
		{
			TimeLength = Math.Min(TimeLength, specificConfig.OverrideSequenceTime);
			SequenceCameraBlendOutTime = specificConfig.OverrideBlendOutTime;
			if (specificConfig.IsRecoverRotation)
			{
				IsRecoverRotation = true;
				Rotator cameraRotator = CameraModelInstanceInternal.CameraRotator;
				RecoverRotation = new FRotator(cameraRotator.Pitch, cameraRotator.Yaw, cameraRotator.Roll);
			}
		}
		((UTraceBaseElement)SphereSingle).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)SphereMultiply).WorldContextObject = (UObject)(object)GlobalData.World;
		BindActors();
	}

	private void HideHud(SSequenceCamera_Settings settings)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		IsHideHud = settings.IsHideHud;
		if (!IsHideHud)
		{
			return;
		}
		HideHudTime = settings.HideHudTime;
		TArray<TEnumAsByte<EBattleUIChild>> visibleChild = settings.VisibleChild;
		int num = visibleChild.Num();
		if (num <= 0)
		{
			BattleUiModel.Instance.ChildViewData.HideBattleViewRoot(EBattleUiVisibleReason.CameraSeq);
		}
		else
		{
			List<EBattleUiChild> list = new List<EBattleUiChild>();
			for (int i = 0; i < num; i++)
			{
				list.Add((EBattleUiChild)TEnumAsByte<EBattleUIChild>.op_Implicit(visibleChild.Get(i)));
			}
			BattleUiModel.Instance.ChildViewData.HideBattleViewRoot(EBattleUiVisibleReason.CameraSeq, list);
		}
		UiLayer.Instance.SetLayerRenderable(ELayerType.Float, show: false, "SeqCamera");
		UiLayer.Instance.SetLayerRenderable(ELayerType.Pop, show: false, "SeqCamera");
		UiLayer.Instance.SetLayerRenderable(ELayerType.Guide, show: false, "SeqCamera");
		EventSystem.Instance.Emit(EEventName.OnCameraSequenceSetUiVisible, p1: false, CameraModelInstanceInternal.CameraName);
	}

	private void BindActors()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (CameraSequenceActor != null)
		{
			BindingActors.Empty(true);
			BindingActors.Add((AActor)(object)DisplayComponent.CineCamera);
			CameraSequenceActor.SetBindingByTag(SequenceCamera, ref BindingActors, false, false);
			BindingActors.Empty(true);
			if (Character != null)
			{
				BindingCharacterActors.Empty(true);
				BindingCharacterActors.Add((AActor)(object)Character);
				CameraSequenceActor.SetBindingByTag(RoleTag, ref BindingCharacterActors, false, false);
				BindingCharacterActors.Empty(true);
			}
		}
	}

	private bool Play(bool isIgnoreInitialSphereDetect, bool ignoreCharacterCollision)
	{
		bool result = false;
		if (!isIgnoreInitialSphereDetect && (CheckCameraLocation(ignoreCharacterCollision) || CheckSphereCollision()))
		{
			SequenceStopInternal();
		}
		else if (ActivateCamera())
		{
			PlaySequence();
			result = true;
		}
		else
		{
			SequenceStopInternal();
		}
		return result;
	}

	private bool CheckCameraLocation(bool ignoreCharacterCollision)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		UMovieSceneTrack trackByClass = UKuroStaticLibrary.GetTrackByClass(UKuroStaticLibrary.GetSequenceTracksForObjectBindingID(CameraSequenceActor, SequenceCamera), TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieScene3DTransformTrack.StaticClass()));
		UMovieScene3DTransformTrack val = (UMovieScene3DTransformTrack)(object)((trackByClass is UMovieScene3DTransformTrack) ? trackByClass : null);
		if (val == null)
		{
			return false;
		}
		FVectorDouble val2 = UKuroStaticLibrary.D_GetFirstLocationFromSeqTrack(val);
		TsBaseCharacter targetCharacter = GetTargetCharacter();
		FTransformDouble rootTransform = CameraUtility.GetRootTransform((ACharacter?)(object)targetCharacter);
		FVectorDouble val3 = rootTransform.TransformPosition(ref val2);
		SphereSingle.Radius = CameraModelInstanceInternal.FightCamera.LogicComponent.CollisionProbeSize;
		((UTraceBaseElement)SphereSingle).ActorsToIgnore.Empty(true);
		if (ignoreCharacterCollision)
		{
			((UTraceBaseElement)SphereSingle).ActorsToIgnore.Add((AActor)(object)CameraController.Instance.GetCharacter());
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereSingle, (IVector)(object)val3);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereSingle, (IVector)(object)val3);
		bool flag = TraceElementCommon.Instance.SphereTrace(SphereSingle, "SequenceCameraPlayerComponent_CheckCameraLocation");
		if (flag)
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)SphereSingle).HitResult;
			Nullable val4 = ((hitResult != null) ? new Nullable(hitResult.Actors.Get(0)) : ((Nullable)null));
			if ((object)(val4.HasValue ? TWeakObjectPtr<AActor>.op_Implicit(val4.GetValueOrDefault()) : null) == targetCharacter)
			{
				Log.Instance.Warn((ELogModule)28, (ELogAuthor)58, "Seq相机初始位置与角色碰撞，请检查Seq的相机初始位置", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return flag;
	}

	private bool ActivateCamera()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (CameraSequence == null)
		{
			return false;
		}
		TsBaseCharacter targetCharacter = GetTargetCharacter();
		if (targetCharacter == null)
		{
			return false;
		}
		if (CameraSequenceActor == null)
		{
			return false;
		}
		CharacterAnimationComponent component = ((EntityComponent)targetCharacter.CharacterActorComponent).Entity.GetComponent<CharacterAnimationComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.StopModelBuffer();
		}
		CameraSequenceActor.bOverrideInstanceData = true;
		UObject defaultInstanceData = CameraSequenceActor.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		if (val == null)
		{
			return false;
		}
		LevelSequenceData = val;
		OriginRootTransform = CameraUtility.GetRootTransform((ACharacter?)(object)targetCharacter);
		object characterMoveComponent;
		if (targetCharacter == null)
		{
			characterMoveComponent = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = targetCharacter.CharacterActorComponent;
			characterMoveComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseMoveComponent>() : null);
		}
		CharacterMoveComponent = (BaseMoveComponent?)characterMoveComponent;
		if (component != null && ((EntityComponent)component).Valid)
		{
			UAnimInstance mainAnimInstance = component.MainAnimInstance;
			if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)mainAnimInstance, CharacterNameDefines.Instance.ANIM_INSTANCE_ROLE))
			{
				AnimInstance = (UKuroAnimInstanceRole?)(object)((mainAnimInstance is UKuroAnimInstanceRole) ? mainAnimInstance : null);
			}
		}
		else
		{
			AnimInstance = null;
		}
		Nullable originMeshRelativeTransform;
		if (component == null)
		{
			originMeshRelativeTransform = null;
		}
		else
		{
			TsBaseCharacter? actor = component.Actor;
			if (actor == null)
			{
				originMeshRelativeTransform = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
				originMeshRelativeTransform = ((mesh != null) ? new Nullable(((USceneComponent)mesh).D_GetRelativeTransform()) : ((Nullable)null));
			}
		}
		OriginMeshRelativeTransform = originMeshRelativeTransform;
		ProcessIkOffset();
		ULevelSequencePlayer sequencePlayer = CameraSequenceActor.SequencePlayer;
		((UMovieSceneSequencePlayer)sequencePlayer).Play();
		((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(0f);
		((UMovieSceneSequencePlayer)sequencePlayer).Pause();
		((UMovieSceneSequencePlayer)sequencePlayer).JumpToSeconds(PlayedTime);
		return true;
	}

	private void SequenceStopInternal()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected Obj, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		UnBindSkillEndEvent();
		if (IsEnableFrameAbstract && OriginMeshRelativeTransform.HasValue)
		{
			TsBaseCharacter? character = Character;
			object obj;
			if (character == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = character.CharacterActorComponent;
				obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAnimationComponent>() : null);
			}
			CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
			if (characterAnimationComponent != null && ((EntityComponent)characterAnimationComponent).Valid)
			{
				USkeletalMeshComponent mesh = ((ACharacter)characterAnimationComponent.Actor).Mesh;
				if (mesh != null)
				{
					FTransformDouble value = OriginMeshRelativeTransform.Value;
					((USceneComponent)mesh).D_K2_SetRelativeTransform(ref value, false, ref WorldGlobal.SweepHitResult, true);
				}
			}
		}
		if (ResetFightCameraOnStop)
		{
			CameraModelInstanceInternal.FightCamera.LogicComponent.ResetArmLengthAndRotation(ResetAdditiveRotation.Value);
			if (IsRecoverRotation)
			{
				CameraModelInstanceInternal.FightCamera.LogicComponent.SetRotation(RecoverRotation.Value);
				IsRecoverRotation = false;
			}
		}
		else
		{
			CameraModelInstanceInternal.FightCamera.LogicComponent.SetRotation(((AActor)CameraModelInstanceInternal.SequenceCamera.DisplayComponent.CineCamera).K2_GetActorRotation());
		}
		if (CameraModelInstanceInternal.FightCamera?.LogicComponent?.CameraCollision != null)
		{
			CameraModelInstanceInternal.FightCamera.LogicComponent.UnlockCameraNpcDither(ENpcDitherLockType.SequenceCameraPlayer);
		}
		bool seamlessLockState = PlotModel.Instance.SeamlessLockState;
		ShowLog = false;
		IsInCinematic = false;
		if (IsHideHud)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleViewRoot(EBattleUiVisibleReason.CameraSeq);
			UiLayer.Instance.SetLayerRenderable(ELayerType.Float, show: true, "SeqCamera");
			UiLayer.Instance.SetLayerRenderable(ELayerType.Pop, show: true, "SeqCamera");
			UiLayer.Instance.SetLayerRenderable(ELayerType.Guide, show: true, "SeqCamera");
			EventSystem.Instance.Emit(EEventName.OnCameraSequenceSetUiVisible, p1: true, CameraModelInstanceInternal.CameraName);
			IsHideHud = false;
		}
		SequenceCameraBlendOutTime = ((!IsHit) ? SequenceCameraBlendOutTime : 0f);
		if (!seamlessLockState)
		{
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, SequenceCameraBlendOutTime, (EViewTargetBlendFunction)0, 0f, null, CameraModelInstanceInternal.CameraName);
		}
		else
		{
			APlayerCameraManager? playerCameraManager = CameraController.Instance.GetPlayerCameraManager();
			if (playerCameraManager != null)
			{
				FViewTargetTransitionParams defaultViewTargetTransitionParams = CameraController.Instance.GetDefaultViewTargetTransitionParams();
				playerCameraManager.ResetViewTarget((AActor)null, ref defaultViewTargetTransitionParams);
			}
			CameraController.Instance.ResetViewTarget(0f, (EViewTargetBlendFunction)0, 0f, CameraModelInstanceInternal.CameraName);
		}
		CameraModelInstanceInternal.FightCamera.LogicComponent.ForceTickOutSide();
		BlendingOutRestTime = SequenceCameraBlendOutTime;
		if (CameraSequenceActor != null)
		{
			UnregisterMainLevelSequenceActor(CameraSequenceActor);
			((UMovieSceneSequencePlayer)CameraSequenceActor.SequencePlayer).Stop();
			CameraSequenceActor.PlaybackSettings.bDisableMovementInput = false;
			CameraSequenceActor.PlaybackSettings.bDisableLookAtInput = false;
			ALevelSequenceActor tmp = CameraSequenceActor;
			ULevelSequence sequence = CameraSequence;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("SequenceCameraPlayerComponent.SequenceStopInternal", (AActor)(object)tmp, (TClearFunction)null);
				CharacterLevelSeqController.Instance.RePrewarm(sequence);
			}), (Stat)null, (string)null);
			CameraSequenceActor = null;
		}
		CameraSequence = null;
		TsBaseCharacter? character2 = Character;
		if (character2 != null && ((UnrealObject)character2).IsValid())
		{
			Character.CharRenderingComponent?.OnFinalizedLevelSequence();
		}
		NeedWaitInPlot = false;
		LevelSequenceData = null;
		AnimInstance = null;
		OriginRootTransform = null;
		OriginMeshRelativeTransform = null;
		Target = null;
		if (!FNameUtil.IsEmpty((Nullable)SocketName))
		{
			AActor? transformOriginActor = TransformOriginActor;
			if (transformOriginActor != null && ((UnrealObject)transformOriginActor).IsValid())
			{
				TransformOriginActor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
		SocketName = FNameUtil.EMPTY;
		EventSystem.Instance.Emit(EEventName.OnSequenceCameraStatus, p1: false, CameraModelInstanceInternal.CameraName);
		CameraNearClipController.Instance.ClearSequenceCameraPlayerComponentNearClip();
		GameSettingsManager.Instance.ReApply(EFunction.MOTIONBLUR);
	}

	private void ProcessPlatformMoving()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterMoveComponent.HasDeltaBaseMovementData)
		{
			FTransformDouble value = OriginRootTransform.Value;
			FVectorDouble value2 = CharacterMoveComponent.DeltaBaseMovementOffset.Value;
			value.AddToTranslation(ref value2);
			FQuat val = CharacterMoveComponent.DeltaBaseMovementQuat.ToUeQuat();
			value.ConcatenateRotation(ref val);
			OriginRootTransform = value;
		}
	}

	private void ProcessIkOffset()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		if (IsAttachToActor)
		{
			FTransformDouble actorTransform = Character.CharacterActorComponent.ActorTransform;
			ref FTransformDouble tmpTransformDouble = ref TmpTransformDouble;
			FVectorDouble translation = actorTransform.GetTranslation();
			tmpTransformDouble.SetLocation(ref translation);
			ref FTransformDouble tmpTransformDouble2 = ref TmpTransformDouble;
			FQuat rotation = actorTransform.GetRotation();
			tmpTransformDouble2.SetRotation(ref rotation);
			ref FTransformDouble tmpTransformDouble3 = ref TmpTransformDouble;
			FVector scale3D = actorTransform.GetScale3D();
			tmpTransformDouble3.SetScale3D(ref scale3D);
			CameraUtility.GetRotatorInGravity(MeshRotator, TmpRotator);
			TmpRotator.Quaternion(TmpQuat);
			ref FTransformDouble tmpTransformDouble4 = ref TmpTransformDouble;
			rotation = TmpQuat.ToUeQuat();
			tmpTransformDouble4.ConcatenateRotation(ref rotation);
			FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(TmpTransformDouble);
			LevelSequenceData.TransformOrigin = transformOrigin;
			return;
		}
		if (FNameUtil.IsEmpty((Nullable)SocketName))
		{
			FTransform transformOrigin2 = UKismetMathLibrary.Conv_TransformDoubleToTransform(ConstructTransform(OriginRootTransform.Value));
			LevelSequenceData.TransformOrigin = transformOrigin2;
			return;
		}
		AActor? transformOriginActor = TransformOriginActor;
		if (transformOriginActor != null && ((UnrealObject)transformOriginActor).IsValid())
		{
			LevelSequenceData.TransformOriginActor = TransformOriginActor;
			if (DisplayComponent?.CineCamera != null)
			{
				FVectorDouble val = ((AActor)DisplayComponent.CineCamera).D_K2_GetActorLocation();
				FHitResult val2 = new FHitResult();
				((AActor)DisplayComponent.CineCamera).D_K2_SetActorLocation(val, false, ref val2, false);
			}
		}
	}

	private void ProcessMeshPosition()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnableFrameAbstract || CameraTransformTrack == null || Character == null || FrameAbstractDelta < 0.05f)
		{
			return;
		}
		int num = (int)Math.Floor(PlayedTime / FrameAbstractDelta);
		if (num != FrameAbstractTime)
		{
			FrameAbstractTime = num;
			float time = (float)num * FrameAbstractDelta;
			FTransformDouble levelSequenceTransform = SequenceUtils.GetLevelSequenceTransform(CameraSequence, CameraTransformTrack, time);
			FrameAbstractRelativeCameraTransform = levelSequenceTransform.Inverse();
		}
		if (!FrameAbstractRelativeCameraTransform.HasValue)
		{
			return;
		}
		CharacterAnimationComponent component = Character.GetEntityNoBlueprint().GetComponent<CharacterAnimationComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		FTransformDouble value = FrameAbstractRelativeCameraTransform.Value;
		FTransformDouble val = ((AActor)DisplayComponent.CineCamera).D_GetTransform();
		FTransformDouble val2 = (ref value) * (ref val);
		TsBaseCharacter? actor = component.Actor;
		if (actor != null)
		{
			USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
			if (mesh != null)
			{
				((USceneComponent)mesh).D_K2_SetWorldTransform(ref val2, false, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}

	private void ProcessDitherEffect()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDitherEffectEnabled)
		{
			return;
		}
		TsBaseCharacter? character = Character;
		if (character == null || !((UnrealObject)character).IsValid())
		{
			return;
		}
		ref Nullable socketTransform = ref SocketTransform;
		if (!socketTransform.HasValue)
		{
			return;
		}
		FTransformDouble val = socketTransform.GetValueOrDefault();
		if (!val.IsValid())
		{
			return;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraModelInstanceInternal.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null)
		{
			Vector tmpVector = TmpVector;
			val = SocketTransform.Value;
			FVectorDouble location = val.GetLocation();
			tmpVector.DeepCopy(ref location);
			Vector cameraLocation = CameraLocation;
			location = ((AActor)DisplayComponent.CineCamera).D_K2_GetActorLocation();
			cameraLocation.DeepCopy(ref location);
			Rotator cameraRotation = CameraRotation;
			FRotator val2 = ((AActor)DisplayComponent.CineCamera).K2_GetActorRotation();
			cameraRotation.DeepCopy(ref val2);
			CameraUtility.GetRotatorInGravity(CameraRotation, CameraRotationInGravity);
			double num = Vector.DistSquared(TmpVector, CameraLocation);
			float num2 = 0.01f;
			float val3 = 1f;
			if (num < (double)fightCameraLogicComponent.StartHideDistanceSquared)
			{
				val3 = MathUtils.Instance.RangeClamp((float)Math.Sqrt(num), fightCameraLogicComponent.StartHideDistance, fightCameraLogicComponent.CompleteHideDistance, fightCameraLogicComponent.StartDitherValue, num2);
			}
			float pitch = CameraRotationInGravity.Pitch;
			float val4 = 1f;
			if (pitch > fightCameraLogicComponent.StartHidePitch)
			{
				val4 = MathUtils.Instance.RangeClamp(pitch, fightCameraLogicComponent.StartHidePitch, fightCameraLogicComponent.CompleteHidePitch, fightCameraLogicComponent.StartDitherValue, num2);
			}
			float dither = Math.Min(val3, val4);
			Character.SetDitherEffect(dither, ECharacterDitherType.Fight);
		}
	}

	private bool CheckBreakSequence(TsBaseCharacter? character, TsBaseCharacter? target)
	{
		if (target == null || !((UnrealObject)target).IsValid())
		{
			return false;
		}
		if (character == null || !((UnrealObject)character).IsValid())
		{
			return true;
		}
		if (character == target)
		{
			return true;
		}
		Entity? entityNoBlueprint = character.GetEntityNoBlueprint();
		CreatureDataComponent obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CreatureDataComponent>() : null);
		Entity? entityNoBlueprint2 = target.GetEntityNoBlueprint();
		CreatureDataComponent creatureDataComponent = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<CreatureDataComponent>() : null);
		if (obj != null && obj.IsRole() && creatureDataComponent != null && creatureDataComponent.IsMonster())
		{
			return true;
		}
		return false;
	}

	private void PlaySequence()
	{
		IgnoreActors.Empty(true);
		IgnoreActors.Add((AActor)(object)CameraController.Instance.GetCharacter());
		if (Target != null)
		{
			IgnoreActors.Add((AActor)(object)Target);
		}
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Sequence, SequenceCameraBlendInTime, (EViewTargetBlendFunction)0, 0f, null, bMustCallback: false, CameraModelInstanceInternal.CameraName);
		if (CameraModelInstanceInternal.FightCamera?.LogicComponent != null)
		{
			CameraModelInstanceInternal.FightCamera.LogicComponent.LockCameraNpcDither(ENpcDitherLockType.SequenceCameraPlayer);
		}
		IsInCinematic = true;
	}

	private FTransformDouble ConstructTransform(FTransformDouble transform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		FQuat rotation = transform.GetRotation();
		FVectorDouble translation = transform.GetTranslation();
		FVector scale3D = transform.GetScale3D();
		return new FTransformDouble(ref rotation, ref translation, ref scale3D);
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
	}

	private void ProcessSocketTransform()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? character = Character;
		if (character != null && ((UnrealObject)character).IsValid())
		{
			if (FNameUtil.IsEmpty((Nullable)LockSocketName))
			{
				CharacterAnimationComponent component = Character.GetEntityNoBlueprint().GetComponent<CharacterAnimationComponent>();
				SocketTransform = component.GetCameraTransform();
			}
			else
			{
				SocketTransform = GetBoneTransform(LockSocketName);
			}
		}
	}

	public void CheckCollision(bool isBlendOut)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable socketTransform = ref SocketTransform;
		if (socketTransform.HasValue)
		{
			FTransformDouble val = socketTransform.GetValueOrDefault();
			if (val.IsValid())
			{
				((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
				IgnoreActors.Empty(true);
				IgnoreActors.Add((AActor)(object)CameraController.Instance.GetCharacter());
				((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Empty(true);
				for (int i = 0; i < IgnoreActors.Num(); i++)
				{
					((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Add(IgnoreActors.Get(i));
				}
				TraceElementCommon instance = TraceElementCommon.Instance;
				UTraceSphereElement? cameraSphereTrace = CameraSphereTrace;
				val = SocketTransform.Value;
				instance.SetStartLocation((UTraceBaseElement)(object)cameraSphereTrace, (IVector)(object)val.GetLocation());
				Vector cameraLocation = CameraLocation;
				FVectorDouble val2 = ((AActor)DisplayComponent.CineCamera).D_K2_GetActorLocation();
				cameraLocation.DeepCopy(ref val2);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)CameraLocation);
				CameraSphereTrace.Radius = 10f;
				IsHit = TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "SequenceCameraPlayerComponent_ProcessHideShelterCharacter");
				if (IsHit && (isBlendOut || IsEnableCollision))
				{
					TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)CameraSphereTrace).HitResult, 0, (IVector)(object)HitLocation);
					((AActor)DisplayComponent.CineCamera).D_K2_SetActorLocation(HitLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)29, (ELogAuthor)23, "CheckCollision  SocketTransform 不存在", default(ReadOnlySpan<(string, object)>));
	}

	public bool CheckSphereCollision()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (CheckRadius == 0f)
		{
			return false;
		}
		((UTraceBaseElement)CameraCheckSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		CharacterAnimationComponent component = Character.GetEntityNoBlueprint().GetComponent<CharacterAnimationComponent>();
		SocketTransform = component.GetCameraTransform();
		component.GetCameraPosition(SourceLocation);
		SourceForward.DeepCopy(Character.CharacterActorComponent.ActorForwardProxy);
		SourceForward.Multiply(RelativeLocation.X, SourceForward);
		HorizontalVector.DeepCopy(Vector.OneVectorProxy);
		HorizontalVector.Multiply(RelativeLocation.Y, HorizontalVector);
		Up.DeepCopy(Vector.UpVectorProxy);
		Up.Multiply(RelativeLocation.Z, Up);
		SourceLocation.Addition(SourceForward, SourceLocation);
		SourceLocation.Addition(HorizontalVector, SourceLocation);
		SourceLocation.Addition(Up, SourceLocation);
		IgnoreActors.Empty(true);
		IgnoreActors.Add((AActor)(object)CameraController.Instance.GetCharacter());
		((UTraceBaseElement)CameraCheckSphereTrace).ActorsToIgnore.Empty(true);
		for (int i = 0; i < IgnoreActors.Num(); i++)
		{
			((UTraceBaseElement)CameraCheckSphereTrace).ActorsToIgnore.Add(IgnoreActors.Get(i));
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraCheckSphereTrace, (IVector)(object)SourceLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraCheckSphereTrace, (IVector)(object)SourceLocation);
		CameraCheckSphereTrace.Radius = CheckRadius;
		return TraceElementCommon.Instance.SphereTrace(CameraCheckSphereTrace, "SequenceCameraPlayerComponent_ProcessHideShelterCharacter");
	}

	public Nullable GetBoneTransform(FName boneName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return ((USceneComponent)((ACharacter)Character).Mesh).D_GetSocketTransform(boneName, (ERelativeTransformSpace)0);
	}

	public void SetDitherEffectEnable(ESequenceCameraDitherEffectEnum ditherEffectEnum)
	{
		DitherEffectEnableSet.Add(ditherEffectEnum);
	}

	public void SetDitherEffectDisable(ESequenceCameraDitherEffectEnum ditherEffectEnum)
	{
		DitherEffectEnableSet.Remove(ditherEffectEnum);
	}

	public void SetCameraCollisionState(bool isEnableCollision)
	{
		IsEnableCollision = isEnableCollision;
	}

	protected void DrawCube(FTransformDouble transform, float duration, float colorValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		FLinearColor val = new FLinearColor(colorValue, colorValue, colorValue, colorValue);
		FVectorDouble location = transform.GetLocation();
		FVector val2 = new FVector(10f, 10f, 10f);
		FVectorDouble val3 = new FVectorDouble((double)val2.X * 0.5, (double)val2.Y * 0.5, (double)val2.Z * 0.5);
		FRotator val4 = transform.Rotator();
		int num = 30;
		UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, location, val3, val, val4, duration, (float)num);
		FVectorDouble val5 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(0.5, 0.5, 0.5));
		FVectorDouble val6 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(-0.5, -0.5, -0.5));
		int num2 = 15;
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val5, val6, val, duration, (float)num2);
		FVectorDouble val7 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(0.5, -0.5, 0.5));
		FVectorDouble val8 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(-0.5, 0.5, 0.5));
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val7, val8, val, duration, (float)num2);
	}

	public SeqCameraThings SaveSeqCamera()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return new SeqCameraThings
		{
			CameraLocation = ((AActor)DisplayComponent.CineCamera).D_K2_GetActorLocation(),
			CameraRotation = ((AActor)DisplayComponent.CineCamera).K2_GetActorRotation(),
			OriginRootTransform = OriginRootTransform,
			ConstrainAspectRatio = DisplayComponent.CineCamera.Constrain_Aspect_Ratio,
			CurrentAperture = DisplayComponent.CineCamera.Current_Aperture,
			CurrentFocalLength = DisplayComponent.CineCamera.Current_Focal_Length,
			FocusSettings = DisplayComponent.CineCamera.Focus_Settings,
			LensSettings = DisplayComponent.CineCamera.Lens_Settings,
			FieldOfView = ((UCameraComponent)((ACineCameraActor)DisplayComponent.CineCamera).GetCineCameraComponent()).FieldOfView
		};
	}

	public bool GetIfNeedWaitInPlot()
	{
		return NeedWaitInPlot;
	}

	protected override bool OnClear()
	{
		CameraModelInstanceInternal = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SequenceCameraPlayerComponent sequenceCameraPlayerComponent = (SequenceCameraPlayerComponent)(object)componentTemplate;
		if (sequenceCameraPlayerComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.DisplayComponent == null)
		{
			DisplayComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisplayComponent), "DisplayComponent"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.IgnoreActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)IgnoreActors), "IgnoreActors"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraSequence == null)
		{
			CameraSequence = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSequence), "CameraSequence"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraSequenceActor == null)
		{
			CameraSequenceActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSequenceActor), "CameraSequenceActor"))
		{
			return false;
		}
		PlayedTime = sequenceCameraPlayerComponent.PlayedTime;
		TimeLength = sequenceCameraPlayerComponent.TimeLength;
		PlaySpeed = sequenceCameraPlayerComponent.PlaySpeed;
		SequenceCameraBlendInTime = sequenceCameraPlayerComponent.SequenceCameraBlendInTime;
		SequenceCameraBlendOutTime = sequenceCameraPlayerComponent.SequenceCameraBlendOutTime;
		BlendingOutRestTime = sequenceCameraPlayerComponent.BlendingOutRestTime;
		if (sequenceCameraPlayerComponent.LevelSequenceData == null)
		{
			LevelSequenceData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LevelSequenceData), "LevelSequenceData"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.AnimInstance == null)
		{
			AnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimInstance), "AnimInstance"))
		{
			return false;
		}
		OriginRootTransform = sequenceCameraPlayerComponent.OriginRootTransform;
		OriginMeshRelativeTransform = sequenceCameraPlayerComponent.OriginMeshRelativeTransform;
		if (sequenceCameraPlayerComponent.CharacterMoveComponent == null)
		{
			CharacterMoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterMoveComponent), "CharacterMoveComponent"))
		{
			return false;
		}
		IsInCinematic = sequenceCameraPlayerComponent.IsInCinematic;
		IsHideHud = sequenceCameraPlayerComponent.IsHideHud;
		HideHudTime = sequenceCameraPlayerComponent.HideHudTime;
		if (sequenceCameraPlayerComponent.BindingActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BindingActors), "BindingActors"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.BindingCharacterActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BindingCharacterActors), "BindingCharacterActors"))
		{
			return false;
		}
		ResetAdditiveRotation = sequenceCameraPlayerComponent.ResetAdditiveRotation;
		ResetFightCameraOnStop = sequenceCameraPlayerComponent.ResetFightCameraOnStop;
		RecoverRotation = sequenceCameraPlayerComponent.RecoverRotation;
		IsRecoverRotation = sequenceCameraPlayerComponent.IsRecoverRotation;
		if (sequenceCameraPlayerComponent.Target == null)
		{
			Target = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Target), "Target"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.Character == null)
		{
			Character = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Character), "Character"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.OldCharacter == null)
		{
			OldCharacter = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OldCharacter), "OldCharacter"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.SphereSingle == null)
		{
			SphereSingle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SphereSingle), "SphereSingle"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.SphereMultiply == null)
		{
			SphereMultiply = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SphereMultiply), "SphereMultiply"))
		{
			return false;
		}
		SocketName = sequenceCameraPlayerComponent.SocketName;
		LockSocketName = sequenceCameraPlayerComponent.LockSocketName;
		if (sequenceCameraPlayerComponent.TransformOriginActor == null)
		{
			TransformOriginActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TransformOriginActor), "TransformOriginActor"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.RelativeLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RelativeLocation), "RelativeLocation"))
		{
			return false;
		}
		ShowLog = sequenceCameraPlayerComponent.ShowLog;
		CheckRadius = sequenceCameraPlayerComponent.CheckRadius;
		IsEnableCollision = sequenceCameraPlayerComponent.IsEnableCollision;
		IsSeparateSequencePlayerLogicEnabled = sequenceCameraPlayerComponent.IsSeparateSequencePlayerLogicEnabled;
		NeedWaitInPlot = sequenceCameraPlayerComponent.NeedWaitInPlot;
		IsPlayCameraSequenceEnabled = sequenceCameraPlayerComponent.IsPlayCameraSequenceEnabled;
		IsEnableFrameAbstract = sequenceCameraPlayerComponent.IsEnableFrameAbstract;
		FrameAbstractDelta = sequenceCameraPlayerComponent.FrameAbstractDelta;
		FrameAbstractTime = sequenceCameraPlayerComponent.FrameAbstractTime;
		if (sequenceCameraPlayerComponent.CameraTransformTrack == null)
		{
			CameraTransformTrack = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraTransformTrack), "CameraTransformTrack"))
		{
			return false;
		}
		FrameAbstractRelativeCameraTransform = sequenceCameraPlayerComponent.FrameAbstractRelativeCameraTransform;
		IsAttachToActor = sequenceCameraPlayerComponent.IsAttachToActor;
		if (sequenceCameraPlayerComponent.DitherEffectEnableSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<ESequenceCameraDitherEffectEnum>(DitherEffectEnableSet), "DitherEffectEnableSet"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.BindSkillEntity == null)
		{
			BindSkillEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BindSkillEntity), "BindSkillEntity"))
		{
			return false;
		}
		BindSkillId = sequenceCameraPlayerComponent.BindSkillId;
		if (sequenceCameraPlayerComponent.MeshRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MeshRotator), "MeshRotator"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		TmpTransformDouble = sequenceCameraPlayerComponent.TmpTransformDouble;
		if (sequenceCameraPlayerComponent.TmpRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.TmpQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraSphereTrace == null)
		{
			CameraSphereTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSphereTrace), "CameraSphereTrace"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraCheckSphereTrace == null)
		{
			CameraCheckSphereTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraCheckSphereTrace), "CameraCheckSphereTrace"))
		{
			return false;
		}
		IsHit = sequenceCameraPlayerComponent.IsHit;
		if (sequenceCameraPlayerComponent.HitLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitLocation), "HitLocation"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraLocation), "CameraLocation"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraRotation), "CameraRotation"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.CameraRotationInGravity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraRotationInGravity), "CameraRotationInGravity"))
		{
			return false;
		}
		SocketTransform = sequenceCameraPlayerComponent.SocketTransform;
		if (sequenceCameraPlayerComponent.SourceLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SourceLocation), "SourceLocation"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.SourceForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SourceForward), "SourceForward"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.HorizontalVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HorizontalVector), "HorizontalVector"))
		{
			return false;
		}
		if (sequenceCameraPlayerComponent.Up != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Up), "Up"))
		{
			return false;
		}
		return true;
	}

	public SequenceCameraPlayerComponent()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
	}

	static SequenceCameraPlayerComponent()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
