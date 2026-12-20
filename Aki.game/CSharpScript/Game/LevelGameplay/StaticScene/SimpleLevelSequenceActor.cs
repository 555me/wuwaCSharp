using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.TimeTrackControl;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.StaticScene;

public class SimpleLevelSequenceActor
{
	private ULevelSequence? LevelSequence;

	private ALevelSequenceActor? Director;

	private AActor? TransformOriginActor;

	private UDefaultLevelSequenceInstanceData? CameraSequenceData;

	private BaseActorComponent? TargetActorComp;

	private readonly TArray<AActor> BindingActors = new TArray<AActor>();

	private float FadeInInTime;

	private float FadeInOutTime;

	private float FadeOutInTime;

	private float FadeOutOutTime;

	private float DurationInTime;

	private float DurationOutTime;

	private ELevelSequenceTransition TransitInType;

	private ELevelSequenceTransition TransitOutType;

	private bool TransitInValid;

	private bool TransitOutValid;

	private readonly bool HasCameraTrack;

	private bool JumpToEnd;

	private string Mark = "";

	private string LoopStartMark = "";

	private bool ReversedLoop;

	private int NumLoops = -1;

	private float CurPlayRate = 1f;

	private RefCompDefine.PlayRateStruct? PlayRateTransition;

	private int LastPlayRateEaseHandleId;

	private bool CameraBindFinished;

	private bool IsKeepUi;

	private bool CanPlayInLoading;

	private bool IsPause;

	private bool ForceTickOneFrameEventPause;

	private EWayType ItsWay = EWayType.Normal;

	private SceneSubCamera? SceneCamera;

	private bool IsForcedSceneCamera;

	private Nullable InMask = (ETransitionMask)0;

	private Nullable OutMask = (ETransitionMask)0;

	private bool LockBySimpleLevelSequence;

	private float CustomTimeDilation = 1f;

	private bool UiSequence;

	private DefaultLevelSequencePlayParam? DefaultPlayParam;

	private int DefaultPlayAfterTickId = -1;

	private bool IsSequenceStopWithFinish;

	private UTraceSphereElement? CameraSphereTrace;

	private readonly Rotator CameraActorRotator = Rotator.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	private readonly Vector TempVector4 = Vector.Create();

	private readonly Vector TargetFloorLocation = Vector.Create();

	private FTransformDouble TempTransform;

	private Action? OnPauseCallback;

	private Action<bool>? OnStopCallback;

	private Action? OnFinishedCallback;

