using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

public class SequenceModel : ModelBase
{
	public ESequenceState State;

	public bool? IsPaused = false;

	public PlaySequenceData? Config;

	public BP_SequenceData_C? SequenceData;

	public USkeletalMesh? MainSeqCharacterMesh;

	public TArray<UObject>? TalkNpcList;

	public Dictionary<FName, AActor> BindingActorMap = new Dictionary<FName, AActor>();

	public Dictionary<FName, EntityHandle> BindingEntityMap = new Dictionary<FName, EntityHandle>();

	public Dictionary<int, SequenceEntityInfo> ControlEntityMap = new Dictionary<int, SequenceEntityInfo>();

	public Dictionary<string, List<ActionInfo>> FrameEvents = new Dictionary<string, List<ActionInfo>>();

	public Queue<string> ActionQueue = new Queue<string>(4);

	public Dictionary<int, HashSet<string>> FrameEventsMap = new Dictionary<int, HashSet<string>>();

	public SequencePlayOptions? PlayOptions;

	public UKuroActorStreamingHandle? ForceStreamHandle;

	public float? PreviousMotionBlur = 0f;

	public int? SubSeqLen = 0;

	public int SubSeqIndex = -2;

	public AActor? SeqMainCharacter;

	public AActor? BlendInCharacter;

	public List<AActor>? BlendInCharacters = new List<AActor>();

	public AActor? BlendOutCharacter;

	public List<AActor>? BlendOutCharacters = new List<AActor>();

	public bool? NeedsQueueLatentAction = false;

	public List<Action> LatentActions = new List<Action>();

	public int LastIndex = -2;

	public int NextIndex = -2;

	public EntityHandle? HidePlayerEntityHandle;

	public List<EntityHandle> ExtraHidePlayerEntityHandles = new List<EntityHandle>();

	public Action<bool>? FinishCallback;

	public EPlotSequenceType? Type;

	public Transform? RelativeTransform;

	public List<Transform?> CurFinalPos = new List<Transform>();

	public List<bool> IsFadeEnd = new List<bool>();

	public ELanguageAudio CurLanguageAudio;

	public float? DurationOffset = 0f;

	public ALevelSequenceActor? CurLevelSeqActor;

	public List<int> CurSubtitleStartFrames = new List<int>();

	public List<int> CurSubtitleEndFrames = new List<int>();

	public List<int> CurShotStartFrames = new List<int>();

	public List<int> CurShotEndFrames = new List<int>();

	public int? CurStartFrame = 0;

	public int? CurEndFrame = 0;

	public float? CurFrameRate = 0f;

	public int? SelectedOption = 0;

	public PlotSubtitleConfig CurSubtitle = new PlotSubtitleConfig();

	public bool NeedJumpWhenResume;

	public List<int> QteKeyFrames = new List<int>();

	public int? PauseFrame;

	public bool IsSubtitleConfigInit;

	public float DefaultGuardTime;

	public float DefaultAudioDelay;

	public float DefaultAudioTransitionDuration;

	public float? EndLeastTime;

	public bool UseRuntimeData = true;

	public bool IsSeamless;

	public HashSet<int> MuteQteList = new HashSet<int>();

	public bool IsMuteAllQte;

	public FVectorDouble HidePos = new FVectorDouble(0.0, 0.0, -999999.0);

	public float DisableMotionBlurFrame;

	public float BeginSwitchFrame;

	public bool WaitSwitchTargetVisible;

	public int SwitchTargetWaitFrame;

	public bool TwiceAnimFlag;

	public ALevelSequenceActor? AdditionSeqDirector;

	public List<FName> NpcGroupPerform = new List<FName>();

	public Dictionary<FName, NpcRelation> NpcRelationMap = new Dictionary<FName, NpcRelation>();

	public HashSet<Entity> NeedHideNpcSet = new HashSet<Entity>();

	public EntityHandle? PlotBindingVehicle;

	public bool NeedWaitSwitchSubLevelComplete;

	public bool EnablingUiBlend;

	public bool IsConstrainAspectActive;

	public bool IsStartTransformBlending;

	public float StartTransformBlendElapsed;

	public float StartTransformBlendDuration;

	public Action? StartTransformBlendCallback;

	public bool SkipUiWaiting;

	private static SequenceModel? _Instance;

