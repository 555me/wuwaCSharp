#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameManager")]
[UnrealStructLayout(928, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 928)]
public class UKuroRhythmGameManager : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnNoteResult;

	private FOnNoteResult? _OnNoteResult;

	internal static int __PropertyOffset_OnAllNotesFinished;

	private FOnAllNotesFinished? _OnAllNotesFinished;

	internal static int __PropertyOffset_OnFeverStateChanged;

	private FOnFeverStateChanged? _OnFeverStateChanged;

	internal static int __PropertyOffset_OnHiddenScoreLevelChanged;

	private FOnHiddenScoreLevelChanged? _OnHiddenScoreLevelChanged;

	internal static int __PropertyOffset_OnFeverScoreChanged;

	private FOnFeverScoreChanged? _OnFeverScoreChanged;

	internal static int __PropertyOffset_OnJumpEvent;

	private FOnJumpEvent? _OnJumpEvent;

	internal static int __PropertyOffset_OnTrackSwitched;

	private FOnTrackSwitched? _OnTrackSwitched;

	internal static int __PropertyOffset_OnHoldScoreUpdated;

	private FOnHoldScoreUpdated? _OnHoldScoreUpdated;

	internal static int __PropertyOffset_OnGameEvent;

	private FOnGameEvent? _OnGameEvent;

	internal static int __PropertyOffset_ShipActor;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_JudgementSystem;

	internal static int __PropertyOffset_ShipController;

	internal static int __PropertyOffset_GameConfig;

	private FKuroRhythmGameConfig? _GameConfig;

	internal static int __PropertyOffset_SkillEffectParams;

	private TArray<FKuroRhythmSkillEffectParam>? _SkillEffectParams;

	internal static int __PropertyOffset_Statistics;

	private FKuroRhythmGameStatistics? _Statistics;

	internal static int __PropertyOffset_ChartNotes;

	private TArray<FKuroRhythmGameNote>? _ChartNotes;

	internal static int __PropertyOffset_CurrentPhase;

	internal static int __PropertyOffset_bInitialized;

	internal static int __PropertyOffset_GameStartTime;

	internal static int __PropertyOffset_PausedTime;

	internal static int __PropertyOffset_GameplayDuration;

	internal static int __PropertyOffset_NoteEventTimeOffset;

	internal static int __PropertyOffset_GameplayTimeOffset;

	internal static int __PropertyOffset_CurrentFeverScore;

	internal static int __PropertyOffset_CurrentHiddenScore;

	private FKuroRhythmGameHiddenScore? _CurrentHiddenScore;

	internal static int __PropertyOffset_bFeverActive;

	internal static int __PropertyOffset_bIgnoreFeverAutoJudge;

	internal static int __PropertyOffset_FeverScoreGlobalMultiple;

	internal static int __PropertyOffset_FeverConsumptionTime;

	internal static int __PropertyOffset_bLineKeyPressed;

	internal static int __PropertyOffset_CurrentTrackIndex;

	internal static int __PropertyOffset_CurrentRoadState;

	internal static int __PropertyOffset_CurrentBPM;

	internal static int __PropertyOffset_CachedInputEvents;

	private TMap<EKuroRhythmGameInputType, FCachedInputState>? _CachedInputEvents;

	public FOnNoteResult OnNoteResult
	{
		get
		{
			FastCheckIsValid();
			return _OnNoteResult ?? (_OnNoteResult = new FOnNoteResult(NativePtr + __PropertyOffset_OnNoteResult, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnNoteResult, value?.NativePtr ?? 0);
		}
	}

	public FOnAllNotesFinished OnAllNotesFinished
	{
		get
		{
			FastCheckIsValid();
			return _OnAllNotesFinished ?? (_OnAllNotesFinished = new FOnAllNotesFinished(NativePtr + __PropertyOffset_OnAllNotesFinished, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAllNotesFinished, value?.NativePtr ?? 0);
		}
	}

	public FOnFeverStateChanged OnFeverStateChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnFeverStateChanged ?? (_OnFeverStateChanged = new FOnFeverStateChanged(NativePtr + __PropertyOffset_OnFeverStateChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnFeverStateChanged, value?.NativePtr ?? 0);
		}
	}

	public FOnHiddenScoreLevelChanged OnHiddenScoreLevelChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnHiddenScoreLevelChanged ?? (_OnHiddenScoreLevelChanged = new FOnHiddenScoreLevelChanged(NativePtr + __PropertyOffset_OnHiddenScoreLevelChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHiddenScoreLevelChanged, value?.NativePtr ?? 0);
		}
	}

	public FOnFeverScoreChanged OnFeverScoreChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnFeverScoreChanged ?? (_OnFeverScoreChanged = new FOnFeverScoreChanged(NativePtr + __PropertyOffset_OnFeverScoreChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnFeverScoreChanged, value?.NativePtr ?? 0);
		}
	}

	public FOnJumpEvent OnJumpEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnJumpEvent ?? (_OnJumpEvent = new FOnJumpEvent(NativePtr + __PropertyOffset_OnJumpEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnJumpEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnTrackSwitched OnTrackSwitched
	{
		get
		{
			FastCheckIsValid();
			return _OnTrackSwitched ?? (_OnTrackSwitched = new FOnTrackSwitched(NativePtr + __PropertyOffset_OnTrackSwitched, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTrackSwitched, value?.NativePtr ?? 0);
		}
	}

	public FOnHoldScoreUpdated OnHoldScoreUpdated
	{
		get
		{
			FastCheckIsValid();
			return _OnHoldScoreUpdated ?? (_OnHoldScoreUpdated = new FOnHoldScoreUpdated(NativePtr + __PropertyOffset_OnHoldScoreUpdated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHoldScoreUpdated, value?.NativePtr ?? 0);
		}
	}

	public FOnGameEvent OnGameEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnGameEvent ?? (_OnGameEvent = new FOnGameEvent(NativePtr + __PropertyOffset_OnGameEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGameEvent, value?.NativePtr ?? 0);
		}
	}

	public unsafe AActor? ShipActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ShipActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ShipActor), value);
		}
	}

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Spline), value);
		}
	}

	public unsafe UKuroRhythmGameJudgement? JudgementSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroRhythmGameJudgement>((void**)(NativePtr + __PropertyOffset_JudgementSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_JudgementSystem), value);
		}
	}

	public unsafe UKuroRhythmGameShipController? ShipController
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroRhythmGameShipController>((void**)(NativePtr + __PropertyOffset_ShipController));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ShipController), value);
		}
	}

	public FKuroRhythmGameConfig GameConfig
	{
		get
		{
			FastCheckIsValid();
			return _GameConfig ?? (_GameConfig = new FKuroRhythmGameConfig(NativePtr + __PropertyOffset_GameConfig, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameConfig.StaticStruct(), NativePtr + __PropertyOffset_GameConfig, value.NativePtr);
		}
	}

	public TArray<FKuroRhythmSkillEffectParam> SkillEffectParams
	{
		get
		{
			FastCheckIsValid();
			return _SkillEffectParams ?? (_SkillEffectParams = new TArray<FKuroRhythmSkillEffectParam>(NativePtr + __PropertyOffset_SkillEffectParams, this));
		}
		set
		{
			SkillEffectParams.CopyAssign(value);
		}
	}

	public FKuroRhythmGameStatistics Statistics
	{
		get
		{
			FastCheckIsValid();
			return _Statistics ?? (_Statistics = new FKuroRhythmGameStatistics(NativePtr + __PropertyOffset_Statistics, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameStatistics.StaticStruct(), NativePtr + __PropertyOffset_Statistics, value.NativePtr);
		}
	}

	public TArray<FKuroRhythmGameNote> ChartNotes
	{
		get
		{
			FastCheckIsValid();
			return _ChartNotes ?? (_ChartNotes = new TArray<FKuroRhythmGameNote>(NativePtr + __PropertyOffset_ChartNotes, this));
		}
		set
		{
			ChartNotes.CopyAssign(value);
		}
	}

	public unsafe EKuroRhythmGamePhase CurrentPhase
	{
		get
		{
			return *(EKuroRhythmGamePhase*)(NativePtr + __PropertyOffset_CurrentPhase);
		}
		set
		{
			*(EKuroRhythmGamePhase*)(NativePtr + __PropertyOffset_CurrentPhase) = value;
		}
	}

	public unsafe bool bInitialized
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInitialized);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInitialized) = value;
		}
	}

	public unsafe float GameStartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GameStartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GameStartTime) = value;
		}
	}

	public unsafe float PausedTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PausedTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PausedTime) = value;
		}
	}

	public unsafe float GameplayDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GameplayDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GameplayDuration) = value;
		}
	}

	public unsafe float NoteEventTimeOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NoteEventTimeOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NoteEventTimeOffset) = value;
		}
	}

	public unsafe float GameplayTimeOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GameplayTimeOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GameplayTimeOffset) = value;
		}
	}

	public unsafe int CurrentFeverScore
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentFeverScore);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentFeverScore) = value;
		}
	}

	public FKuroRhythmGameHiddenScore CurrentHiddenScore
	{
		get
		{
			FastCheckIsValid();
			return _CurrentHiddenScore ?? (_CurrentHiddenScore = new FKuroRhythmGameHiddenScore(NativePtr + __PropertyOffset_CurrentHiddenScore, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameHiddenScore.StaticStruct(), NativePtr + __PropertyOffset_CurrentHiddenScore, value.NativePtr);
		}
	}

	public unsafe bool bFeverActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFeverActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFeverActive) = value;
		}
	}

	public unsafe bool bIgnoreFeverAutoJudge
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreFeverAutoJudge);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreFeverAutoJudge) = value;
		}
	}

	public unsafe float FeverScoreGlobalMultiple
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FeverScoreGlobalMultiple);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FeverScoreGlobalMultiple) = value;
		}
	}

	public unsafe float FeverConsumptionTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FeverConsumptionTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FeverConsumptionTime) = value;
		}
	}

	public unsafe bool bLineKeyPressed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLineKeyPressed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLineKeyPressed) = value;
		}
	}

	public unsafe int CurrentTrackIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentTrackIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentTrackIndex) = value;
		}
	}

	public unsafe EKuroRhythmChartEventType CurrentRoadState
	{
		get
		{
			return *(EKuroRhythmChartEventType*)(NativePtr + __PropertyOffset_CurrentRoadState);
		}
		set
		{
			*(EKuroRhythmChartEventType*)(NativePtr + __PropertyOffset_CurrentRoadState) = value;
		}
	}

	public unsafe float CurrentBPM
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentBPM);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentBPM) = value;
		}
	}

	public TMap<EKuroRhythmGameInputType, FCachedInputState> CachedInputEvents
	{
		get
		{
			FastCheckIsValid();
			return _CachedInputEvents ?? (_CachedInputEvents = new TMap<EKuroRhythmGameInputType, FCachedInputState>(NativePtr + __PropertyOffset_CachedInputEvents, this));
		}
		set
		{
			CachedInputEvents.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRhythmGameManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRhythmGameManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Tick(float DeltaTime)
	{
		__Tick_Internal(NativePtr, DeltaTime);
	}

	public void SwitchTrackInfinity(bool bGoLeft)
	{
		__SwitchTrackInfinity_Internal(NativePtr, bGoLeft);
	}

	public bool SwitchTrack(bool bGoLeft)
	{
		return __SwitchTrack_Internal(NativePtr, bGoLeft);
	}

	public void StopGame(bool bSuccess)
	{
		__StopGame_Internal(NativePtr, bSuccess);
	}

	public void StartGame()
	{
		__StartGame_Internal(NativePtr);
	}

	public void SetShipMovementSpeed(float InSpeed)
	{
		__SetShipMovementSpeed_Internal(NativePtr, InSpeed);
	}

	public void SendChartDataToNiagara(in FKuroRhythmChartData? InChartData)
	{
		__SendChartDataToNiagara_Internal(NativePtr, (InChartData ?? new FKuroRhythmChartData()).NativePtr);
	}

	public void ResumeGame()
	{
		__ResumeGame_Internal(NativePtr);
	}

	public void RestartGame()
	{
		__RestartGame_Internal(NativePtr);
	}

	public void PauseGame()
	{
		__PauseGame_Internal(NativePtr);
	}

	public unsafe bool ParseChartDataFromJson(string JsonString, ref FKuroRhythmChartData? OutChartData)
	{
		FString JsonString2 = FString.AllocTemp(JsonString);
		bool result = __ParseChartDataFromJson_Internal(NativePtr, in JsonString2, (OutChartData ?? new FKuroRhythmChartData()).NativePtr);
		FString.NativeDestruct(&JsonString2);
		return result;
	}

	public void OnPlayerInputUp(EKuroRhythmGameInputType InputType)
	{
		__OnPlayerInputUp_Internal(NativePtr, InputType);
	}

	public void OnPlayerInputDown(EKuroRhythmGameInputType InputType)
	{
		__OnPlayerInputDown_Internal(NativePtr, InputType);
	}

	public void OnNoteMissed(int NoteIndex)
	{
		__OnNoteMissed_Internal(NativePtr, NoteIndex);
	}

	public bool IsGameRunning()
	{
		return __IsGameRunning_Internal(NativePtr);
	}

	public bool IsGameInitialized()
	{
		return __IsGameInitialized_Internal(NativePtr);
	}

	public bool IsFeverActive()
	{
		return __IsFeverActive_Internal(NativePtr);
	}

	public bool InitializeGame(in FKuroRhythmGameConfig? InConfig, ref TArray<FKuroRhythmSkillEffectParam>? InSkillEffectParams, AActor? InShipActor = null, USplineComponent? InSpline = null)
	{
		return __InitializeGame_Internal(NativePtr, (InConfig ?? new FKuroRhythmGameConfig()).NativePtr, (InSkillEffectParams ?? new TArray<FKuroRhythmSkillEffectParam>()).NativePtr, InShipActor?.NativePtr ?? IntPtr.Zero, InSpline?.NativePtr ?? IntPtr.Zero);
	}

	public void HandleHoldScoreUpdated(int ScoreGained, int CurrentBeat)
	{
		__HandleHoldScoreUpdated_Internal(NativePtr, ScoreGained, CurrentBeat);
	}

	public void HandleHoldNoteTimeout()
	{
		__HandleHoldNoteTimeout_Internal(NativePtr);
	}

	public void HandleHoldNoteInputReleased()
	{
		__HandleHoldNoteInputReleased_Internal(NativePtr);
	}

	public FKuroRhythmGameStatistics GetStatistics()
	{
		return new FKuroRhythmGameStatistics(__GetStatistics_Internal(NativePtr), null);
	}

	public UKuroRhythmGameShipController? GetShipController()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRhythmGameShipController>(__GetShipController_Internal(NativePtr));
	}

	public FKuroRhythmGameHiddenScore GetHiddenScore()
	{
		return new FKuroRhythmGameHiddenScore(__GetHiddenScore_Internal(NativePtr), null);
	}

	public float GetGameplayTime()
	{
		return __GetGameplayTime_Internal(NativePtr);
	}

	public float GetGameplayDuration()
	{
		return __GetGameplayDuration_Internal(NativePtr);
	}

	public FKuroRhythmGameConfig GetGameConfig()
	{
		return new FKuroRhythmGameConfig(__GetGameConfig_Internal(NativePtr), null);
	}

	public int GetFeverScore()
	{
		return __GetFeverScore_Internal(NativePtr);
	}

	public int GetCurrentTrackIndex()
	{
		return __GetCurrentTrackIndex_Internal(NativePtr);
	}

	public EKuroRhythmGamePhase GetCurrentPhase()
	{
		return __GetCurrentPhase_Internal(NativePtr);
	}

	public void Cleanup()
	{
		__Cleanup_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Tick_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchTrackInfinity_Internal(nint @this, bool bGoLeft);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SwitchTrack_Internal(nint @this, bool bGoLeft);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopGame_Internal(nint @this, bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartGame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShipMovementSpeed_Internal(nint @this, float InSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendChartDataToNiagara_Internal(nint @this, nint InChartData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeGame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartGame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseGame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ParseChartDataFromJson_Internal(nint @this, in FString JsonString, nint OutChartData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPlayerInputUp_Internal(nint @this, EKuroRhythmGameInputType InputType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPlayerInputDown_Internal(nint @this, EKuroRhythmGameInputType InputType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnNoteMissed_Internal(nint @this, int NoteIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGameRunning_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGameInitialized_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFeverActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitializeGame_Internal(nint @this, nint InConfig, nint InSkillEffectParams, nint InShipActor, nint InSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleHoldScoreUpdated_Internal(nint @this, int ScoreGained, int CurrentBeat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleHoldNoteTimeout_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleHoldNoteInputReleased_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStatistics_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetShipController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetHiddenScore_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGameplayTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGameplayDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameConfig_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFeverScore_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCurrentTrackIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroRhythmGamePhase __GetCurrentPhase_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Cleanup_Internal(nint @this);

	static UKuroRhythmGameManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRhythmGame.KuroRhythmGameManager");
	}

	protected UKuroRhythmGameManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
