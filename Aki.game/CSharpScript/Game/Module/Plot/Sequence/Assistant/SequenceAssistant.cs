using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class SequenceAssistant : SeqBaseAssistant
{
	private static readonly FName CONSTRAIN = new FName("bConstrainAspectRatio");

	private const int MAX_FRAME = 99999999;

	private int SeqDataLoadingId = -1;

	private TimerHandle? LastSubtitleDelay;

	private bool HasJumpToEndLoading;

	private bool IsSequencePlay;

	private Action? OnStopCallBack;

	private int AspectLoadingTime;

	private readonly HashSet<string> PauseReasonSet = new HashSet<string>();

	private bool NeedGoToNextFrameWhenResume;

	private readonly Dictionary<ULevelSequence, SubSeqInfo> SubSequenceMap = new Dictionary<ULevelSequence, SubSeqInfo>();

	private int? AcceleratingSkipTargetFrame;

	private float? AcceleratingSkipRecoverPlayRate;

	private bool IsAcceleratingSkipPaused;

	private bool IsAcceleratingSkipDelegateBound;

	private Action? AccelerateFinishCallback;

	public override void Load(Action<bool>? callback = null)
	{
		PlaySequenceData? config = Model.Config;
		if (StringUtils.IsEmpty((config != null) ? config.Path : null))
		{
			FlowController.Instance.LogError("剧情SequenceDA路径为空，检查配置", default(ReadOnlySpan<(string, object)>));
			callback(obj: false);
			return;
		}
		SeqDataLoadingId = PreloadModelNew.Instance.PlotAssetManager.GetAsset<BP_SequenceData_C>(Model.Config.Path, (Action<BP_SequenceData_C?, string>)((BP_SequenceData_C? data, string _) =>
		{
			SeqDataLoadingId = -1;
			if (!ObjectUtils.IsValid((UObject)(object)data))
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)39, "DA加载失败", default(ReadOnlySpan<(string, object)>));
				callback(obj: false);
			}
			else
			{
				Model.SequenceData = data;
				SeqDataLoadingId = -1;
				callback(obj: true);
			}
		}));
	}

	public override void PreAllPlay(Action<bool>? callback = null)
	{
		if (!Model.EndLeastTime.HasValue)
		{
			Model.EndLeastTime = PlotModel.Instance.PlotGlobalConfig.SequenceEndLeastTime;
			if ((double?)Model.EndLeastTime < 20.0 * TimeUtil.Instance.Millisecond)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("CurTime", Model.EndLeastTime);
				buffer[1] = ("MinTime", 20.0 * TimeUtil.Instance.Millisecond);
				instance.Warn((ELogModule)115, (ELogAuthor)27, "配置的最后一句话淡出时间不能小于最小时间", (ReadOnlySpan<(string, object)>)buffer);
				Model.EndLeastTime = 1f;
			}
		}
		Model.DurationOffset = 0f;
		ReadOriginTransform();
		if (Model.UseRuntimeData)
		{
			ReadFadeEndRuntime();
		}
		else
		{
			ReadFadeEnd();
		}
		if (Model.SequenceData.SaveFinalTransform)
		{
			if (Model.UseRuntimeData)
			{
				ReadFinalPositionRuntime();
			}
			else
			{
				ReadFinalPos();
			}
		}
		if (Model.Type == EPlotSequenceType.过场)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "过场生成SubSeuqenceMap", default(ReadOnlySpan<(string, object)>));
			MakeSubSequenceMap();
		}
		AspectLoadingTime = 0;
		ULevelSequence currentSequence = SequenceModel.Instance.GetCurrentSequence();
		if (CheckSequenceConstrainAspect(currentSequence))
		{
			PlotModel.Instance.LastPlotAspect = 2.38f;
		}
		else
		{
			PlotModel.Instance.LastPlotAspect = 1.77f;
		}
		if (GameSettingsManager.Instance.GetCurrentValue(EFunction.FlowAdaptation) > 0 && BlackScreenFadeController.Instance.ChangeAspect(PlotModel.Instance.LastPlotAspect))
		{
			int aspectLoadingTime = ConfigCommonParamById.GetIntConfig("BlackScreenFadeLerpFullTime") ?? 3;
			AspectLoadingTime = aspectLoadingTime;
		}
	}

	public override void PreEachPlay()
	{
		if (!ObjectUtils.IsValid((UObject)(object)Model.GetCurrentSequence()))
		{
			FlowController.Instance.LogError("剧情Sequence失效", ("index", (object)Model.SubSeqIndex));
			return;
		}
		IsSequencePlay = true;
		Reattach();
		MuteUnusedTrack();
		CreateSequencePlayer();
		SetOriginTransform();
		if (Model.UseRuntimeData)
		{
			ReadDataRuntime();
		}
		else
		{
			ReadBakedSeqFrameInfo();
		}
	}

	public void Play(Action endCallback)
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "开始播放剧情Sequence：", new ReadOnlySpan<(string, object)>(("Name", (object)Model.CurLevelSeqActor.GetSequence())));
		int aspectLoadingTime = AspectLoadingTime;
		AspectLoadingTime = 0;
		if (aspectLoadingTime > 0)
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "PlaySequence", () =>
			{
				PlaySequence(endCallback);
			}, aspectLoadingTime);
		}
		else
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "PlaySequence", null, 0f);
			PlaySequence(endCallback);
		}
	}

	private void PlaySequence(Action endCallback)
	{
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		Model.NeedsQueueLatentAction = true;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int curSubtitleStartFrame in Model.CurSubtitleStartFrames)
		{
			hashSet.Add(curSubtitleStartFrame);
		}
		foreach (int curSubtitleEndFrame in Model.CurSubtitleEndFrames)
		{
			hashSet.Add(curSubtitleEndFrame);
		}
		foreach (int qteKeyFrame in Model.QteKeyFrames)
		{
			hashSet.Add(qteKeyFrame);
		}
		foreach (int curKeyFrame in Model.GetCurKeyFrames())
		{
			hashSet.Add(curKeyFrame);
		}
		TArray<int> val = new TArray<int>();
		foreach (int item in hashSet)
		{
			val.Add(item);
		}
		((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).SetKeyFrames(ref val);
		ForceUpdateBindingMeshesBeforeFirstFrame();
		if (Model.TwiceAnimFlag)
		{
			int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("a.ParallelAnimEvaluation");
			int consoleVariableIntValue2 = UKismetSystemLibrary.GetConsoleVariableIntValue("Animation.ForbiddenEvaluateTwice");
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("a.ParallelAnimEvaluation", 0);
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("Animation.ForbiddenEvaluateTwice", 0);
			((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).Play();
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("Animation.ForbiddenEvaluateTwice", consoleVariableIntValue2);
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("a.ParallelAnimEvaluation", consoleVariableIntValue);
		}
		else
		{
			((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).Play();
		}
		SequenceController.Instance.TriggerCutChange();
		SequenceModel model = Model;
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		model.TalkNpcList = ((curLevelSeqActor != null) ? curLevelSeqActor.GetBindingByTag(SequenceDefine.TALK_NPC_TAG, true) : null);
		Model.NeedsQueueLatentAction = false;
		Model.RunLatentActions();
		Model.IsPaused = false;
		OnStopCallBack = endCallback;
		((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).OnStop.Add(endCallback);
	}

	private void ForceUpdateBindingMeshesBeforeFirstFrame()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!FlowLaunchResCheckHardCodingList.TempForceUpdateBindingMeshBeforeFirstFrame.Contains(FlowController.Instance.GetFlowName()) || Model.BindingActorMap == null || Model.BindingActorMap.Count == 0)
		{
			return;
		}
		foreach (AActor value in Model.BindingActorMap.Values)
		{
			if (!ObjectUtils.IsValid((UObject)(object)value))
			{
				continue;
			}
			TArray<UActorComponent> val = value.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
				if (val3 != null)
				{
					UAnimInstance animInstance = val3.GetAnimInstance();
					if (animInstance != null && ((UnrealObject)animInstance).IsValid() && !val3.AnimPoseTickedThisFrame())
					{
						val3.ForceUpdateAnimation(0f, false);
					}
				}
			}
		}
	}

	public override void EachStop()
	{
		SequenceController.Instance.FlushDialogueState();
		StopAcceleratingSkip();
		IsSequencePlay = false;
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).OnStop).Clear();
		OnStopCallBack = null;
		((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).ClearKeyFrames();
		Model.CurLevelSeqActor.ResetBindings();
		ActorSystem.Instance.Put("SequenceAssistant.EachStop", (AActor)(object)Model.CurLevelSeqActor, (TClearFunction)null);
		Model.CurLevelSeqActor = null;
		Model.TalkNpcList = null;
		Model.DurationOffset += (float?)(Model.CurEndFrame - Model.CurStartFrame) / Model.CurFrameRate;
		ClearFrameInfo();
	}

	public override void AllStop(Action<bool>? callback = null)
	{
	}

	public override void End()
	{
		if (SeqDataLoadingId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SeqDataLoadingId);
			SeqDataLoadingId = -1;
		}
		if (IsSequencePlay)
		{
			StopAcceleratingSkip();
			((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).OnStop).Clear();
			((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).GoToEndAndStop((EUpdatePositionMethod)0);
			Model.CurLevelSeqActor.ResetBindings();
			ActorSystem.Instance.Put("SequenceAssistant.End", (AActor)(object)Model.CurLevelSeqActor, (TClearFunction)null);
			Model.CurLevelSeqActor = null;
		}
		TimerHandle? lastSubtitleDelay = LastSubtitleDelay;
		if (lastSubtitleDelay != null)
		{
			lastSubtitleDelay.Remove();
		}
		LastSubtitleDelay = null;
		if (HasJumpToEndLoading)
		{
			HasJumpToEndLoading = false;
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.SequenceJumpToEnd, "SequenceJumpToEnd", null, 0.25f);
		}
		Model.RelativeTransform = null;
		Model.DurationOffset = 0f;
		IsSequencePlay = false;
		ClearFrameInfo();
		PauseReasonSet.Clear();
		NeedGoToNextFrameWhenResume = false;
		SubSequenceMap.Clear();
	}

	private void Reattach()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> val = new TArray<FName>();
		ULevelSequence currentSequence = Model.GetCurrentSequence();
		switch ((LoginDefine.ELoginSex)PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Sex).Value)
		{
		case LoginDefine.ELoginSex.Boy:
			val.Add(SequenceDefine.MALE_TAG);
			break;
		case LoginDefine.ELoginSex.Girl:
			val.Add(SequenceDefine.FEMALE_TAG);
			break;
		default:
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Reattach获取不到性别", default(ReadOnlySpan<(string, object)>));
			break;
		}
		val.Add(SequenceDefine.HERO_TAG);
		UKuroSequenceRuntimeFunctionLibrary.SearchAttachAndReattach((UMovieSceneSequence)(object)currentSequence, val, SequenceDefine.FREEATTACH_TAG);
		UKuroSequenceRuntimeFunctionLibrary.ResetMovieSceneCompiledData((UMovieSceneSequence)(object)currentSequence);
		TArray<UMovieSceneTrack> masterTracks = currentSequence.MovieScene.MasterTracks;
		int num = masterTracks?.Num() ?? 0;
		for (int i = 0; i < num; i++)
		{
			UMovieSceneTrack val2 = masterTracks.Get(i);
			if (!(val2 is UMovieSceneSubTrack))
			{
				continue;
			}
			TArray<UMovieSceneSection> sections = ((UMovieSceneSubTrack)val2).Sections;
			int num2 = sections?.Num() ?? 0;
			for (int j = 0; j < num2; j++)
			{
				UMovieSceneSection val3 = sections.Get(j);
				if (val3 is UMovieSceneSubSection)
				{
					UMovieSceneSection obj = ((val3 is UMovieSceneSubSection) ? val3 : null);
					UKuroSequenceRuntimeFunctionLibrary.SearchAttachAndReattach(((UMovieSceneSubSection)obj).SubSequence, val, SequenceDefine.FREEATTACH_TAG);
					UKuroSequenceRuntimeFunctionLibrary.ResetMovieSceneCompiledData(((UMovieSceneSubSection)obj).SubSequence);
				}
			}
		}
	}

	private void MuteUnusedTrack()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		ULevelSequence currentSequence = Model.GetCurrentSequence();
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Sex);
		bool flag = CheckSequenceConstrainAspect(currentSequence);
		bool flag2 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FlowAdaptation) > 0 && !SequenceModel.Instance.EnablingUiBlend;
		Model.IsConstrainAspectActive = flag & flag2;
		if (flag2)
		{
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByName((UMovieSceneSequence)(object)currentSequence, CONSTRAIN, false);
		}
		else
		{
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByName((UMovieSceneSequence)(object)currentSequence, CONSTRAIN, true);
		}
		switch ((LoginDefine.ELoginSex)numberPropById.Value)
		{
		case LoginDefine.ELoginSex.Boy:
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)currentSequence, SequenceDefine.MALE_TAG, false);
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)currentSequence, SequenceDefine.FEMALE_TAG, true);
			break;
		case LoginDefine.ELoginSex.Girl:
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)currentSequence, SequenceDefine.FEMALE_TAG, false);
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)currentSequence, SequenceDefine.MALE_TAG, true);
			break;
		default:
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "剧情Seq播放时无法获取性别", default(ReadOnlySpan<(string, object)>));
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)currentSequence, SequenceDefine.FEMALE_TAG, true);
			UKuroSequenceRuntimeFunctionLibrary.MuteTrackByTag((UMovieSceneSequence)(object)currentSequence, SequenceDefine.MALE_TAG, true);
			break;
		}
		UKuroSequenceRuntimeFunctionLibrary.ResetMovieSceneCompiledData((UMovieSceneSequence)(object)currentSequence);
		TArray<UMovieSceneTrack> masterTracks = currentSequence.MovieScene.MasterTracks;
		int num = masterTracks?.Num() ?? 0;
		for (int i = 0; i < num; i++)
		{
			UMovieSceneTrack val = masterTracks.Get(i);
			if (!(val is UMovieSceneSubTrack))
			{
				continue;
			}
			TArray<UMovieSceneSection> sections = ((UMovieSceneSubTrack)val).Sections;
			int num2 = sections?.Num() ?? 0;
			for (int j = 0; j < num2; j++)
			{
				UMovieSceneSection val2 = sections.Get(j);
				if (val2 is UMovieSceneSubSection)
				{
					UKuroSequenceRuntimeFunctionLibrary.ResetMovieSceneCompiledData(((UMovieSceneSubSection)((val2 is UMovieSceneSubSection) ? val2 : null)).SubSequence);
				}
			}
		}
	}

	private void CreateSequencePlayer()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		ULevelSequence currentSequence = Model.GetCurrentSequence();
		AActor val = ActorSystem.Instance.Spawn(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null);
		ALevelSequenceActor val2 = (ALevelSequenceActor)(object)((val is ALevelSequenceActor) ? val : null);
		FMovieSceneSequencePlaybackSettings val3 = new FMovieSceneSequencePlaybackSettings();
		val3.PlayRate = Model.PlayRate;
		val3.bDisableCameraCuts = !Model.IsViewTargetControl;
		val2.PlaybackSettings = val3;
		val2.SetSequence(currentSequence);
		Model.CurLevelSeqActor = val2;
		ULevelSequencePlayer sequencePlayer = Model.CurLevelSeqActor.SequencePlayer;
		Model.CurStartFrame = ((UMovieSceneSequencePlayer)sequencePlayer).GetStartTime().Time.FrameNumber.Value;
		Model.CurEndFrame = ((UMovieSceneSequencePlayer)sequencePlayer).GetEndTime().Time.FrameNumber.Value;
		FFrameRate frameRate = ((UMovieSceneSequencePlayer)sequencePlayer).GetFrameRate();
		Model.CurFrameRate = frameRate.Numerator / frameRate.Denominator;
		if (Model.CurStartFrame != 0)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)17, "剧情Seq开始帧不规范，编号不是0", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void ReadOriginTransform()
	{
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		if (!Model.SequenceData.是否固定起始点)
		{
			Nullable val2 = null;
			if (Model.SequenceData.IsTransformOverride)
			{
				FTransformDouble value = UKismetMathLibrary.Conv_TransformToTransformDouble(Model.SequenceData.OverrideTransform);
				val2 = value;
			}
			else if (!StringUtils.IsEmpty(Model.SequenceData.绑定起始点标签))
			{
				string 绑定起始点标签 = Model.SequenceData.绑定起始点标签;
				if (!(绑定起始点标签 == "Player"))
				{
					if (绑定起始点标签 == "SequenceCamera")
					{
						val2 = ((AActor)((Entity)CameraController.Instance.MainModel.SequenceCamera).GetComponent<SequenceCameraDisplayComponent>().CineCamera).D_GetTransform();
					}
					else
					{
						foreach (KeyValuePair<FName, EntityHandle> item in Model.BindingEntityMap)
						{
							if (item.Value.Valid && ((object)item.Key/*cast due to constrained. prefix*/).ToString() == Model.SequenceData.绑定起始点标签)
							{
								val2 = ((Entity)item.Value.Entity).GetComponent<BaseActorComponent>().ActorTransform;
								break;
							}
						}
					}
				}
				else
				{
					TsBaseCharacter? baseCharacter = Global.BaseCharacter;
					val2 = ((baseCharacter != null) ? new Nullable(((AActor)baseCharacter).D_GetTransform()) : ((Nullable)null));
				}
			}
			if (val2.HasValue)
			{
				FTransformDouble value2 = val2.Value;
				FVectorDouble location = value2.GetLocation();
				if (!location.IsZero())
				{
					val = val2;
					goto IL_0221;
				}
			}
			FlowController instance = FlowController.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("UseTransform", Model.SequenceData.IsTransformOverride);
			buffer[1] = ("UseTag", Model.SequenceData.绑定起始点标签);
			instance.LogError("需要绑定起始点的Sequence读不到坐标", buffer);
		}
		goto IL_0221;
		IL_0221:
		ULevelSequence? currentSequence = Model.GetCurrentSequence();
		FVectorDouble val3 = new FVectorDouble(0.0);
		if (currentSequence.D_GetCenterOffset(ref val3))
		{
			val3 = val3;
		}
		else
		{
			if (!val.HasValue)
			{
				return;
			}
			val3.Set(0.0, 0.0, 0.0);
		}
		Model.RelativeTransform = Transform.Create((IQuat)(object)Quat.IdentityProxy, (IVector)(object)Vector.ZeroVectorProxy, (IVector)(object)Vector.OneVectorProxy);
		if (val.HasValue)
		{
			FTransformDouble valueOrDefault = val.GetValueOrDefault();
			valueOrDefault.AddToTranslation(ref val3);
			Model.RelativeTransform.FromUeTransform(ref valueOrDefault);
		}
		else
		{
			Model.RelativeTransform.SetLocation((IVector)(object)val3);
		}
		Model.RelativeTransform.SetScale3D((IVector)(object)Vector.OneVectorProxy);
	}

	private void SetOriginTransform()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Model.CurLevelSeqActor.bOverrideInstanceData = true;
		UObject defaultInstanceData = Model.CurLevelSeqActor.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		if (Model.RelativeTransform != null)
		{
			val.TransformOrigin = Model.RelativeTransform.ToUeTransformOld();
		}
	}

	private void ClearFrameInfo()
	{
		Model.CurSubtitleStartFrames.Clear();
		Model.CurSubtitleEndFrames.Clear();
		Model.CurShotStartFrames.Clear();
		Model.CurShotEndFrames.Clear();
		Model.CurStartFrame = null;
		Model.CurEndFrame = null;
	}

	private void ReadBakedSeqFrameInfo()
	{
		SSequencesKeyFrames currentKeyFramesInfo = Model.GetCurrentKeyFramesInfo();
		TArray<int> subtitleStartFrames = currentKeyFramesInfo.SubtitleStartFrames;
		int num = subtitleStartFrames.Num();
		for (int i = 0; i < num; i++)
		{
			Model.CurSubtitleStartFrames.Add(subtitleStartFrames.Get(i));
		}
		TArray<int> subtitleEndFrames = currentKeyFramesInfo.SubtitleEndFrames;
		int num2 = subtitleEndFrames.Num();
		for (int j = 0; j < num2; j++)
		{
			Model.CurSubtitleEndFrames.Add(subtitleEndFrames.Get(j));
		}
		TArray<int> shotStartFrames = currentKeyFramesInfo.ShotStartFrames;
		int num3 = shotStartFrames.Num();
		for (int k = 0; k < num3; k++)
		{
			Model.CurShotStartFrames.Add(shotStartFrames.Get(k));
		}
		TArray<int> shotEndFrames = currentKeyFramesInfo.ShotEndFrames;
		int num4 = shotEndFrames.Num();
		for (int l = 0; l < num4; l++)
		{
			Model.CurShotEndFrames.Add(shotEndFrames.Get(l));
		}
	}

	private void ReadFadeEndRuntime()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Model.IsFadeEnd.Clear();
		BP_SequenceData_C sequenceData = Model.SequenceData;
		for (int i = 0; i < sequenceData.剧情资源.Num(); i++)
		{
			ULevelSequence val = sequenceData.剧情资源.Get(i);
			int num = UKuroSequenceRuntimeFunctionLibrary.GetPlaybackEnd((UMovieSceneSequence)(object)val) - 1;
			float num2 = GetFadeAmountAt(val, num);
			TArray<UMovieSceneTrack> val2 = UKuroSequenceRuntimeFunctionLibrary.FindMasterTracksByType((UMovieSceneSequence)(object)val, TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieSceneCinematicShotTrack.StaticClass()));
			UMovieSceneTrack val3 = ((val2.Num() > 0) ? val2.Get(0) : null);
			if (ObjectUtils.IsValid((UObject)(object)val3))
			{
				TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections((val3 is UMovieSceneSubTrack) ? val3 : null);
				if (sections.Num() > 0)
				{
					UMovieSceneSubSection val4 = null;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					for (int num6 = sections.Num() - 1; num6 >= 0; num6--)
					{
						UMovieSceneSection val5 = sections.Get(num6);
						int num7 = UKuroSequenceRuntimeFunctionLibrary.GetEndFrame(val5);
						if (num7 > num)
						{
							num7 = num;
						}
						if (num7 > num3)
						{
							val4 = (UMovieSceneSubSection)(object)((val5 is UMovieSceneSubSection) ? val5 : null);
							num5 = val4.Parameters.StartFrameOffset.Value;
							num4 = UKuroSequenceRuntimeFunctionLibrary.GetStartFrame((UMovieSceneSection)(object)val4);
							num3 = num7;
						}
					}
					UMovieSceneSequence obj = ((val4 != null) ? val4.GetSequence() : null);
					ULevelSequence val6 = (ULevelSequence)(object)((obj is ULevelSequence) ? obj : null);
					if (ObjectUtils.IsValid((UObject)(object)val6))
					{
						int playbackStart = UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)val6);
						int frameNumber = num - num4 + num5 + playbackStart;
						float fadeAmountAt = GetFadeAmountAt(val6, frameNumber);
						if (fadeAmountAt >= 0f)
						{
							num2 = fadeAmountAt;
						}
					}
				}
			}
			Model.IsFadeEnd.Add((double)num2 > 0.9);
		}
	}

	public float GetFadeAmountAt(ULevelSequence sequence, int frameNumber)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_009e: Expected Obj, but got Unknown
		TArray<UMovieSceneTrack> val = UKuroSequenceRuntimeFunctionLibrary.FindMasterTracksByType((UMovieSceneSequence)(object)sequence, TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieSceneFadeTrack.StaticClass()));
		if (val == null || val.Num() <= 0)
		{
			return -1f;
		}
		List<UMovieSceneSection> list = new List<UMovieSceneSection>();
		for (int i = 0; i < val.Num(); i++)
		{
			TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections(val.Get(i));
			for (int j = 0; j < sections.Num(); j++)
			{
				list.Add(sections.Get(j));
			}
		}
		if (list.Count == 0)
		{
			return -1f;
		}
		float result = 0f;
		FFrameTime val2 = new FFrameTime
		{
			FrameNumber = new FFrameNumber
			{
				Value = frameNumber
			}
		};
		foreach (UMovieSceneSection item in list)
		{
			UMovieSceneFadeSection val3 = (UMovieSceneFadeSection)(object)((item is UMovieSceneFadeSection) ? item : null);
			if (UKuroSequenceRuntimeFunctionLibrary.SectionContains((UMovieSceneSection)(object)val3, val2))
			{
				result = ((val3.FloatCurve.Times.Num() == 0 && !val3.FloatCurve.bHasDefaultValue) ? (-1f) : UKuroSequenceRuntimeFunctionLibrary.GetFadeAmountAt(val3, val2));
				break;
			}
		}
		return result;
	}

	private void ReadFadeEnd()
	{
		if (Model.SequenceData.GeneratedData == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "使用了最终黑幕，却没有后处理", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < Model.SequenceData.GeneratedData.IsFadeEnd.Num(); i++)
		{
			Model.IsFadeEnd.Add(Model.SequenceData.GeneratedData.IsFadeEnd.Get(i));
		}
	}

	private void ReadFinalPos()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (Model.SequenceData.GeneratedData != null)
		{
			TArray<FTransform> finalPos = Model.SequenceData.GeneratedData.FinalPos;
			int num = finalPos.Num();
			for (int i = 0; i < num; i++)
			{
				FTransform val = finalPos.Get(i);
				Rotator val2 = Rotator.Create((IRotator)(object)val.Rotator());
				Vector val3 = Vector.Create((IVector)(object)val.GetLocation());
				if (Model.GetType() == EPlotSequenceType.过场 || Model.GetType() == EPlotSequenceType.其他)
				{
					val2 = ToBlendOutActorRotator(val.Rotator());
				}
				Model.AddFinalPos(Transform.Create((IQuat)(object)val2.Quaternion((Quat)null), (IVector)(object)val3, (IVector)(object)Vector.OneVectorProxy));
			}
		}
		else
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)39, "使用了最终位置，但是没有后处理位置。", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void JumpToNextSubtitleOrChildSeq()
	{
		GoToNextSubtitleOrChildSeq(useAccelerate: false);
	}

	public void AccelerateToNextSubtitleOrChildSeq(Action finishCallback)
	{
		AccelerateFinishCallback = finishCallback;
		GoToNextSubtitleOrChildSeq(useAccelerate: true);
	}

	public void ClearAccelerateCallback()
	{
		AccelerateFinishCallback = null;
	}

	private void GoToNextSubtitleOrChildSeq(bool useAccelerate)
	{
		ITalkItem subtitles = Model.CurSubtitle.Subtitles;
		int num;
		if (useAccelerate && Model.IsControlEntity)
		{
			List<ITalkOption> list = ((subtitles != null) ? subtitles.Options : null);
			num = ((list != null && list.Count > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		if (Model.IsPaused == true)
		{
			if (flag)
			{
				StopAcceleratingSkip();
			}
			else
			{
				Model.NeedJumpWhenResume = true;
			}
			return;
		}
		Model.NeedJumpWhenResume = false;
		ULevelSequencePlayer sequencePlayer = Model.CurLevelSeqActor.SequencePlayer;
		int value = ((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value;
		int? num2 = ((flag && FlowController.Instance.FlowSequence.IsCurrentSubtitle(subtitles.Id)) ? GetOptionSubtitleTargetFrame(value) : GetNextSubtitleOrChildSeqTargetFrame(value));
		if (!num2.HasValue)
		{
			if (useAccelerate)
			{
				StopAcceleratingSkip();
			}
			return;
		}
		int value2 = num2.Value;
		if (value2 == Model.CurEndFrame)
		{
			StopAcceleratingSkip();
			JumpToSequenceEnd(value, (UMovieSceneSequencePlayer)(object)sequencePlayer);
		}
		else if (value2 > value && value2 < Model.CurEndFrame)
		{
			if (useAccelerate)
			{
				AccelerateSequenceToFrame(value, value2, (UMovieSceneSequencePlayer)(object)sequencePlayer);
				return;
			}
			StopAcceleratingSkip();
			SequenceJumpToFrame(value2, (EUpdatePositionMethod)0);
		}
		else if (useAccelerate)
		{
			StopAcceleratingSkip();
		}
	}

	private int? GetOptionSubtitleTargetFrame(int curFrame)
	{
		foreach (int curSubtitleEndFrame in Model.CurSubtitleEndFrames)
		{
			if (curSubtitleEndFrame > curFrame)
			{
				return (curSubtitleEndFrame - 1 > curFrame && curSubtitleEndFrame < Model.CurEndFrame) ? new int?(curSubtitleEndFrame - 1) : ((int?)null);
			}
		}
		return null;
	}

	private int? GetNextSubtitleOrChildSeqTargetFrame(int curFrame)
	{
		int num = 99999999;
		foreach (int curSubtitleStartFrame in Model.CurSubtitleStartFrames)
		{
			if (curSubtitleStartFrame == curFrame)
			{
				return null;
			}
			if (curSubtitleStartFrame > curFrame)
			{
				num = curSubtitleStartFrame;
				break;
			}
		}
		int val = 99999999;
		foreach (int curShotStartFrame in Model.CurShotStartFrames)
		{
			if (curShotStartFrame > curFrame)
			{
				val = curShotStartFrame;
				break;
			}
		}
		EPlotSequenceType? type = Model.GetType();
		int num2 = ((!type.HasValue || type != EPlotSequenceType.站桩) ? Math.Min(num, val) : num);
		if (num2 == 0 || num2 == 99999999 || num2 >= Model.CurEndFrame)
		{
			return Model.CurEndFrame;
		}
		return num2;
	}

	private void JumpToSequenceEnd(int curFrame, UMovieSceneSequencePlayer sequencePlayer)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		_ = Model.CurEndFrame.Value;
		if (!Model.WillFinish())
		{
			((FMulticastScriptDelegate)sequencePlayer.OnStop).Clear();
			sequencePlayer.GoToEndAndStop((EUpdatePositionMethod)0);
			if (OnStopCallBack != null)
			{
				SequenceController.Instance.FlushDialogueState();
				Model.TwiceAnimFlag = true;
				OnStopCallBack();
				Model.TwiceAnimFlag = false;
			}
		}
		else if ((float)(Model.CurEndFrame.Value - curFrame) / Model.CurFrameRate.Value > Model.EndLeastTime && !HasJumpToEndLoading)
		{
			HasJumpToEndLoading = true;
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.SequenceJumpToEnd, ELoadingPerform.CameraFade, "SequenceJumpToEnd", null, Model.EndLeastTime);
			FlowController.Instance.EnableSkip(enable: false);
			LastSubtitleDelay = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				LastSubtitleDelay = null;
				sequencePlayer.GoToEndAndStop((EUpdatePositionMethod)0);
			}), Model.EndLeastTime.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
	}

	private void AccelerateSequenceToFrame(int curFrame, int targetFrame, UMovieSceneSequencePlayer sequencePlayer)
	{
		float valueOrDefault = AcceleratingSkipRecoverPlayRate.GetValueOrDefault();
		if (!AcceleratingSkipRecoverPlayRate.HasValue)
		{
			valueOrDefault = sequencePlayer.GetPlayRate();
			AcceleratingSkipRecoverPlayRate = valueOrDefault;
		}
		AcceleratingSkipTargetFrame = targetFrame;
		IsAcceleratingSkipPaused = false;
		AddAcceleratingSkipDelegates(sequencePlayer);
		float playRate = AcceleratingSkipRecoverPlayRate.Value * PlotModel.Instance.PlotGlobalConfig.EntitySequenceAccelerateRate;
		sequencePlayer.SetPlayRate(playRate);
		sequencePlayer.PlayTo(CreatePlaybackParams(targetFrame, (EUpdatePositionMethod)0));
	}

	private void OnAcceleratingSkipPause()
	{
		int? acceleratingSkipTargetFrame = AcceleratingSkipTargetFrame;
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		ULevelSequencePlayer val = ((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null);
		if (!acceleratingSkipTargetFrame.HasValue || Model.State != ESequenceState.Playing || val == null)
		{
			return;
		}
		int value = ((UMovieSceneSequencePlayer)val).GetCurrentTime().Time.FrameNumber.Value;
		if (!IsAcceleratingSkipPaused)
		{
			if (value < acceleratingSkipTargetFrame.Value)
			{
				PauseAcceleratingSkip();
				return;
			}
			StopAcceleratingSkip();
			((UMovieSceneSequencePlayer)val).Play();
		}
	}

	private void OnAcceleratingSkipPlay()
	{
		if (IsAcceleratingSkipPaused && Model.IsPaused != true)
		{
			ResumeAcceleratingSkip();
		}
	}

	private void AddAcceleratingSkipDelegates(UMovieSceneSequencePlayer sequencePlayer)
	{
		if (!IsAcceleratingSkipDelegateBound)
		{
			IsAcceleratingSkipDelegateBound = true;
			sequencePlayer.OnPause.Add((Action)OnAcceleratingSkipPause);
			sequencePlayer.OnPlay.Add((Action)OnAcceleratingSkipPlay);
		}
	}

	private void RemoveAcceleratingSkipDelegates()
	{
		if (IsAcceleratingSkipDelegateBound)
		{
			ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
			ULevelSequencePlayer obj = ((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null);
			if (obj != null)
			{
				((UMovieSceneSequencePlayer)obj).OnPause.Remove((Action)OnAcceleratingSkipPause);
			}
			if (obj != null)
			{
				((UMovieSceneSequencePlayer)obj).OnPlay.Remove((Action)OnAcceleratingSkipPlay);
			}
			IsAcceleratingSkipDelegateBound = false;
		}
	}

	private void StopAcceleratingSkip()
	{
		float? acceleratingSkipRecoverPlayRate = AcceleratingSkipRecoverPlayRate;
		AcceleratingSkipTargetFrame = null;
		AcceleratingSkipRecoverPlayRate = null;
		IsAcceleratingSkipPaused = false;
		AccelerateFinishCallback?.Invoke();
		AccelerateFinishCallback = null;
		RemoveAcceleratingSkipDelegates();
		if (!acceleratingSkipRecoverPlayRate.HasValue)
		{
			return;
		}
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(acceleratingSkipRecoverPlayRate.Value);
			}
		}
	}

	private void PauseAcceleratingSkip()
	{
		float? acceleratingSkipRecoverPlayRate = AcceleratingSkipRecoverPlayRate;
		if (!AcceleratingSkipTargetFrame.HasValue || !acceleratingSkipRecoverPlayRate.HasValue)
		{
			return;
		}
		IsAcceleratingSkipPaused = true;
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(acceleratingSkipRecoverPlayRate.Value);
			}
		}
	}

	private void ResumeAcceleratingSkip()
	{
		int? acceleratingSkipTargetFrame = AcceleratingSkipTargetFrame;
		float? acceleratingSkipRecoverPlayRate = AcceleratingSkipRecoverPlayRate;
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		ULevelSequencePlayer val = ((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null);
		if (acceleratingSkipTargetFrame.HasValue && acceleratingSkipRecoverPlayRate.HasValue && val != null)
		{
			if (((UMovieSceneSequencePlayer)val).GetCurrentTime().Time.FrameNumber.Value >= acceleratingSkipTargetFrame.Value)
			{
				StopAcceleratingSkip();
				return;
			}
			IsAcceleratingSkipPaused = false;
			((UMovieSceneSequencePlayer)val).SetPlayRate(acceleratingSkipRecoverPlayRate.Value * PlotModel.Instance.PlotGlobalConfig.EntitySequenceAccelerateRate);
			((UMovieSceneSequencePlayer)val).PlayTo(CreatePlaybackParams(acceleratingSkipTargetFrame.Value, (EUpdatePositionMethod)0));
		}
	}

	private void SequenceJumpToFrame(int targetFrame, EUpdatePositionMethod updatePositionMethod = (EUpdatePositionMethod)0, bool noEval = true)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (Model.State == ESequenceState.Playing)
		{
			if (noEval)
			{
				((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).SetPlaybackPositionWithNoEval(CreatePlaybackParams(targetFrame, updatePositionMethod));
				return;
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
			((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).SetPlaybackPosition(CreatePlaybackParams(targetFrame, updatePositionMethod));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
		}
	}

	private FMovieSceneSequencePlaybackParams CreatePlaybackParams(int targetFrame, EUpdatePositionMethod updatePositionMethod = (EUpdatePositionMethod)0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		FFrameNumber frameNumber = new FFrameNumber
		{
			Value = targetFrame
		};
		FFrameTime frame = new FFrameTime
		{
			FrameNumber = frameNumber
		};
		return new FMovieSceneSequencePlaybackParams
		{
			Frame = frame,
			PositionType = (EMovieScenePositionType)0,
			UpdateMethod = updatePositionMethod
		};
	}

	public void PauseSequence(string? reason = null)
	{
		if (Model.State != ESequenceState.Playing)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "剧情Sequence未开始播放", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).IsPlaying())
		{
			PauseAcceleratingSkip();
			((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).PauseOnNextFrame();
		}
		Model.PauseFrame = ((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).GetCurrentTime().Time.FrameNumber.Value;
		Model.IsPaused = true;
		if (reason != null)
		{
			PauseReasonSet.Add(reason);
		}
	}

	public void ResumeSequence(string? reason = null, bool? goToNextFrame = null)
	{
		if (Model.State != ESequenceState.Playing)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "剧情Sequence未开始播放", default(ReadOnlySpan<(string, object)>));
			return;
		}
		NeedGoToNextFrameWhenResume = NeedGoToNextFrameWhenResume || goToNextFrame == true;
		if (reason != null)
		{
			PauseReasonSet.Remove(reason);
		}
		if (PauseReasonSet.Count > 0)
		{
			return;
		}
		bool needGoToNextFrameWhenResume = NeedGoToNextFrameWhenResume;
		NeedGoToNextFrameWhenResume = false;
		if (((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).IsPaused())
		{
			((UMovieSceneSequencePlayer)Model.CurLevelSeqActor.SequencePlayer).Play();
		}
		Model.IsPaused = false;
		if (Model.NeedJumpWhenResume)
		{
			GoToNextSubtitleOrChildSeq(useAccelerate: false);
		}
		else
		{
			if (needGoToNextFrameWhenResume && Model.PauseFrame.HasValue)
			{
				SequenceJumpToFrame(Model.PauseFrame.Value + 1, (EUpdatePositionMethod)0, noEval: false);
			}
			ResumeAcceleratingSkip();
		}
		Model.PauseFrame = null;
	}

	private void ReadDataRuntime()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		ULevelSequence val = Model.SequenceData.剧情资源.Get(Model.SubSeqIndex);
		TArray<UMovieSceneTrack> masterTracks = val.MovieScene.MasterTracks;
		int num = masterTracks?.Num() ?? 0;
		FFrameRate tickResolution = val.MovieScene.TickResolution;
		FFrameRate displayRate = val.MovieScene.DisplayRate;
		float num2 = 1f * (float)(displayRate.Denominator * tickResolution.Numerator) / (float)(displayRate.Numerator * tickResolution.Denominator);
		for (int i = 0; i < num; i++)
		{
			UMovieSceneTrack val2 = masterTracks.Get(i);
			if (val2.bIsEvalDisabled)
			{
				continue;
			}
			if (val2 is UMovieSceneDialogueTrack)
			{
				TArray<UMovieSceneSection> sections = ((UMovieSceneDialogueTrack)val2).Sections;
				int num3 = sections?.Num() ?? 0;
				for (int j = 0; j < num3; j++)
				{
					UMovieSceneSection val3 = sections.Get(j);
					if (val3 is UMovieSceneDialogueSection)
					{
						UMovieSceneDialogueSection val4 = (UMovieSceneDialogueSection)(object)((val3 is UMovieSceneDialogueSection) ? val3 : null);
						Model.CurSubtitleStartFrames.Add((int)((float)((UMovieSceneSection)val4).GetStartFrame().Value.Value / num2));
						Model.CurSubtitleEndFrames.Add((int)((float)((UMovieSceneSection)val4).GetEndFrame().Value.Value / num2));
					}
				}
			}
			else if (val2 is UMovieSceneDialogueStateTrack)
			{
				if (val2.bIsEvalDisabled)
				{
					continue;
				}
				TArray<UMovieSceneSection> sections2 = ((UMovieSceneDialogueStateTrack)val2).Sections;
				int num4 = sections2?.Num() ?? 0;
				for (int k = 0; k < num4; k++)
				{
					UMovieSceneSection val5 = sections2.Get(k);
					if (val5 is UMovieSceneDialogueStateSection)
					{
						UMovieSceneDialogueStateSection val6 = (UMovieSceneDialogueStateSection)(object)((val5 is UMovieSceneDialogueStateSection) ? val5 : null);
						if ((int)val6.SectionData.State == 0)
						{
							Model.CurSubtitleStartFrames.Add((int)((float)((UMovieSceneSection)val6).GetStartFrame().Value.Value / num2));
							Model.CurSubtitleEndFrames.Add((int)((float)((UMovieSceneSection)val6).GetEndFrame().Value.Value / num2));
						}
					}
				}
			}
			else if (val2 is UMovieSceneSubTrack)
			{
				TArray<UMovieSceneSection> sections3 = ((UMovieSceneSubTrack)val2).Sections;
				int num5 = sections3?.Num() ?? 0;
				for (int l = 0; l < num5; l++)
				{
					UMovieSceneSection val7 = sections3.Get(l);
					if (val7 is UMovieSceneSubSection)
					{
						UMovieSceneSubSection val8 = (UMovieSceneSubSection)(object)((val7 is UMovieSceneSubSection) ? val7 : null);
						Model.CurShotStartFrames.Add((int)((float)((UMovieSceneSection)val8).GetStartFrame().Value.Value / num2));
						Model.CurShotEndFrames.Add((int)((float)((UMovieSceneSection)val8).GetEndFrame().Value.Value / num2));
					}
				}
			}
			else
			{
				if (!(val2 is UMovieSceneQteTrack))
				{
					continue;
				}
				TArray<UMovieSceneSection> sections4 = ((UMovieSceneQteTrack)val2).Sections;
				int num6 = sections4.Num();
				for (int m = 0; m < num6; m++)
				{
					UMovieSceneSection val9 = sections4.Get(m);
					if (val9 == null)
					{
						continue;
					}
					if (val9 is UMovieSceneQteSection)
					{
						UMovieSceneQteSection val10 = (UMovieSceneQteSection)(object)((val9 is UMovieSceneQteSection) ? val9 : null);
						Model.QteKeyFrames.Add((int)((float)((UMovieSceneSection)val10).GetStartFrame().Value.Value / num2));
					}
					else if (val9 is UMovieSceneQteTriggerSection)
					{
						TArray<FFrameNumber> keyTimes = ((UMovieSceneQteTriggerSection)val9).DataChannel.KeyTimes;
						int num7 = keyTimes.Num();
						for (int n = 0; n < num7; n++)
						{
							FFrameNumber val11 = keyTimes.Get(n);
							Model.QteKeyFrames.Add((int)((float)val11.Value / num2));
						}
					}
				}
			}
		}
		if (Model.GetType() == EPlotSequenceType.站桩)
		{
			Model.CurShotStartFrames.Clear();
			Model.CurShotEndFrames.Clear();
			List<int> shotSectionFrames = GetShotSectionFrames(val);
			Model.CurShotStartFrames.Add(0);
			if (shotSectionFrames != null)
			{
				foreach (int item in shotSectionFrames)
				{
					Model.CurShotStartFrames.Add(item);
				}
			}
			Model.CurShotStartFrames.RemoveAt(Model.CurShotStartFrames.Count - 1);
			if (shotSectionFrames != null)
			{
				foreach (int item2 in shotSectionFrames)
				{
					Model.CurShotEndFrames.Add(item2);
				}
			}
		}
		Model.CurSubtitleStartFrames.Sort((int a, int b) => a - b);
		Model.CurSubtitleEndFrames.Sort((int a, int b) => a - b);
		Model.CurShotStartFrames.Sort((int a, int b) => a - b);
		Model.CurShotEndFrames.Sort((int a, int b) => a - b);
		Model.QteKeyFrames.Sort((int a, int b) => a - b);
	}

	private List<int>? GetShotSectionFrames(ULevelSequence inSeq)
	{
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (!ObjectUtils.IsValid((UObject)(object)inSeq))
		{
			return null;
		}
		UMovieSceneSubTrack val = null;
		TArray<UMovieSceneTrack> masterTracks = UKuroSequenceRuntimeFunctionLibrary.GetMasterTracks((UMovieSceneSequence)(object)inSeq);
		for (int i = 0; i < masterTracks.Num(); i++)
		{
			UMovieSceneTrack val2 = masterTracks.Get(i);
			if (val2 is UMovieSceneSubTrack)
			{
				val = (UMovieSceneSubTrack)(object)((val2 is UMovieSceneSubTrack) ? val2 : null);
				break;
			}
		}
		if (val == null)
		{
			return null;
		}
		TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections((UMovieSceneTrack)(object)val);
		for (int j = 0; j < sections.Num(); j++)
		{
			UMovieSceneSection val3 = sections.Get(j);
			UMovieSceneSection obj = ((val3 is UMovieSceneSubSection) ? val3 : null);
			UMovieSceneSequence sequence = ((UMovieSceneSubSection)obj).GetSequence();
			ULevelSequence val4 = (ULevelSequence)(object)((sequence is ULevelSequence) ? sequence : null);
			int value = obj.GetStartFrame().Value.Value;
			int value2 = obj.GetEndFrame().Value.Value;
			int value3 = ((UMovieSceneSubSection)obj).Parameters.StartFrameOffset.Value;
			TArray<FSequencerBindingRuntimeProxy> spawnables = UKuroSequenceRuntimeFunctionLibrary.GetSpawnables((UMovieSceneSequence)(object)val4);
			for (int k = 0; k < spawnables.Num(); k++)
			{
				FSequencerBindingRuntimeProxy val5 = spawnables.Get(k);
				UObject objectTemplate = UKuroSequenceRuntimeFunctionLibrary.GetObjectTemplate(ref val5);
				if (objectTemplate == null)
				{
					string item = null;
					TArray<FMovieSceneSpawnable> spawnables2 = val4.MovieScene.Spawnables;
					for (int l = 0; l < spawnables2.Num(); l++)
					{
						FMovieSceneSpawnable val6 = spawnables2.Get(l);
						if (((object)val6.Guid/*cast due to constrained. prefix*/).ToString() == ((object)val5.BindingID/*cast due to constrained. prefix*/).ToString())
						{
							item = val6.Name;
							break;
						}
					}
					FlowController instance = FlowController.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Id", val5.BindingID);
					buffer[1] = ("Name", item);
					instance.LogError("Seq内存在IsEditorOnly", buffer);
				}
				else
				{
					if (!(((UnrealUObject)objectTemplate).GetClass() == ACineCameraActor.StaticClass()))
					{
						continue;
					}
					TArray<UMovieSceneTrack> tracks = UKuroSequenceRuntimeFunctionLibrary.GetTracks(ref val5);
					for (int m = 0; m < tracks.Num(); m++)
					{
						UMovieSceneTrack val7 = tracks.Get(m);
						if (!(((UnrealUObject)val7).GetClass() == UMovieScene3DTransformTrack.StaticClass()))
						{
							continue;
						}
						TArray<UMovieSceneSection> sections2 = UKuroSequenceRuntimeFunctionLibrary.GetSections(val7);
						for (int n = 0; n < sections2.Num(); n++)
						{
							int num = sections2.Get(n).GetEndFrame().Value.Value - value3 + value - UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)val4);
							if (num > value && num <= value2)
							{
								list.Add(num);
							}
							else if (num > value2)
							{
								list.Add(value2);
							}
						}
						break;
					}
					break;
				}
			}
		}
		list.Sort((int a, int b) => a - b);
		return list;
	}

	private static Rotator ToBlendOutActorRotator(FRotator seqRotator)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return Rotator.Create((IRotator)(object)UKismetMathLibrary.ComposeRotators(new FRotator(0f, 90f, 0f), seqRotator));
	}

	private void ReadFinalPositionRuntime()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		BP_SequenceData_C sequenceData = Model.SequenceData;
		string flowName = FlowController.Instance.GetFlowName();
		Nullable val = null;
		if (!string.IsNullOrEmpty(flowName) && FlowLaunchResCheckHardCodingList.TempReadFinalPosByGenderTag.Contains(flowName))
		{
			switch (PlayerInfoModel.Instance.GetPlayerGender())
			{
			case EPlayerGender.Male:
				val = SequenceDefine.MALE_TAG;
				break;
			case EPlayerGender.Female:
				val = SequenceDefine.FEMALE_TAG;
				break;
			}
		}
		for (int i = 0; i < sequenceData.剧情资源.Num(); i++)
		{
			ULevelSequence val2 = sequenceData.剧情资源.Get(i);
			Nullable val3 = null;
			BP_SequenceData_Generated_C? generatedData = sequenceData.GeneratedData;
			if (generatedData != null && generatedData.IsCustomizedFinalPos)
			{
				val3 = GetFinalPosition(val2, SequenceDefine.FINAL_POS_TAG);
			}
			else
			{
				if (val.HasValue)
				{
					val3 = GetFinalPosition(val2, val.Value);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("index", i);
					buffer[1] = ("tag", val.Value);
					buffer[2] = ("found", val3.HasValue);
					instance.Info((ELogModule)115, (ELogAuthor)75, "[ReadFinalPositionRuntime] 按性别Tag提取最终坐标", (ReadOnlySpan<(string, object)>)buffer);
				}
				Nullable val4 = val3;
				if (!val4.HasValue)
				{
					val3 = GetFinalPosition(val2, FNameUtil.IsNothing(sequenceData.GeneratedData?.BlendOutTag) ? SequenceDefine.HERO_TAG : sequenceData.GeneratedData.BlendOutTag);
				}
			}
			if (!val3.HasValue)
			{
				Model.CurFinalPos.Add(null);
				continue;
			}
			FTransform value = val3.Value;
			Rotator val5 = Rotator.Create((IRotator)(object)value.Rotator());
			value = val3.Value;
			Vector val6 = Vector.Create((IVector)(object)value.GetLocation());
			if (sequenceData.类型 == TEnumAsByte<EPlotSequenceType>.op_Implicit(EPlotSequenceType.过场) || sequenceData.类型 == TEnumAsByte<EPlotSequenceType>.op_Implicit(EPlotSequenceType.其他))
			{
				value = val3.Value;
				val5 = ToBlendOutActorRotator(value.Rotator());
			}
			if (val6.IsNearlyZero(9.999999747378752E-05))
			{
				FlowController.Instance.LogError("Seq最终位置提取到0点坐标", ("name", (object)val2));
			}
			Transform trans = Transform.Create((IQuat)(object)val5.Quaternion((Quat)null), (IVector)(object)val6, (IVector)(object)Vector.OneVectorProxy);
			Model.AddFinalPos(trans);
		}
	}

	public Nullable GetFinalPosition(ULevelSequence sequence, FName targetTag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_001d: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		FFrameTime val = new FFrameTime
		{
			FrameNumber = new FFrameNumber
			{
				Value = UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)sequence)
			}
		};
		FFrameTime val2 = new FFrameTime
		{
			FrameNumber = new FFrameNumber
			{
				Value = UKuroSequenceRuntimeFunctionLibrary.GetPlaybackEnd((UMovieSceneSequence)(object)sequence) - 1
			}
		};
		Transform val3 = Transform.Create();
		if (GetSequenceLastTransform(sequence, targetTag, val, val2, val3))
		{
			return val3.ToUeTransformOld();
		}
		TArray<UMovieSceneTrack> val4 = UKuroSequenceRuntimeFunctionLibrary.FindMasterTracksByType((UMovieSceneSequence)(object)sequence, TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieSceneCinematicShotTrack.StaticClass()));
		UMovieSceneTrack val5 = ((val4.Num() > 0) ? val4.Get(0) : null);
		if (!ObjectUtils.IsValid((UObject)(object)val5))
		{
			return null;
		}
		TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections(val5);
		int num = sections.Num();
		List<UMovieSceneCinematicShotSection> list = new List<UMovieSceneCinematicShotSection>();
		for (int i = 0; i < num; i++)
		{
			UMovieSceneSection val6 = sections.Get(i);
			UMovieSceneCinematicShotSection val7 = (UMovieSceneCinematicShotSection)(object)((val6 is UMovieSceneCinematicShotSection) ? val6 : null);
			UMovieSceneSequence sequence2 = ((UMovieSceneSubSection)val7).GetSequence();
			if (!ObjectUtils.IsValid((UObject)(object)sequence2))
			{
				continue;
			}
			FGuid guid = sequence2.FindBindingByTag(targetTag).Guid;
			if (guid.IsValid())
			{
				int value = ((UMovieSceneSection)val7).GetStartFrame().Value.Value;
				int value2 = ((UMovieSceneSection)val7).GetEndFrame().Value.Value;
				if (value <= val2.FrameNumber.Value && value2 > val.FrameNumber.Value)
				{
					list.Add(val7);
				}
			}
		}
		list.Sort((UMovieSceneCinematicShotSection a, UMovieSceneCinematicShotSection b) => ((UMovieSceneSection)b).GetEndFrame().Value.Value - ((UMovieSceneSection)a).GetEndFrame().Value.Value);
		FFrameTime val8 = new FFrameTime();
		FFrameTime val9 = new FFrameTime();
		foreach (UMovieSceneCinematicShotSection item in list)
		{
			UMovieSceneSequence sequence3 = ((UMovieSceneSubSection)item).GetSequence();
			ULevelSequence val10 = (ULevelSequence)(object)((sequence3 is ULevelSequence) ? sequence3 : null);
			int num2 = ((UKuroSequenceRuntimeFunctionLibrary.GetStartFrame((UMovieSceneSection)(object)item) < val.FrameNumber.Value) ? (val.FrameNumber.Value - UKuroSequenceRuntimeFunctionLibrary.GetStartFrame((UMovieSceneSection)(object)item)) : 0);
			int value3 = ((UMovieSceneSubSection)item).Parameters.StartFrameOffset.Value + UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)val10) + num2;
			int num3 = ((UKuroSequenceRuntimeFunctionLibrary.GetEndFrame((UMovieSceneSection)(object)item) - 1 > val2.FrameNumber.Value) ? (val2.FrameNumber.Value - UKuroSequenceRuntimeFunctionLibrary.GetStartFrame((UMovieSceneSection)(object)item)) : (UKuroSequenceRuntimeFunctionLibrary.GetEndFrame((UMovieSceneSection)(object)item) - UKuroSequenceRuntimeFunctionLibrary.GetStartFrame((UMovieSceneSection)(object)item) - 1));
			int value4 = ((UMovieSceneSubSection)item).Parameters.StartFrameOffset.Value + UKuroSequenceRuntimeFunctionLibrary.GetPlaybackStart((UMovieSceneSequence)(object)val10) + num3;
			val8.FrameNumber.Value = value3;
			val9.FrameNumber.Value = value4;
			if (GetSequenceLastTransform(val10, targetTag, val8, val9, val3))
			{
				return val3.ToUeTransformOld();
			}
		}
		return null;
	}

	public bool GetSequenceLastTransform(ULevelSequence sequence, FName tag, FFrameTime beginFrame, FFrameTime endFrame, Transform outTransform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_013b: Expected Obj, but got Unknown
		TArray<FMovieSceneObjectBindingID> val = ((UMovieSceneSequence)sequence).FindBindingsByTag(tag);
		FSequencerBindingRuntimeProxy val2 = null;
		for (int i = 0; i < val.Num(); i++)
		{
			FMovieSceneObjectBindingID val3 = val.Get(i);
			val2 = UKuroSequenceRuntimeFunctionLibrary.FindBindingById((UMovieSceneSequence)(object)sequence, val3.Guid);
			FGuid bindingID = val2.BindingID;
			if (bindingID.IsValid())
			{
				break;
			}
			val2 = null;
		}
		if ((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		TArray<UMovieSceneTrack> val4 = UKuroSequenceRuntimeFunctionLibrary.FindTracksByType(ref val2, TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieScene3DTransformTrack.StaticClass()));
		if (val4.Num() != 1)
		{
			return false;
		}
		FFrameTime val5 = null;
		UMovieSceneTrack val6 = val4.Get(0);
		TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections(val6);
		for (int j = 0; j < sections.Num(); j++)
		{
			UMovieSceneSection val7 = sections.Get(j);
			UMovieScene3DTransformSection val8 = (UMovieScene3DTransformSection)(object)((val7 is UMovieScene3DTransformSection) ? val7 : null);
			if (UKuroSequenceRuntimeFunctionLibrary.SectionContains((UMovieSceneSection)(object)val8, endFrame))
			{
				val5 = endFrame;
				break;
			}
			FFrameNumberRangeBound endFrame2 = ((UMovieSceneSection)val8).GetEndFrame();
			FFrameNumberRangeBound startFrame = ((UMovieSceneSection)val8).GetStartFrame();
			if (!(endFrame2.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)2)) && endFrame2.Value.Value > beginFrame.FrameNumber.Value && startFrame.Value.Value <= endFrame.FrameNumber.Value)
			{
				if ((UnrealScriptStructProxy)(object)val5 == (UnrealScriptStructProxy)null)
				{
					val5 = new FFrameTime
					{
						FrameNumber = new FFrameNumber
						{
							Value = endFrame2.Value.Value - 1
						}
					};
				}
				else if (endFrame2.Value.Value - 1 > val5.FrameNumber.Value)
				{
					val5.FrameNumber.Value = endFrame2.Value.Value - 1;
				}
			}
		}
		if ((UnrealScriptStructProxy)(object)val5 != (UnrealScriptStructProxy)null)
		{
			FTransform frameTransform = UKuroSequenceRuntimeFunctionLibrary.GetFrameTransform(val6, val5);
			outTransform.FromUeTransform(ref frameTransform);
			return true;
		}
		return false;
	}

	private bool CheckSequenceConstrainAspect(ULevelSequence? levelSequence)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (levelSequence == null)
		{
			return false;
		}
		TArray<UMovieSceneTrack> val = UKuroSequenceRuntimeFunctionLibrary.FindMasterTracksByType((UMovieSceneSequence)(object)levelSequence, TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieSceneCinematicShotTrack.StaticClass()));
		UMovieSceneTrack val2 = ((val != null && val.Num() > 0) ? val.Get(0) : null);
		if (!ObjectUtils.IsValid((UObject)(object)val2))
		{
			return false;
		}
		TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections(val2);
		int num = sections.Num();
		List<UMovieSceneCinematicShotSection> list = new List<UMovieSceneCinematicShotSection>();
		for (int i = 0; i < num; i++)
		{
			UMovieSceneSection val3 = sections.Get(i);
			UMovieSceneCinematicShotSection item = (UMovieSceneCinematicShotSection)(object)((val3 is UMovieSceneCinematicShotSection) ? val3 : null);
			list.Add(item);
		}
		ULevelSequence val4 = null;
		foreach (UMovieSceneCinematicShotSection item2 in list)
		{
			UMovieSceneSequence sequence = ((UMovieSceneSubSection)item2).GetSequence();
			val4 = (ULevelSequence)(object)((sequence is ULevelSequence) ? sequence : null);
		}
		if (val4 == null)
		{
			return false;
		}
		FMovieSceneBinding val5 = FindChildBindingByFatherTag(val4, SequenceDefine.CAMERA_TAG);
		if ((UnrealScriptStructProxy)(object)val5 == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		bool result = false;
		TArray<UMovieSceneTrack> tracks = val5.Tracks;
		for (int j = 0; j < tracks.Num(); j++)
		{
			UMovieSceneTrack val6 = tracks.Get(j);
			if (!(val6 is UMovieSceneBoolTrack))
			{
				continue;
			}
			UMovieSceneBoolTrack val7 = (UMovieSceneBoolTrack)(object)((val6 is UMovieSceneBoolTrack) ? val6 : null);
			if (val7 == null)
			{
				continue;
			}
			result = false;
			for (int k = 0; k < ((UMovieScenePropertyTrack)val7).Sections.Num(); k++)
			{
				UMovieSceneSection val8 = ((UMovieScenePropertyTrack)val7).Sections.Get(k);
				if (val8 == null)
				{
					continue;
				}
				UMovieSceneBoolSection val9 = (UMovieSceneBoolSection)(object)((val8 is UMovieSceneBoolSection) ? val8 : null);
				if (val9 == null)
				{
					continue;
				}
				FMovieSceneBoolChannel boolCurve = val9.BoolCurve;
				if (boolCurve != null && boolCurve.bHasDefaultValue)
				{
					FMovieSceneBoolChannel boolCurve2 = val9.BoolCurve;
					result = boolCurve2 != null && boolCurve2.DefaultValue;
					continue;
				}
				result = true;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					FMovieSceneBoolChannel boolCurve3 = val9.BoolCurve;
					if (!(num3 < ((boolCurve3 != null) ? new int?(boolCurve3.Values.Num()) : ((int?)null))))
					{
						break;
					}
					FMovieSceneBoolChannel boolCurve4 = val9.BoolCurve;
					if (boolCurve4 != null && !boolCurve4.Values.Get(num2))
					{
						result = false;
						break;
					}
					num2++;
				}
			}
			break;
		}
		return result;
	}

	private FMovieSceneBinding? FindChildBindingByFatherTag(ULevelSequence levelSequence, FName tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		TArray<FMovieSceneSpawnable> spawnables = levelSequence.MovieScene.Spawnables;
		int num = spawnables.Num();
		List<FMovieSceneBinding> list = FindObjectBindingByTag(levelSequence, tag);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		FMovieSceneSpawnable val = null;
		for (int i = 0; i < num; i++)
		{
			if (CompareGuid(spawnables.Get(i).Guid, list[0].ObjectGuid))
			{
				val = spawnables.Get(i);
				break;
			}
		}
		if ((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		TArray<FMovieScenePossessable> possessables = levelSequence.MovieScene.Possessables;
		FMovieScenePossessable val2 = null;
		for (int j = 0; j < possessables.Num(); j++)
		{
			FMovieScenePossessable val3 = possessables.Get(j);
			if (CompareGuid(val3.ParentGuid, val.Guid))
			{
				val2 = val3;
				break;
			}
		}
		if ((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return FindGuidInBinding(levelSequence, val2.Guid);
	}

	private FMovieSceneBinding? FindGuidInBinding(ULevelSequence levelSequence, FGuid a)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		TArray<FMovieSceneBinding> objectBindings = levelSequence.MovieScene.ObjectBindings;
		FMovieSceneBinding result = null;
		for (int i = 0; i < objectBindings.Num(); i++)
		{
			FMovieSceneBinding val = objectBindings.Get(i);
			if (CompareGuid(a, val.ObjectGuid))
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private List<FMovieSceneBinding>? FindObjectBindingByTag(ULevelSequence levelSequence, FName tag)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		FMovieSceneObjectBindingIDs val = default;
		levelSequence.MovieScene.BindingGroups.TryGetValue(tag, ref val);
		List<FMovieSceneBinding> list = new List<FMovieSceneBinding>();
		if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
		{
			TArray<FMovieSceneObjectBindingID> iDs = val.IDs;
			int num = iDs?.Num() ?? 0;
			for (int i = 0; i < num; i++)
			{
				FMovieSceneObjectBindingID val2 = iDs.Get(i);
				TArray<FMovieSceneBinding> objectBindings = levelSequence.MovieScene.ObjectBindings;
				int num2 = objectBindings.Num();
				for (int j = 0; j < num2; j++)
				{
					FMovieSceneBinding val3 = objectBindings.Get(j);
					if (CompareGuid(val3.ObjectGuid, val2.Guid))
					{
						list.Add(val3);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	private bool CompareGuid(FGuid a, FGuid b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (a.A == b.A && a.B == b.B && a.C == b.C)
		{
			return a.D == b.D;
		}
		return false;
	}

	public override void LoadNecessaryData(Action? callback = null)
	{
		SeqDataLoadingId = ResourceSystem.Instance.LoadAsync<BP_SequenceData_C>(Model.Config.Path, (Action<BP_SequenceData_C, string>)((BP_SequenceData_C? data, string _) =>
		{
			SeqDataLoadingId = -1;
			if (!ObjectUtils.IsValid((UObject)(object)data))
			{
				callback?.Invoke();
			}
			else
			{
				Model.SequenceData = data;
				SeqDataLoadingId = -1;
				Model.SubSeqLen = Model.SequenceData.剧情资源.Num();
				Model.LastIndex = 0;
				Model.SubSeqIndex = 0;
				Model.NextIndex = 0;
				ReadOriginTransform();
				if (Model.UseRuntimeData)
				{
					ReadFadeEndRuntime();
				}
				else
				{
					ReadFadeEnd();
				}
				if (Model.SequenceData.SaveFinalTransform)
				{
					if (Model.UseRuntimeData)
					{
						ReadFinalPositionRuntime();
					}
					else
					{
						ReadFinalPos();
					}
				}
				if (Model.Type == EPlotSequenceType.过场)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "过场生成SubSeuqenceMap", default(ReadOnlySpan<(string, object)>));
					MakeSubSequenceMap();
				}
				callback?.Invoke();
			}
		}), 100, "js_undefined");
	}

	public bool ReadNeedHidePlayer()
	{
		ULevelSequence currentSequence = SequenceModel.Instance.GetCurrentSequence();
		if (currentSequence == null)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "读取现在的Seq失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!SubSequenceMap.TryGetValue(currentSequence, out SubSeqInfo value))
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "不存在的subInfo", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		int? num;
		if (curLevelSeqActor == null)
		{
			num = null;
		}
		else
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			num = ((sequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			return false;
		}
		for (int i = 0; i < value.EndFrameArray.Count; i++)
		{
			int num3 = value.EndFrameArray[i];
			if (num2 < num3)
			{
				return !value.HavePlayerArray[i];
			}
		}
		return false;
	}

	private void MakeSubSequenceMap()
	{
		BP_SequenceData_C? sequenceData = Model.SequenceData;
		SubSequenceMap.Clear();
		TArray<ULevelSequence> 剧情资源 = sequenceData.剧情资源;
		for (int i = 0; i < 剧情资源.Num(); i++)
		{
			ULevelSequence sequence = 剧情资源.Get(i);
			UpdateSubSequenceMap(sequence);
		}
	}

	private void UpdateSubSequenceMap(ULevelSequence sequence)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		TArray<UMovieSceneTrack> masterTracks = sequence.MovieScene.MasterTracks;
		int num = masterTracks.Num();
		for (int i = 0; i < num; i++)
		{
			UMovieSceneTrack val = masterTracks.Get(i);
			UMovieSceneSubTrack val2 = (UMovieSceneSubTrack)(object)((val is UMovieSceneSubTrack) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			TArray<UMovieSceneSection> sections = val2.Sections;
			int num2 = sections.Num();
			SubSeqInfo subSeqInfo = new SubSeqInfo();
			for (int j = 0; j < num2; j++)
			{
				UMovieSceneSection val3 = sections.Get(j);
				UMovieSceneSubSection val4 = (UMovieSceneSubSection)(object)((val3 is UMovieSceneSubSection) ? val3 : null);
				if (val4 != null)
				{
					if (val4.SubSequence == null)
					{
						Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "失效的SubSequence", new ReadOnlySpan<(string, object)>(("name", (object)val4)));
						continue;
					}
					FGuid guid = val4.SubSequence.FindBindingByTag(SequenceDefine.HERO_TAG).Guid;
					bool item = guid.IsValid();
					subSeqInfo.HavePlayerArray.Add(item);
					subSeqInfo.EndFrameArray.Add(((UMovieSceneSection)val4).GetEndFrame().Value.Value);
				}
			}
			SubSequenceMap[sequence] = subSeqInfo;
		}
	}

	static SequenceAssistant()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