	public bool IsViewTargetControl => PlayOptions?.IsViewTargetControl ?? false;

	public bool IsSubtitleUiUse => PlayOptions?.IsSubtitleUiUse ?? false;

	public bool IsWaitRenderData => PlayOptions?.IsWaitRenderData ?? false;

	public bool IsControlEntity => PlayOptions?.IsControlEntity ?? false;

	public float PlayRate => PlayOptions?.PlayRate ?? 1f;

	public bool DoNotHandlePlayerForControlEntityMode => PlayOptions?.DoNotHandlePlayerForControlEntityMode ?? false;

	public bool HasBindingEntity
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			if (SequenceData == null)
			{
				return false;
			}
			TArray<FName> 绑定角色标签 = SequenceData.绑定角色标签;
			int num = 绑定角色标签.Num();
			for (int i = 0; i < num; i++)
			{
				FName val = 绑定角色标签.Get(i);
				if (!(val == SequenceDefine.HERO_TAG) && !((object)val/*cast due to constrained. prefix*/).ToString().Contains("Perform_NPC") && !FNameUtil.IsEmpty((Nullable)val))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsEnding => State == ESequenceState.Ending;

	public bool IsPlaying => State != ESequenceState.Null;

	public bool ShouldDelayToNextFrame
	{
		get
		{
			string flowName = FlowController.Instance.GetFlowName();
			if (!string.IsNullOrEmpty(flowName) && FlowLaunchResCheckHardCodingList.TempDisableNextFrameDelay.Contains(flowName))
			{
				return false;
			}
			if (HasBindingEntity)
			{
				return true;
			}
			return false;
		}
	}

	public static SequenceModel Instance => _Instance;

	public void Reset()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		IsPaused = null;
		Config = null;
		SequenceData = null;
		BindingActorMap.Clear();
		BindingEntityMap.Clear();
		ControlEntityMap.Clear();
		FrameEvents.Clear();
		ActionQueue.Clear();
		FrameEventsMap.Clear();
		PlayOptions = null;
		PreviousMotionBlur = null;
		SubSeqLen = null;
		SubSeqIndex = -2;
		SeqMainCharacter = null;
		NeedsQueueLatentAction = null;
		CurLevelSeqActor = null;
		LatentActions.Clear();
		LastIndex = -2;
		NextIndex = -2;
		HidePlayerEntityHandle = null;
		ExtraHidePlayerEntityHandles.Clear();
		CurSubtitleStartFrames.Clear();
		CurSubtitleEndFrames.Clear();
		CurShotStartFrames.Clear();
		CurShotEndFrames.Clear();
		CurFinalPos.Clear();
		IsFadeEnd.Clear();
		CurStartFrame = null;
		CurEndFrame = null;
		CurFrameRate = null;
		SelectedOption = null;
		CurSubtitle.Clear();
		Type = null;
		RelativeTransform = null;
		CurLanguageAudio = (ELanguageAudio)0;
		NeedJumpWhenResume = false;
		AdditionSeqDirector = null;
		BlendInCharacters = new List<AActor>();
		BlendOutCharacters = new List<AActor>();
		NpcGroupPerform.Clear();
		NpcRelationMap.Clear();
		NeedHideNpcSet.Clear();
		QteKeyFrames.Clear();
		PlotBindingVehicle = null;
		NeedWaitSwitchSubLevelComplete = false;
		IsConstrainAspectActive = false;
		SkipUiWaiting = false;
		IsStartTransformBlending = false;
		StartTransformBlendElapsed = 0f;
		StartTransformBlendDuration = 0f;
		StartTransformBlendCallback = null;
		WaitSwitchTargetVisible = false;
		SwitchTargetWaitFrame = 0;
		PauseFrame = null;
		if (ForceStreamHandle != null)
		{
			ForceStreamHandle.Cancel();
			ForceStreamHandle = null;
		}
	}

	public ULevelSequence? GetCurrentSequence()
	{
		if (SubSeqIndex == -1)
		{
			return null;
		}
		if (SubSeqIndex == -2)
		{
			return null;
		}
		if (!(SubSeqIndex < SubSeqLen))
		{
			return null;
		}
		return SequenceData?.剧情资源.Get(SubSeqIndex);
	}