	public SimpleLevelSequenceActor(ULevelSequence levelSequence)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = new FRotator(0f, 0f, 0f);
		FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
		FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		TempTransform = new FTransformDouble(ref val, ref val2, ref val4);
		base._002Ector();
		LevelSequence = levelSequence;
		if (((UMovieSceneSequence)levelSequence).HasBindingTag(SimpleLevelSequenceActorConstants.CAMERA_TAG, true))
		{
			HasCameraTrack = true;
		}
		else
		{
			HasCameraTrack = false;
		}
		GenerateDirector();
	}

	public void AddOnPauseCallback(Action? callback)
	{
		OnPauseCallback = callback;
	}

	public void ClearOnPausedCallback()
	{
		OnPauseCallback = null;
	}

	public void AddOnStopCallback(Action<bool>? callback)
	{
		OnStopCallback = callback;
	}

	public void ClearOnStopCallback()
	{
		OnStopCallback = null;
	}

	public void AddOnFinishedCallback(Action? callback)
	{
		OnFinishedCallback = callback;
	}

	public void ClearOnFinishedCallback()
	{
		OnFinishedCallback = null;
	}

	public void UpdateSettings(bool? inSettings)
	{
		IsKeepUi = inSettings == true;
	}

	public void SetCanPlayInLoading(bool canPlay)
	{
		CanPlayInLoading = canPlay;
	}

	public UMovieSceneSequencePlayer? GetPlayer()
	{
		ALevelSequenceActor? director = Director;
		if (director == null)
		{
			return null;
		}
		return (UMovieSceneSequencePlayer?)(object)director.SequencePlayer;
	}

	public ALevelSequenceActor? GetSequenceActor()
	{
		return Director;
	}

	public bool IsDirectorValid()
	{
		ALevelSequenceActor? director = Director;
		if (director == null)
		{
			return false;
		}
		return ((UnrealObject)director).IsValid();
	}

	public void SetTransformOriginActor(AActor? actor)
	{
		if (Director != null)
		{
			Director.bOverrideInstanceData = true;
			if (CameraSequenceData != null)
			{
				CameraSequenceData.TransformOriginActor = actor;
			}
		}
	}

	public bool IsPlaying()
	{
		if (IsPause)
		{
			return false;
		}
		if (ItsWay == EWayType.Default)
		{
			return true;
		}
		UMovieSceneSequencePlayer? player = GetPlayer();
		if (player == null)
		{
			return false;
		}
		return player.IsPlaying();
	}

	public bool ForceSwitchSceneCamera(bool isEnter)
	{
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:失败，!this.Director?.IsValid()", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!HasCameraTrack)
		{
			Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:失败，!this.HasCameraTrack", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		UiSequence = true;
		if (isEnter)
		{
			IsForcedSceneCamera = true;
			EnterSceneCamera(() =>
			{
				UiManager.Instance.OpenView(EUiViewName.TimeTrackControlView, null, (bool result, int _) =>
				{
					if (!result)
					{
						Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:失败，OpenView(EUiViewName.TimeTrackControlView", default(ReadOnlySpan<(string, object)>));
						TsInteractionUtils.ClearCurrentOpenViewName();
						TimeTrackController.Instance.HandleTimeTrackControlViewClose();
						TimeTrackController.Instance.FinishCallback(value: false);
					}
					else if (!CameraController.Instance.MainModel.IsToSceneCameraMode())
					{
						Log.Instance.Info((ELogModule)103, (ELogAuthor)46, "时间控制装置启动请求:失败，IsToSceneCameraMode", default(ReadOnlySpan<(string, object)>));
						TsInteractionUtils.ClearCurrentOpenViewName();
						TimeTrackController.Instance.HandleTimeTrackControlViewClose();
						UiManager.Instance.GetViewByName(EUiViewName.TimeTrackControlView)?.CloseMe();
						TimeTrackController.Instance.FinishCallback(value: false);
					}
				});
			});
		}
		else
		{
			IsForcedSceneCamera = false;
			ExitSceneCamera();
		}
		return true;
	}

	public void SetOriginTransform()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (Director != null)
		{
			FVectorDouble val = new FVectorDouble();
			ULevelSequence sequence = Director.GetSequence();
			if (sequence == null || !sequence.D_GetCenterOffset(ref val))
			{
				val.Set(0.0, 0.0, 0.0);
			}
			Director.bOverrideInstanceData = true;
			UObject defaultInstanceData = Director.DefaultInstanceData;
			UDefaultLevelSequenceInstanceData val2 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
			if (val2 != null)
			{
				FVector val3 = new FVector((float)val.X, (float)val.Y, (float)val.Z);
				val2.TransformOrigin = new FTransform(ref val3);
			}
		}
	}

	public void PlaySequence(DefaultLevelSequencePlayParam playParam)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		object obj;
		if (director == null)
		{
			obj = null;
		}
		else
		{
			ULevelSequencePlayer sequencePlayer = director.SequencePlayer;
			obj = ((sequencePlayer != null) ? ((UMovieSceneSequencePlayer)sequencePlayer).GetEndTime() : null);
		}
		FQualifiedFrameTime val = (FQualifiedFrameTime)obj;
		FadeInInTime = playParam.InTime;
		FadeInOutTime = playParam.OutTime;
		TargetActorComp = playParam.Target;
		DefaultPlayParam = playParam;
		DefaultPlayParam.DelayUpdateFrame = 0;
		DefaultPlayParam.PlayedTime = 0f;
		DefaultPlayParam.TimeLength = (((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null) ? 0f : (((float)val.Time.FrameNumber.Value + val.Time.SubFrame) * (float)val.Rate.Denominator / (float)val.Rate.Numerator));
		ItsWay = EWayType.Default;
		IsKeepUi = true;
		ForceTickOneFrameEventPause = true;
		CheckIsLoadingClosed();
	}

	public void PlayToMarkOld(string mark, float inTime, float outTime, bool jumpToEnd)
	{
		if (CheckMarkValid(mark))
		{
			Mark = mark;
			FadeInInTime = inTime;
			FadeOutOutTime = outTime;
			JumpToEnd = jumpToEnd;
			ItsWay = EWayType.Normal;
			CheckIsLoadingClosed();
		}
	}

	public void PlayToMark(string mark, RefCompDefine.TransitStruct? tempInTransit, RefCompDefine.TransitStruct? tempOutTransit, RefCompDefine.PlayRateStruct playRateTransition, bool jumpToEnd)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		if (!CheckMarkValid(mark))
		{
			return;
		}
		Mark = mark;
		if (tempInTransit != null)
		{
			TransitInType = tempInTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitInType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationInTime = tempInTransit.Duration.GetValueOrDefault();
					FadeInInTime = tempInTransit.TransitFadeIn.GetValueOrDefault();
					FadeInOutTime = tempInTransit.TransitFadeOut.GetValueOrDefault();
					TransitInValid = tempInTransit.IsValid == true;
					InMask = tempInTransit.Mask;
				}
			}
			else
			{
				DurationInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInOutTime = 0f;
				TransitInValid = tempInTransit.IsValid == true;
			}
		}
		if (tempOutTransit != null)
		{
			TransitOutType = tempOutTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitOutType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
					FadeOutInTime = tempOutTransit.TransitFadeIn.GetValueOrDefault();
					FadeOutOutTime = tempOutTransit.TransitFadeOut.GetValueOrDefault();
					TransitOutValid = tempOutTransit.IsValid == true;
					OutMask = tempOutTransit.Mask;
				}
			}
			else
			{
				DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
				FadeOutInTime = 0f;
				FadeOutOutTime = tempOutTransit.Duration.GetValueOrDefault();
				TransitOutValid = tempOutTransit.IsValid == true;
			}
		}
		JumpToEnd = jumpToEnd;
		PlayRateTransition = playRateTransition;
		ItsWay = EWayType.Normal;
		CheckIsLoadingClosed();
	}

	public void PlayLoopBetweenMarks(ILoopRange loopRange, bool bReverse, RefCompDefine.TransitStruct? tempInTransit, RefCompDefine.TransitStruct? tempOutTransit, RefCompDefine.PlayRateStruct playRateTransition, bool jumpToEnd)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Invalid comparison between Unknown and I4
		LoopStartMark = (bReverse ? loopRange.RightMark : loopRange.LeftMark);
		Mark = (bReverse ? loopRange.LeftMark : loopRange.RightMark);
		if (tempInTransit != null)
		{
			TransitInType = tempInTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitInType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationInTime = tempInTransit.Duration.GetValueOrDefault();
					FadeInInTime = tempInTransit.TransitFadeIn.GetValueOrDefault();
					FadeInOutTime = tempInTransit.TransitFadeOut.GetValueOrDefault();
					TransitInValid = tempInTransit.IsValid == true;
					InMask = tempInTransit.Mask;
				}
			}
			else
			{
				DurationInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInOutTime = 0f;
				TransitInValid = tempInTransit.IsValid == true;
			}
		}
		if (tempOutTransit != null)
		{
			TransitOutType = tempOutTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitOutType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
					FadeOutInTime = tempOutTransit.TransitFadeIn.GetValueOrDefault();
					FadeOutOutTime = tempOutTransit.TransitFadeOut.GetValueOrDefault();
					TransitOutValid = tempOutTransit.IsValid == true;
					OutMask = tempOutTransit.Mask;
				}
			}
			else
			{
				DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
				FadeOutInTime = 0f;
				FadeOutOutTime = tempOutTransit.Duration.GetValueOrDefault();
				TransitOutValid = tempOutTransit.IsValid == true;
			}
		}
		PlayRateTransition = playRateTransition;
		JumpToEnd = jumpToEnd;
		ItsWay = EWayType.LoopBetweenMarks;
		CheckIsLoadingClosed();
	}

	public void PlayLoop(bool bReverse, int numLoops, RefCompDefine.TransitStruct? tempInTransit, RefCompDefine.TransitStruct? tempOutTransit, RefCompDefine.PlayRateStruct playRateTransition)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		Mark = "";
		if (tempInTransit != null)
		{
			TransitInType = tempInTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitInType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationInTime = tempInTransit.Duration.GetValueOrDefault();
					FadeInInTime = tempInTransit.TransitFadeIn.GetValueOrDefault();
					FadeInOutTime = tempInTransit.TransitFadeOut.GetValueOrDefault();
					TransitInValid = tempInTransit.IsValid == true;
					InMask = tempInTransit.Mask;
				}
			}
			else
			{
				DurationInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInOutTime = 0f;
				TransitInValid = tempInTransit.IsValid == true;
			}
		}
		if (tempOutTransit != null)
		{
			TransitOutType = tempOutTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitOutType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
					FadeOutInTime = tempOutTransit.TransitFadeIn.GetValueOrDefault();
					FadeOutOutTime = tempOutTransit.TransitFadeOut.GetValueOrDefault();
					TransitOutValid = tempOutTransit.IsValid == true;
					OutMask = tempOutTransit.Mask;
				}
			}
			else
			{
				DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
				FadeOutInTime = 0f;
				FadeOutOutTime = tempOutTransit.Duration.GetValueOrDefault();
				TransitOutValid = tempOutTransit.IsValid == true;
			}
		}
		PlayRateTransition = playRateTransition;
		ReversedLoop = bReverse;
		NumLoops = numLoops;
		ItsWay = EWayType.Loop;
		CheckIsLoadingClosed();
	}

	private void CheckIsLoadingClosed()
	{
		if (!CanPlayInLoading && !GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			if (!EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, DoPlay))
			{
				EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)DoPlay);
			}
		}
		else
		{
			DoPlay();
		}
	}

	private void DoPlay()
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		SequenceCameraPlayerComponent component = ((Entity)CameraController.Instance.MainModel.SequenceCamera).GetComponent<SequenceCameraPlayerComponent>();
		if (component != null && component.GetIsInCinematic())
		{
			PlayLevelSequence();
			return;
		}
		if (UiSequence)
		{
			PlayLevelSequence();
			return;
		}
		if (JumpToEnd || !HasCameraTrack)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("CameraMode", CameraModel.Instance?.MainModel.CameraMode);
			instance.Info((ELogModule)90, (ELogAuthor)46, "DoPlayToMark为JumpToEnd或者没有camera轨道", new ReadOnlySpan<(string, object)>(in reference));
			PlayLevelSequence();
			return;
		}
		if (!CameraBindFinished)
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("CameraMode", CameraModel.Instance?.MainModel.CameraMode);
			instance2.Info((ELogModule)90, (ELogAuthor)46, "DoPlayToMark首次绑定", new ReadOnlySpan<(string, object)>(in reference2));
			if ((int)TransitInType == 1)
			{
				GenerateBlackScreen(InMask, DurationInTime, FadeInInTime, FadeInOutTime, () =>
				{
					EnterSceneCamera();
				}, PlayLevelSequence);
			}
			else
			{
				EnterSceneCamera(PlayLevelSequence);
			}
			return;
		}
		Log instance3 = Log.Instance;
		(string, object) reference3 = ("CameraMode", CameraModel.Instance?.MainModel.CameraMode);
		instance3.Info((ELogModule)90, (ELogAuthor)46, "DoPlayToMark非首次绑定", new ReadOnlySpan<(string, object)>(in reference3));
		if ((int)TransitInType == 1)
		{
			GenerateBlackScreen(InMask, DurationInTime, FadeInInTime, FadeInOutTime, () =>
			{
				EnterSceneCamera();
			}, PlayLevelSequence);
		}
		else
		{
			EnterSceneCamera(PlayLevelSequence);
		}
	}

	public void PlayLevelSequence()
	{
		switch (ItsWay)
		{
		case EWayType.Default:
			PlayDefaultLevelSequence();
			break;
		case EWayType.Normal:
		case EWayType.GotoEndAndTransport:
			PlayLevelsequenceToMark(Mark, JumpToEnd);
			break;
		case EWayType.Loop:
			PlayLevelsequenceLooping(ReversedLoop, NumLoops);
			break;
		case EWayType.LoopBetweenMarks:
			PlayLevelsequenceLoopingBetweenMark(JumpToEnd);
			break;
		}
	}

	private void PlayDefaultLevelSequence()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			return;
		}
		Director.bOverrideInstanceData = true;
		ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
		if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid() && IsTargetValid(TargetActorComp) && DefaultPlayParam != null)
		{
			if (TransformOriginActor == null)
			{
				TransformOriginActor = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
				AActor? transformOriginActor = TransformOriginActor;
				TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass());
				FTransformDouble val2 = TransformOriginActor.D_GetTransform();
				transformOriginActor.D_AddComponentByClass(val, false, ref val2, false, default(FName));
			}
			Ticker val3 = TickSystem.Instance.Add((Action<float>)DefaultLevelSequenceAfterTick, "SimpleLevelSequenceActor", (ETickingGroup)4, false, 0, false);
			DefaultPlayAfterTickId = val3.Id;
			DefaultPlayParam.InitPlayerRotator.DeepCopy(TargetActorComp.ActorRotationProxy);
			DefaultPlayParam.InitPlayerFloorLocation.DeepCopy(GetTargetFloorLocation(TargetActorComp));
			((UMovieSceneSequencePlayer)sequencePlayer).Play();
			((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(0f);
			((UMovieSceneSequencePlayer)sequencePlayer).Pause();
			Log.Instance.Info((ELogModule)133, (ELogAuthor)58, "LevelSequence默认播放", new ReadOnlySpan<(string, object)>(("levelSequence", (object)LevelSequence)));
		}
	}

	private void PlayLevelsequenceToMark(string mark, bool jumpToEnd)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			return;
		}
		Director.bOverrideInstanceData = true;
		ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
		if (sequencePlayer == null || !((UnrealObject)sequencePlayer).IsValid())
		{
			return;
		}
		if (LastPlayRateEaseHandleId != 0)
		{
			UKuroSequenceRuntimeFunctionLibrary.StopEasingPlayRate(Director, LastPlayRateEaseHandleId, false);
			LastPlayRateEaseHandleId = 0;
		}
		if (jumpToEnd)
		{
			((UMovieSceneSequencePlayer)sequencePlayer).Play();
			((UMovieSceneSequencePlayer)sequencePlayer).SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
			{
				MarkedFrame = mark,
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)1
			});
			CurPlayRate = PlayRateTransition?.PlayRateAbs ?? 1f;
			ULevelSequencePlayer sequencePlayer2 = Director.SequencePlayer;
			if (sequencePlayer2 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer2).SetPlayRate(CustomTimeDilation * CurPlayRate);
			}
			((UMovieSceneSequencePlayer)sequencePlayer).Pause();
		}
		else
		{
			switch (ItsWay)
			{
			case EWayType.Normal:
			{
				((UMovieSceneSequencePlayer)sequencePlayer).PlayTo(new FMovieSceneSequencePlaybackParams
				{
					MarkedFrame = mark,
					PositionType = (EMovieScenePositionType)2,
					UpdateMethod = (EUpdatePositionMethod)0
				});
				CurPlayRate = PlayRateTransition?.PlayRateAbs ?? 1f;
				float? num = PlayRateTransition?.EaseDuration;
				if ((!num.HasValue || num.GetValueOrDefault() == 0f) ? true : false)
				{
					ULevelSequencePlayer sequencePlayer4 = Director.SequencePlayer;
					if (sequencePlayer4 != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer4).SetPlayRate(CustomTimeDilation * CurPlayRate);
					}
				}
				else
				{
					LastPlayRateEaseHandleId = UKuroSequenceRuntimeFunctionLibrary.EasePlayRateTo(Director, CustomTimeDilation * CurPlayRate, PlayRateTransition.EaseType, PlayRateTransition.EaseDuration.Value, PlayRateTransition.EaseExponent.Value);
				}
				break;
			}
			case EWayType.GotoEndAndTransport:
			{
				((UMovieSceneSequencePlayer)sequencePlayer).PlayTo_Circle(new FMovieSceneSequencePlaybackParams
				{
					MarkedFrame = mark,
					PositionType = (EMovieScenePositionType)2,
					UpdateMethod = (EUpdatePositionMethod)0
				}, true, true);
				CurPlayRate = PlayRateTransition?.PlayRateAbs ?? 1f;
				float? num = PlayRateTransition?.EaseDuration;
				if ((!num.HasValue || num.GetValueOrDefault() == 0f) ? true : false)
				{
					ULevelSequencePlayer sequencePlayer3 = Director.SequencePlayer;
					if (sequencePlayer3 != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer3).SetPlayRate(CustomTimeDilation * CurPlayRate);
					}
				}
				else
				{
					LastPlayRateEaseHandleId = UKuroSequenceRuntimeFunctionLibrary.EasePlayRateTo(Director, CustomTimeDilation * CurPlayRate, PlayRateTransition.EaseType, PlayRateTransition.EaseDuration.Value, PlayRateTransition.EaseExponent.Value);
				}
				break;
			}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("levelSequence", LevelSequence);
		buffer[1] = ("mark", mark);
		instance.Info((ELogModule)133, (ELogAuthor)34, "LevelSequence播放至对应mark", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void PlayLevelsequenceLooping(bool bReverse, int numLoops)
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			return;
		}
		Director.bOverrideInstanceData = true;
		ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
		if (sequencePlayer == null || !((UnrealObject)sequencePlayer).IsValid())
		{
			return;
		}
		if (LastPlayRateEaseHandleId != 0)
		{
			UKuroSequenceRuntimeFunctionLibrary.StopEasingPlayRate(Director, LastPlayRateEaseHandleId, false);
			LastPlayRateEaseHandleId = 0;
		}
		if (ItsWay == EWayType.Loop)
		{
			if (!bReverse)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).PlayLooping(numLoops);
			}
			else
			{
				((UMovieSceneSequencePlayer)sequencePlayer).PlayReverseLooping(numLoops);
			}
			CurPlayRate = PlayRateTransition?.PlayRateAbs ?? 1f;
			float? num = PlayRateTransition?.EaseDuration;
			if ((!num.HasValue || num.GetValueOrDefault() == 0f) ? true : false)
			{
				ULevelSequencePlayer sequencePlayer2 = Director.SequencePlayer;
				if (sequencePlayer2 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer2).SetPlayRate(CustomTimeDilation * CurPlayRate);
				}
			}
			else
			{
				LastPlayRateEaseHandleId = UKuroSequenceRuntimeFunctionLibrary.EasePlayRateTo(Director, CustomTimeDilation * CurPlayRate, PlayRateTransition.EaseType, PlayRateTransition.EaseDuration.Value, PlayRateTransition.EaseExponent.Value);
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("levelSequence", LevelSequence);
		buffer[1] = ("bReverse", bReverse);
		buffer[2] = ("numLoops", numLoops);
		instance.Info((ELogModule)133, (ELogAuthor)40, "LevelSequence循环播放", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void PlayLevelsequenceLoopingBetweenMark(bool jumpToEnd)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected Obj, but got Unknown
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			return;
		}
		Director.bOverrideInstanceData = true;
		ULevelSequencePlayer player = Director.SequencePlayer;
		ULevelSequencePlayer val = player;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		if (LastPlayRateEaseHandleId != 0)
		{
			UKuroSequenceRuntimeFunctionLibrary.StopEasingPlayRate(Director, LastPlayRateEaseHandleId, false);
			LastPlayRateEaseHandleId = 0;
		}
		CurPlayRate = PlayRateTransition?.PlayRateAbs ?? 1f;
		float? num = PlayRateTransition?.EaseDuration;
		if ((!num.HasValue || num.GetValueOrDefault() == 0f) ? true : false)
		{
			ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(CustomTimeDilation * CurPlayRate);
			}
		}
		else
		{
			LastPlayRateEaseHandleId = UKuroSequenceRuntimeFunctionLibrary.EasePlayRateTo(Director, CustomTimeDilation * CurPlayRate, PlayRateTransition.EaseType, PlayRateTransition.EaseDuration.Value, PlayRateTransition.EaseExponent.Value);
		}
		double? markValue = GetMarkValue(LoopStartMark);
		double? markValue2 = GetMarkValue(Mark);
		if (!markValue.HasValue || !markValue2.HasValue || markValue == markValue2)
		{
			return;
		}
		double num2 = GetCurrentFrame();
		bool flag = (markValue < markValue2 && num2 > markValue2) || (markValue > markValue2 && num2 < markValue2);
		if (JumpToEnd | flag)
		{
			AddOnPauseCallback(() =>
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Expected Obj, but got Unknown
				ClearOnPausedCallback();
				((UMovieSceneSequencePlayer)player).PlayTo_Loop(new FMovieSceneSequencePlaybackParams
				{
					MarkedFrame = Mark,
					PositionType = (EMovieScenePositionType)2,
					UpdateMethod = (EUpdatePositionMethod)0
				}, LoopStartMark);
			});
			FMovieSceneSequencePlaybackParams val2 = new FMovieSceneSequencePlaybackParams
			{
				MarkedFrame = LoopStartMark,
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)1
			};
			if (JumpToEnd)
			{
				((UMovieSceneSequencePlayer)player).Play();
				((UMovieSceneSequencePlayer)player).SetPlaybackPosition(val2);
				((UMovieSceneSequencePlayer)player).Pause();
			}
			else
			{
				((UMovieSceneSequencePlayer)player).PlayTo(val2);
			}
		}
		else
		{
			((UMovieSceneSequencePlayer)player).PlayTo_Loop(new FMovieSceneSequencePlaybackParams
			{
				MarkedFrame = Mark,
				PositionType = (EMovieScenePositionType)2,
				UpdateMethod = (EUpdatePositionMethod)0
			}, LoopStartMark);
		}
	}

	private void GenerateDirector()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
		val.bDisableMovementInput = false;
		val.bDisableLookAtInput = false;
		AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
		Director = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
		Director.PlaybackSettings = val;
		Director.SetSequence(LevelSequence);
		UObject defaultInstanceData = Director.DefaultInstanceData;
		CameraSequenceData = (UDefaultLevelSequenceInstanceData?)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
		if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
		{
			((UMovieSceneSequencePlayer)sequencePlayer).OnPause.Add((Action)OnSequencePause);
			((UMovieSceneSequencePlayer)sequencePlayer).OnStop.Add((Action)OnSequenceStop);
			((UMovieSceneSequencePlayer)sequencePlayer).OnFinished.Add((Action)OnSequenceFinish);
		}
	}

	private void GenerateSphereTrace()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement? cameraSphereTrace = CameraSphereTrace;
		if (cameraSphereTrace == null || !((UnrealObject)cameraSphereTrace).IsValid())
		{
			CameraSphereTrace = new UTraceSphereElement();
			((UTraceBaseElement)CameraSphereTrace).bIsSingle = false;
			((UTraceBaseElement)CameraSphereTrace).bTraceComplex = false;
			((UTraceBaseElement)CameraSphereTrace).bIgnoreSelf = true;
			((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			CameraSphereTrace.Radius = 10f;
			((UTraceBaseElement)CameraSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		}
	}

	private void OnSequenceStop()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		Log.Instance.Info((ELogModule)33, (ELogAuthor)34, "SimpleLevelSequenceActor OnSequenceStop", new ReadOnlySpan<(string, object)>(("levelSequence", (object)LevelSequence)));
		OnStopCallback?.Invoke(IsSequenceStopWithFinish);
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid() || JumpToEnd)
		{
			return;
		}
		if ((int)TransitOutType == 1 && !UiSequence)
		{
			GenerateBlackScreen(OutMask, DurationOutTime, FadeOutInTime, FadeOutOutTime, () =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera, null, TransitOutType);
			}, OnPlayEnd);
		}
		else
		{
			OnPlayEnd();
		}
	}

	private void OnSequencePause()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		Log.Instance.Info((ELogModule)33, (ELogAuthor)34, "SimpleLevelSequenceActor OnSequencePause", new ReadOnlySpan<(string, object)>(("levelSequence", (object)LevelSequence)));
		OnPauseCallback?.Invoke();
		if (JumpToEnd || ItsWay == EWayType.Default)
		{
			return;
		}
		if ((int)TransitOutType == 1 && !UiSequence)
		{
			GenerateBlackScreen(OutMask, DurationOutTime, FadeOutInTime, FadeOutOutTime, () =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera, null, TransitOutType);
			}, OnPlayEnd);
		}
		else
		{
			OnPlayEnd();
		}
	}

	private void OnSequenceFinish()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		OnFinishedCallback?.Invoke();
		if (JumpToEnd)
		{
			return;
		}
		if ((int)TransitOutType == 1 && !UiSequence)
		{
			GenerateBlackScreen(OutMask, DurationOutTime, FadeOutInTime, FadeOutOutTime, () =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera, null, TransitOutType);
			}, OnPlayEnd);
		}
		else
		{
			OnPlayEnd();
		}
	}

	private void OnPlayEnd()
	{
		Global.CharacterCameraManager.FadeAmount = 0f;
		if (HasCameraTrack && (!StaticSceneModel.Instance.IsNotAutoExitSceneCamera || !IsForcedSceneCamera) && !UiSequence)
		{
			ExitSceneCamera();
		}
	}

	private bool CheckMarkValid(string mark)
	{
		UMovieScene movieScene = LevelSequence.GetMovieScene();
		bool flag = false;
		if (movieScene != null)
		{
			for (int i = 0; i < movieScene.MarkedFrames.Num(); i++)
			{
				if (movieScene.MarkedFrames.Get(i).Label == mark)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("levelSequence", LevelSequence);
			buffer[1] = ("mark", mark);
			instance.Error((ELogModule)133, (ELogAuthor)34, "mark配置不合法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private void EnterSceneCamera(Action? enterCameraCb = null)
	{
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Invalid comparison between Unknown and I4
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Invalid comparison between Unknown and I4
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			Log.Instance.Warn((ELogModule)90, (ELogAuthor)46, "SimpleLevelSeqeunce:EnterSceneCamera Director为空", default(ReadOnlySpan<(string, object)>));
			enterCameraCb?.Invoke();
			return;
		}
		if (PlotModel.Instance.IsInHighLevelPlot())
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)46, "SimpleLevelSeqeunce:演出中触发了场景镜头切换 请检查配置", default(ReadOnlySpan<(string, object)>));
			enterCameraCb?.Invoke();
			return;
		}
		if (!IsKeepUi && !StaticSceneModel.Instance.IsForceKeepUi && !IsPlaying())
		{
			CameraController.Instance.MainModel.SceneCamera.DisplayComponent.SetUiActive(isActive: false);
		}
		SceneSubCamera? sceneCamera = SceneCamera;
		if (sceneCamera == null || !sceneCamera.IsBinding)
		{
			SceneCamera = CameraController.Instance.MainModel.SceneCamera.DisplayComponent.GetUnBoundSceneCamera(ESceneSubCameraType.Sequence);
			SceneCamera.IsKeepUi = IsKeepUi;
			if (!TransitInValid)
			{
				SceneCamera.FadeIn = 0f;
			}
			else
			{
				SceneCamera.FadeIn = ((FadeInInTime != 0f) ? FadeInInTime : DurationInTime);
			}
			if (!TransitOutValid)
			{
				SceneCamera.FadeOut = 0f;
			}
			else
			{
				SceneCamera.FadeOut = ((FadeOutOutTime != 0f) ? FadeOutOutTime : DurationOutTime);
			}
		}
		BindingActors.Empty(true);
		BindingActors.Add((AActor)(object)SceneCamera.Camera);
		Director.SetBindingByTag(SimpleLevelSequenceActorConstants.CAMERA_TAG, ref BindingActors, true, false);
		if (CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.Scene)
		{
			CameraBindFinished = true;
			SceneCamera.IsBinding = true;
			CameraController.Instance.MainModel.SceneCamera.PlayerComponent.EnterSceneSubCamera(SceneCamera);
			enterCameraCb?.Invoke();
		}
		else if (UiSequence)
		{
			if ((int)TransitInType == 1)
			{
				GenerateBlackScreen(InMask, DurationInTime, FadeInInTime, FadeInOutTime, () =>
				{
					CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, 0f, (EViewTargetBlendFunction)0, 0f, () =>
					{
						if (!CameraController.Instance.MainModel.IsToSceneCameraMode())
						{
							TsInteractionUtils.ClearCurrentOpenViewName();
							TimeTrackController.Instance.HandleTimeTrackControlViewClose();
						}
						else
						{
							enterCameraCb?.Invoke();
						}
					}, bMustCallback: true);
				});
				return;
			}
			CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, FadeInInTime, (EViewTargetBlendFunction)0, 0f, () =>
			{
				if (!CameraController.Instance.MainModel.IsToSceneCameraMode())
				{
					TsInteractionUtils.ClearCurrentOpenViewName();
					TimeTrackController.Instance.HandleTimeTrackControlViewClose();
				}
				else
				{
					enterCameraCb?.Invoke();
				}
			}, bMustCallback: true);
		}
		else
		{
			CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, ((int)TransitInType == 1) ? 0f : FadeInInTime, (EViewTargetBlendFunction)0);
			enterCameraCb?.Invoke();
			CameraBindFinished = true;
			SceneCamera.IsBinding = true;
		}
	}

	private void ExitSceneCamera()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Director.ResetBindings();
		CameraBindFinished = false;
		SceneSubCamera? sceneCamera = SceneCamera;
		if (sceneCamera == null || !sceneCamera.IsBinding)
		{
			OnExit();
		}
		else if (UiSequence)
		{
			if ((int)TransitOutType == 1)
			{
				GenerateBlackScreen(InMask, DurationInTime, FadeInInTime, FadeInOutTime, () =>
				{
					//IL_0037: Unknown result type (might be due to invalid IL or missing references)
					SceneCamera.FadeOut = 0f;
					CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera, OnExit, TransitOutType);
				});
			}
			else
			{
				SceneCamera.FadeOut = ((FadeOutOutTime != 0f) ? FadeOutOutTime : DurationOutTime);
				CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera, OnExit, TransitOutType);
			}
		}
		else if ((int)TransitOutType == 1)
		{
			OnExit();
		}
		else
		{
			CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera, OnExit, TransitOutType);
		}
	}

	private void OnExit()
	{
		SceneCamera = null;
		CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraInputController.Unlock(this);
		LockBySimpleLevelSequence = false;
		LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess");
		if (DefaultPlayAfterTickId != -1)
		{
			TickSystem.Instance.Remove(DefaultPlayAfterTickId);
			DefaultPlayAfterTickId = -1;
		}
		if (DefaultPlayParam != null && DefaultPlayParam.BindSetting.IsBindToTarget())
		{
			AActor? transformOriginActor = TransformOriginActor;
			if (transformOriginActor != null)
			{
				transformOriginActor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
		DefaultPlayParam = null;
		if (!IsKeepUi && !StaticSceneModel.Instance.IsForceKeepUi)
		{
			CameraController.Instance.MainModel.SceneCamera.DisplayComponent.SetUiActive(isActive: true);
		}
	}

	private void GenerateBlackScreen(Nullable mask, float durationTime, float fadeInTime, float fadeOutTime, Action? camCb = null, Action? seqCb = null)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraInputController.Lock(this);
		LockBySimpleLevelSequence = true;
		TTimerAction val2 = default;
		LevelLoadingController.Instance.OpenLoading(ELoadingReason.SimpleLevelSequence, ELoadingPerform.CameraFade, "SimpleLevelSequenceProcess", () =>
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected Obj, but got Unknown
			//IL_006f: Expected Obj, but got Unknown
			camCb?.Invoke();
			if (durationTime <= 0f)
			{
				seqCb?.Invoke();
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", null, fadeOutTime);
			}
			else
			{
				TimerSystemInstance instance = TimerSystem.Instance;
				TTimerAction val = val2;
				if (val == null)
				{
					val2 = (float _) =>
					{
						seqCb?.Invoke();
						LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", null, fadeOutTime);
					};
					TTimerAction val3 = val2;
					val2 = val2;
					val = val3;
				}
				instance.Delay(val, durationTime * 1000f, (Stat)null, (string)null, true, 1f);
			}
		}, fadeInTime, (object)(EFadeInScreenShowType)((mask == (Nullable)0) ? 1 : 0));
	}

	public void SetSequenceData(ULevelSequence inSeq)
	{
		if (inSeq != LevelSequence)
		{
			LevelSequence = inSeq;
			Director.SetSequence(inSeq);
		}
	}

	public void Clear()
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		if (EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, DoPlay))
		{
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)DoPlay);
		}
		if (SceneCamera != null)
		{
			if (SceneCamera.IsBinding)
			{
				if (!IsKeepUi && !StaticSceneModel.Instance.IsForceKeepUi && !IsForcedSceneCamera)
				{
					CameraController.Instance.MainModel.SceneCamera.DisplayComponent.SetUiActive(isActive: true);
				}
				CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(SceneCamera);
			}
			CameraController.Instance.MainModel.SceneCamera.DisplayComponent.RemoveBoundSceneCamera(SceneCamera);
		}
		if (LastPlayRateEaseHandleId != 0)
		{
			ALevelSequenceActor? director = Director;
			if (director != null && ((UnrealObject)director).IsValid())
			{
				UKuroSequenceRuntimeFunctionLibrary.StopEasingPlayRate(Director, LastPlayRateEaseHandleId, false);
			}
			LastPlayRateEaseHandleId = 0;
		}
		ALevelSequenceActor? director2 = Director;
		if (director2 != null && ((UnrealObject)director2).IsValid())
		{
			ALevelSequenceActor tmp = Director;
			ULevelSequencePlayer sequencePlayer = tmp.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("SimpleLevelSequenceActor.Clear", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			Director = null;
		}
		UTraceSphereElement? cameraSphereTrace = CameraSphereTrace;
		if (cameraSphereTrace != null && ((UnrealObject)cameraSphereTrace).IsValid())
		{
			((UTraceBaseElement)CameraSphereTrace).Dispose();
			CameraSphereTrace = null;
		}
		if (LockBySimpleLevelSequence)
		{
			CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraInputController.Unlock(this);
			LockBySimpleLevelSequence = false;
		}
		ClearOnPausedCallback();
	}

	public void PlayToMarkByCheckWay(string mark, RefCompDefine.TransitStruct? tempInTransit, RefCompDefine.TransitStruct? tempOutTransit, RefCompDefine.PlayRateStruct playRateTransition, bool jumpToEnd)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		if (!CheckMarkValid(mark))
		{
			return;
		}
		Mark = mark;
		if (tempInTransit != null)
		{
			TransitInType = tempInTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitInType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationInTime = tempInTransit.Duration.GetValueOrDefault();
					FadeInInTime = tempInTransit.TransitFadeIn.GetValueOrDefault();
					FadeInOutTime = tempInTransit.TransitFadeOut.GetValueOrDefault();
					TransitInValid = tempInTransit.IsValid == true;
					InMask = tempInTransit.Mask;
				}
			}
			else
			{
				DurationInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInInTime = tempInTransit.Duration.GetValueOrDefault();
				FadeInOutTime = 0f;
				TransitInValid = tempInTransit.IsValid == true;
			}
		}
		if (tempOutTransit != null)
		{
			TransitOutType = tempOutTransit.TransitType;
			ELevelSequenceTransition transitInType = TransitOutType;
			if ((int)transitInType != 0)
			{
				if ((int)transitInType == 1)
				{
					DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
					FadeOutInTime = tempOutTransit.TransitFadeIn.GetValueOrDefault();
					FadeOutOutTime = tempOutTransit.TransitFadeOut.GetValueOrDefault();
					TransitOutValid = tempOutTransit.IsValid == true;
					OutMask = tempOutTransit.Mask;
				}
			}
			else
			{
				DurationOutTime = tempOutTransit.Duration.GetValueOrDefault();
				FadeOutInTime = 0f;
				FadeOutOutTime = tempOutTransit.Duration.GetValueOrDefault();
				TransitOutValid = tempOutTransit.IsValid == true;
			}
		}
		JumpToEnd = jumpToEnd;
		PlayRateTransition = playRateTransition;
		CheckLatestWay();
		CheckIsLoadingClosed();
	}

	public double? GetMarkValue(string mark)
	{
		UMovieScene movieScene = LevelSequence.GetMovieScene();
		for (int i = 0; i < movieScene.MarkedFrames.Num(); i++)
		{
			if (movieScene.MarkedFrames.Get(i).Label == mark)
			{
				return ChangeToFrame(movieScene.MarkedFrames.Get(i).FrameNumber.Value);
			}
		}
		return null;
	}

	public void CheckLatestWay()
	{
		if (LevelSequence.GetMovieScene() != null)
		{
			ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
			double value = GetMarkValue(Mark).Value;
			long num = ((UMovieSceneSequencePlayer)sequencePlayer).GetStartTime().Time.FrameNumber.Value;
			long num2 = ((UMovieSceneSequencePlayer)sequencePlayer).GetEndTime().Time.FrameNumber.Value;
			long num3 = ((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value;
			if (Math.Abs(value - (double)num3) > Math.Abs((double)(num2 - num) - Math.Abs(value - (double)num3)))
			{
				ItsWay = EWayType.GotoEndAndTransport;
			}
			else
			{
				ItsWay = EWayType.Normal;
			}
		}
	}

	private double ChangeToFrame(long num)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UMovieScene movieScene = LevelSequence.GetMovieScene();
		return num * movieScene.DisplayRate.Numerator / movieScene.TickResolution.Numerator;
	}

	public void SetTimeDilation(float customTimeDilation)
	{
		if (CustomTimeDilation != customTimeDilation)
		{
			CustomTimeDilation = customTimeDilation;
			UpdateTimeDilation();
		}
	}

	private void UpdateTimeDilation()
	{
		if (LastPlayRateEaseHandleId != 0)
		{
			UKuroSequenceRuntimeFunctionLibrary.StopEasingPlayRate(Director, LastPlayRateEaseHandleId, false);
			LastPlayRateEaseHandleId = 0;
		}
		((UMovieSceneSequencePlayer)Director.SequencePlayer).SetPlayRate(CustomTimeDilation * CurPlayRate);
	}

	public int GetCurrentFrame()
	{
		if (Director == null)
		{
			return 0;
		}
		return ((UMovieSceneSequencePlayer)Director.SequencePlayer).GetCurrentTime().Time.FrameNumber.Value;
	}

	public bool IsReversePlay()
	{
		return ReversedLoop;
	}

	public void StopSequence()
	{
		if (Director != null)
		{
			((UMovieSceneSequencePlayer)Director.SequencePlayer).Stop();
		}
	}

	public void Pause()
	{
		if (Director != null)
		{
			IsPause = true;
			if (ItsWay != EWayType.Default)
			{
				((UMovieSceneSequencePlayer)Director.SequencePlayer).Pause();
			}
		}
	}

	public void Resume()
	{
		if (Director != null)
		{
			IsPause = false;
			if (ItsWay != EWayType.Default)
			{
				((UMovieSceneSequencePlayer)Director.SequencePlayer).Play();
			}
		}
	}

	private void DefaultLevelSequenceAfterTick(float delta)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? director = Director;
		if (director == null || !((UnrealObject)director).IsValid() || (IsPause && !ForceTickOneFrameEventPause))
		{
			return;
		}
		ForceTickOneFrameEventPause = false;
		Director.bOverrideInstanceData = true;
		ULevelSequencePlayer sequencePlayer = Director.SequencePlayer;
		TargetActorComp = DefaultPlayParam?.Target;
		if (sequencePlayer == null || !((UnrealObject)sequencePlayer).IsValid() || !IsTargetValid(TargetActorComp) || DefaultPlayParam == null)
		{
			return;
		}
		BindTargetSetting bindSetting = DefaultPlayParam.BindSetting;
		if (bindSetting.IsBindToTarget())
		{
			TempVector.DeepCopy(bindSetting.AttachLocationOffset);
			FName val = (FNameUtil.IsNothing(bindSetting.AttachSocketName) ? CharacterNameDefines.Instance.ROOT : bindSetting.AttachSocketName);
			USkeletalMeshComponent skeletalMesh = TargetActorComp.SkeletalMesh;
			FVectorDouble location;
			if (val != CharacterNameDefines.Instance.ROOT && skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid() && ((USceneComponent)skeletalMesh).DoesSocketExist(val))
			{
				FTransformDouble val2 = ((USceneComponent)skeletalMesh).D_GetSocketTransform(val, (ERelativeTransformSpace)2);
				FTransformDouble val3 = ((USceneComponent)skeletalMesh).D_GetSocketTransform(CharacterNameDefines.Instance.ROOT, (ERelativeTransformSpace)2);
				location = val2.GetLocation();
				FVectorDouble val4 = val3.TransformPosition(ref location);
				TempVector2.DeepCopy(ref val4);
				TempVector.AdditionEqual(TempVector2);
			}
			TempRotator.DeepCopy(TargetActorComp.ActorRotationProxy);
			TempRotator.Pitch = 0f;
			TempRotator.Roll = 0f;
			TempRotator.Quaternion(TempQuat);
			TempQuat.RotateVector(TempVector, TempVector);
			TempVector.AdditionEqual(GetTargetFloorLocation(TargetActorComp));
			TempRotator.AdditionEqual((IRotator)(object)bindSetting.AttachRotatorOffset);
			TempRotator.Quaternion(TempQuat);
			if (!DefaultPlayParam.HasLastFrameFloorLocationZ)
			{
				DefaultPlayParam.HasLastFrameFloorLocationZ = true;
				DefaultPlayParam.LastFrameFloorLocationZ = TempVector.Z;
			}
			double num = DefaultPlayParam.LastFrameFloorLocationZ;
			if (Math.Abs(num - TempVector.Z) >= (double)DefaultPlayParam.SmoothDelta)
			{
				num = MathUtils.Instance.Lerp(num, TempVector.Z, (double)MathUtils.Instance.Clamp(DefaultPlayParam.SmoothFactor * delta * 0.001f, 0f, 1f));
				DefaultPlayParam.LastFrameFloorLocationZ = num;
			}
			TempVector2.DeepCopy(TempVector);
			TempVector2.Z = num;
			ref FTransformDouble tempTransform = ref TempTransform;
			location = TempVector2.ToUeVector(false);
			tempTransform.SetLocation(ref location);
			ref FTransformDouble tempTransform2 = ref TempTransform;
			FQuat val5 = TempQuat.ToUeQuat();
			tempTransform2.SetRotation(ref val5);
			CameraSequenceData.TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(TempTransform);
		}
		else if (bindSetting.IsBindToTargetAndPutWorld())
		{
			TempRotator.DeepCopy(DefaultPlayParam.InitPlayerRotator);
			TempRotator.Roll = 0f;
			TempRotator.Quaternion(TempQuat);
			TempQuat.RotateVector(bindSetting.SpecificLocationOffset, TempVector);
			TempVector.AdditionEqual(DefaultPlayParam.InitPlayerFloorLocation);
			TempRotator.AdditionEqual((IRotator)(object)bindSetting.SpecificRotatorOffset);
			TempRotator.Quaternion(TempQuat);
			CameraSequenceData.TransformOriginActor = null;
			ref FTransformDouble tempTransform3 = ref TempTransform;
			FVectorDouble location = TempVector.ToUeVector(false);
			tempTransform3.SetLocation(ref location);
			ref FTransformDouble tempTransform4 = ref TempTransform;
			FQuat val5 = TempQuat.ToUeQuat();
			tempTransform4.SetRotation(ref val5);
			CameraSequenceData.TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(TempTransform);
		}
		else if (bindSetting.IsBindToWorld())
		{
			bindSetting.WorldRotation.Quaternion(TempQuat);
			ref FTransformDouble tempTransform5 = ref TempTransform;
			FVectorDouble location = bindSetting.WorldLocation.ToUeVector(false);
			tempTransform5.SetLocation(ref location);
			ref FTransformDouble tempTransform6 = ref TempTransform;
			FQuat val5 = TempQuat.ToUeQuat();
			tempTransform6.SetRotation(ref val5);
			CameraSequenceData.TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(TempTransform);
		}
		DefaultPlayParam.PlayedTime += delta * 0.001f;
		((UMovieSceneSequencePlayer)sequencePlayer).PlayToSeconds(DefaultPlayParam.PlayedTime);
		if (DefaultPlayParam.DelayUpdateFrame == DefaultPlayParam.MaxDelayUpdateFrame)
		{
			Rotator cameraActorRotator = CameraActorRotator;
			FRotator val6 = ((AActor)SceneCamera.Camera).K2_GetActorRotation();
			cameraActorRotator.DeepCopy(ref val6);
		}
		if (DefaultPlayParam.FollowSetting.IsFollowTarget && DefaultPlayParam.DelayUpdateFrame >= DefaultPlayParam.MaxDelayUpdateFrame)
		{
			TempVector2.DeepCopy(GetTargetFloorLocation(TargetActorComp));
			Vector tempVector = TempVector3;
			FVectorDouble location = ((AActor)SceneCamera.Camera).D_K2_GetActorLocation();
			tempVector.DeepCopy(ref location);
			TempVector2.SubtractionEqual(TempVector3);
			TempVector2.Normalize(9.99999993922529E-09);
			TempVector2.Rotation((IRotator)(object)TempRotator);
			CameraActorRotator.Vector(TempVector4);
			if (DefaultPlayParam.FollowSetting.IsFollowTargetAngle)
			{
				Quat.FindBetween(TempVector2, TempVector4, TempQuat);
				float num2 = (float)(Math.Acos(Vector.DotProduct(TempVector2, TempVector4)) * 57.295780181884766);
				float num3 = DefaultPlayParam.FollowSetting.AngleFollowSpeed * delta * 0.001f;
				float num4 = ((num3 > 1f || num3 < 0f) ? num2 : (num2 * num3));
				float num5 = MathUtils.Instance.Clamp(num4 / num2, 0f, 1f);
				MathUtils.Instance.SqLerpVector(TempVector4, TempVector2, num5, TempVector2);
				TempVector2.Rotation((IRotator)(object)CameraActorRotator);
			}
			else if (DefaultPlayParam.FollowSetting.IsFollowTargetPitch)
			{
				float pitch = TempRotator.Pitch;
				float pitch2 = CameraActorRotator.Pitch;
				float num6 = MathUtils.Instance.WrapAngle(pitch - pitch2);
				float num7 = DefaultPlayParam.FollowSetting.PitchFollowSpeed * delta * 0.001f;
				float num8 = ((num7 > 1f || num7 < 0f) ? num6 : (num6 * num7));
				CameraActorRotator.Pitch = MathUtils.Instance.WrapAngle(pitch2 + num8);
			}
			else if (DefaultPlayParam.FollowSetting.IsFollowTargetYaw)
			{
				float yaw = TempRotator.Yaw;
				float yaw2 = CameraActorRotator.Yaw;
				float num9 = MathUtils.Instance.WrapAngle(yaw - yaw2);
				float num10 = DefaultPlayParam.FollowSetting.YawFollowSpeed * delta * 0.001f;
				double num11 = ((num10 > 1f || num10 < 0f) ? num9 : (num9 * num10));
				CameraActorRotator.Yaw = (float)MathUtils.Instance.WrapAngle((double)yaw2 + num11);
			}
			((AActor)SceneCamera.Camera).K2_SetActorRotation(CameraActorRotator.ToUeRotator(), true);
		}
		DefaultPlayParam.DelayUpdateFrame++;
		if (ProcessCollistion())
		{
			IsSequenceStopWithFinish = true;
			StopSequence();
		}
		if (DefaultPlayParam.PlayedTime >= DefaultPlayParam.TimeLength)
		{
			IsSequenceStopWithFinish = true;
			StopSequence();
		}
	}

	private static bool IsTargetValid(BaseActorComponent? target)
	{
		if (target != null && ((EntityComponent)target).Valid)
		{
			return target.Owner != null;
		}
		return false;
	}

	private Vector GetTargetFloorLocation(BaseActorComponent target)
	{
		if (target is CharacterActorComponent characterActorComponent)
		{
			return characterActorComponent.FloorLocation;
		}
		TargetFloorLocation.DeepCopy(target.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(target, TargetFloorLocation, 0f - target.ScaledHalfHeight);
		return TargetFloorLocation;
	}

	private bool ProcessCollistion()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent baseActorComponent = DefaultPlayParam?.Target;
		if (IsTargetValid(baseActorComponent))
		{
			SceneSubCamera? sceneCamera = SceneCamera;
			if (sceneCamera != null)
			{
				BP_CineCamera_C? camera = sceneCamera.Camera;
				if (((camera != null) ? new bool?(((UnrealObject)camera).IsValid()) : ((bool?)null)) == true)
				{
					GenerateSphereTrace();
					((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Empty(true);
					((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Add(baseActorComponent.Owner);
					Vector tempVector = TempVector;
					FVectorDouble val = ((AActor)SceneCamera.Camera).D_K2_GetActorLocation();
					tempVector.FromUeVector(ref val);
					TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)baseActorComponent.ActorLocationProxy);
					TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)TempVector);
					return TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "SimpleLevelSequenceActor_CheckCollision_Camera");
				}
			}
		}
		return false;
	}
}