	public SSequencesKeyFrames? GetCurrentKeyFramesInfo()
	{
		BP_SequenceData_C? sequenceData = SequenceData;
		if (sequenceData == null || sequenceData.GeneratedData?.KeyFrames.IsValidIndex(SubSeqIndex) != true)
		{
			return null;
		}
		return SequenceData.GeneratedData.KeyFrames.Get(SubSeqIndex);
	}

	public bool IsFinish()
	{
		return SubSeqIndex == -1;
	}

	public bool WillFinish()
	{
		return NextIndex == -1;
	}

	public void QueueLatentAction(Action action)
	{
		LatentActions.Add(action);
	}

	public void RunLatentActions()
	{
		foreach (Action latentAction in LatentActions)
		{
			latentAction();
		}
		LatentActions.Clear();
	}

	public bool GetLastFadeEnd()
	{
		if (LastIndex >= 0 && IsFadeEnd.Count > LastIndex)
		{
			return IsFadeEnd[LastIndex];
		}
		return false;
	}

	public Transform? GetLastTransform()
	{
		if (LastIndex < 0 || CurFinalPos.Count <= LastIndex)
		{
			return null;
		}
		return CurFinalPos[LastIndex];
	}

	public List<ActionInfo>? GetFrameEvents(string key)
	{
		return FrameEvents.GetValueOrDefault(key);
	}

	public EPlotSequenceType? GetType()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!Type.HasValue && !UseRuntimeData)
		{
			Type = TEnumAsByte<EPlotSequenceType>.op_Implicit(SequenceData.类型);
		}
		return Type;
	}

	public bool HasSubtitle()
	{
		if (CurSubtitleStartFrames.Count != 0)
		{
			return CurSubtitleEndFrames.Count != 0;
		}
		return false;
	}

	public void AddFinalPos(Transform? trans)
	{
		if (trans == null)
		{
			CurFinalPos.Add(trans);
		}
		else if (RelativeTransform != null)
		{
			Transform val = Transform.Create();
			trans.ComposeTransforms(RelativeTransform, val);
			CurFinalPos.Add(val);
		}
		else
		{
			CurFinalPos.Add(trans);
		}
	}

	public string GetPlayerBpClass()
	{
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		TSoftClassPtr<AActor> val = ((instance == null || instance.GetPlayerGender() != EPlayerGender.Male) ? SequenceData.GeneratedData?.FemalePlayerBP : SequenceData.GeneratedData?.MalePlayerBP);
		if (val != (TSoftClassPtr<AActor>)null)
		{
			return ((FSoftObjectPtr)val).ToAssetPathName();
		}
		FlowController.Instance.LogError("GeneratedDA不存在，联系演出刷DA", default(ReadOnlySpan<(string, object)>));
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		if (instance2 != null && instance2.GetPlayerGender() == EPlayerGender.Male)
		{
			return "/Game/Aki/Character/Role/MaleM/Nanzhu/Seq/BP_Nanzhu_Seq_V2.BP_Nanzhu_Seq_V2_C";
		}
		return "/Game/Aki/Character/Role/FemaleM/Nvzhu/Seq/BP_Nvzhu_Seq_V2.BP_Nvzhu_Seq_V2_C";
	}

	public float GetCurrentPlayPosition()
	{
		if (State != ESequenceState.Playing)
		{
			return 0f;
		}
		float? num = 0f;
		ALevelSequenceActor? curLevelSeqActor = CurLevelSeqActor;
		int? num2;
		if (curLevelSeqActor == null)
		{
			num2 = null;
		}
		else
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			num2 = ((sequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
		}
		int? num3 = num2;
		if (num3.HasValue)
		{
			num += (float?)(num3 - CurStartFrame) / CurFrameRate;
		}
		return (num + DurationOffset).Value;
	}

	public List<int> GetCurKeyFrames()
	{
		if (SequenceData?.GeneratedData?.KeyFrames == null)
		{
			return new List<int>();
		}
		if (!SequenceData.GeneratedData.KeyFrames.IsValidIndex(SubSeqIndex))
		{
			return new List<int>();
		}
		return new List<int>(ObjectUtils.ueArrayToArray<int>(SequenceData.GeneratedData.KeyFrames.Get(SubSeqIndex).KeyFrames));
	}

	public static SequenceModel GetOrCreateInstance()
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
		_Instance = new SequenceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SequenceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SequenceModel()
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
	}
}
