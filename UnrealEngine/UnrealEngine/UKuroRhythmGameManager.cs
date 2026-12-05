#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameManager")]
[UnrealStructLayout(928, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 928)]
public class UKuroRhythmGameManager : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Tick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SwitchTrackInfinity_FunctionParams
	{
		[FieldOffset(0)]
		public bool bGoLeft;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __SwitchTrack_FunctionParams
	{
		[FieldOffset(0)]
		public bool bGoLeft;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __StopGame_FunctionParams
	{
		[FieldOffset(0)]
		public bool bSuccess;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetShipMovementSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public float InSpeed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SendChartDataToNiagara_FunctionParams
	{
		[FieldOffset(0)]
		public byte InChartData;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __ParseChartDataFromJson_FunctionParams
	{
		[FieldOffset(0)]
		public FString JsonString;

		[FieldOffset(16)]
		public byte OutChartData;

		[FieldOffset(88)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnPlayerInputUp_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroRhythmGameInputType InputType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnPlayerInputDown_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroRhythmGameInputType InputType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnNoteMissed_FunctionParams
	{
		[FieldOffset(0)]
		public int NoteIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsGameRunning_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsGameInitialized_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsFeverActive_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 312)]
	protected ref struct __InitializeGame_FunctionParams
	{
		[FieldOffset(0)]
		public byte InConfig;

		[FieldOffset(272)]
		public byte InSkillEffectParams;

		[FieldOffset(288)]
		public nint InShipActor;

		[FieldOffset(296)]
		public nint InSpline;

		[FieldOffset(304)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HandleHoldScoreUpdated_FunctionParams
	{
		[FieldOffset(0)]
		public int ScoreGained;

		[FieldOffset(4)]
		public int CurrentBeat;
	}

	[StructLayout(LayoutKind.Explicit, Size = 44)]
	protected ref struct __GetStatistics_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetShipController_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __GetHiddenScore_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetGameplayTime_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetGameplayDuration_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 272)]
	protected ref struct __GetGameConfig_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetFeverScore_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCurrentTrackIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetCurrentPhase_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroRhythmGamePhase __Result;
	}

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

	private static nint __Tick_NativeFunctionPtr;

	private static nint __SwitchTrackInfinity_NativeFunctionPtr;

	private static nint __SwitchTrack_NativeFunctionPtr;

	private static nint __StopGame_NativeFunctionPtr;

	private static nint __StartGame_NativeFunctionPtr;

	private static nint __SetShipMovementSpeed_NativeFunctionPtr;

	private static nint __SendChartDataToNiagara_NativeFunctionPtr;

	private static nint __ResumeGame_NativeFunctionPtr;

	private static nint __RestartGame_NativeFunctionPtr;

	private static nint __PauseGame_NativeFunctionPtr;

	private static nint __ParseChartDataFromJson_NativeFunctionPtr;

	private static nint __OnPlayerInputUp_NativeFunctionPtr;

	private static nint __OnPlayerInputDown_NativeFunctionPtr;

	private static nint __OnNoteMissed_NativeFunctionPtr;

	private static nint __IsGameRunning_NativeFunctionPtr;

	private static nint __IsGameInitialized_NativeFunctionPtr;

	private static nint __IsFeverActive_NativeFunctionPtr;

	private static nint __InitializeGame_NativeFunctionPtr;

	private static nint __HandleHoldScoreUpdated_NativeFunctionPtr;

	private static nint __HandleHoldNoteTimeout_NativeFunctionPtr;

	private static nint __HandleHoldNoteInputReleased_NativeFunctionPtr;

	private static nint __GetStatistics_NativeFunctionPtr;

	private static nint __GetShipController_NativeFunctionPtr;

	private static nint __GetHiddenScore_NativeFunctionPtr;

	private static nint __GetGameplayTime_NativeFunctionPtr;

	private static nint __GetGameplayDuration_NativeFunctionPtr;

	private static nint __GetGameConfig_NativeFunctionPtr;

	private static nint __GetFeverScore_NativeFunctionPtr;

	private static nint __GetCurrentTrackIndex_NativeFunctionPtr;

	private static nint __GetCurrentPhase_NativeFunctionPtr;

	private static nint __Cleanup_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void Tick(float DeltaTime)
	{
		__Tick_FunctionParams* ptr = (__Tick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Tick_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Tick_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SwitchTrackInfinity(bool bGoLeft)
	{
		__SwitchTrackInfinity_FunctionParams* ptr = (__SwitchTrackInfinity_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchTrackInfinity_NativeFunctionPtr, ptr);
		ptr->bGoLeft = bGoLeft;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchTrackInfinity_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool SwitchTrack(bool bGoLeft)
	{
		__SwitchTrack_FunctionParams* ptr = (__SwitchTrack_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchTrack_NativeFunctionPtr, ptr);
		ptr->bGoLeft = bGoLeft;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchTrack_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void StopGame(bool bSuccess)
	{
		__StopGame_FunctionParams* ptr = (__StopGame_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StopGame_NativeFunctionPtr, ptr);
		ptr->bSuccess = bSuccess;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StopGame_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void StartGame()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartGame_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void SetShipMovementSpeed(float InSpeed)
	{
		__SetShipMovementSpeed_FunctionParams* ptr = (__SetShipMovementSpeed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetShipMovementSpeed_NativeFunctionPtr, ptr);
		ptr->InSpeed = InSpeed;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetShipMovementSpeed_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SendChartDataToNiagara(in FKuroRhythmChartData? InChartData)
	{
		__SendChartDataToNiagara_FunctionParams* ptr = (__SendChartDataToNiagara_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendChartDataToNiagara_NativeFunctionPtr, ptr);
		if (InChartData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmChartData.StaticStruct(), (nint)(&ptr->InChartData), InChartData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SendChartDataToNiagara_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SendChartDataToNiagara_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void ResumeGame()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ResumeGame_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void RestartGame()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __RestartGame_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void PauseGame()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __PauseGame_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe bool ParseChartDataFromJson(string JsonString, ref FKuroRhythmChartData? OutChartData)
	{
		__ParseChartDataFromJson_FunctionParams* ptr = (__ParseChartDataFromJson_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ParseChartDataFromJson_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->JsonString, JsonString);
		if (OutChartData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmChartData.StaticStruct(), (nint)(&ptr->OutChartData), OutChartData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __ParseChartDataFromJson_NativeFunctionPtr, ptr);
		if (OutChartData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmChartData.StaticStruct(), OutChartData.NativePtr, (nint)(&ptr->OutChartData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__ParseChartDataFromJson_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe void OnPlayerInputUp(EKuroRhythmGameInputType InputType)
	{
		__OnPlayerInputUp_FunctionParams* ptr = (__OnPlayerInputUp_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnPlayerInputUp_NativeFunctionPtr, ptr);
		ptr->InputType = InputType;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnPlayerInputUp_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OnPlayerInputDown(EKuroRhythmGameInputType InputType)
	{
		__OnPlayerInputDown_FunctionParams* ptr = (__OnPlayerInputDown_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnPlayerInputDown_NativeFunctionPtr, ptr);
		ptr->InputType = InputType;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnPlayerInputDown_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OnNoteMissed(int NoteIndex)
	{
		__OnNoteMissed_FunctionParams* ptr = (__OnNoteMissed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnNoteMissed_NativeFunctionPtr, ptr);
		ptr->NoteIndex = NoteIndex;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnNoteMissed_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool IsGameRunning()
	{
		__IsGameRunning_FunctionParams* ptr = (__IsGameRunning_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsGameRunning_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsGameRunning_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsGameInitialized()
	{
		__IsGameInitialized_FunctionParams* ptr = (__IsGameInitialized_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsGameInitialized_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsGameInitialized_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsFeverActive()
	{
		__IsFeverActive_FunctionParams* ptr = (__IsFeverActive_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsFeverActive_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsFeverActive_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool InitializeGame(in FKuroRhythmGameConfig? InConfig, ref TArray<FKuroRhythmSkillEffectParam>? InSkillEffectParams, AActor? InShipActor = null, USplineComponent? InSpline = null)
	{
		__InitializeGame_FunctionParams* ptr = (__InitializeGame_FunctionParams*)(((long)stackalloc byte[327] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitializeGame_NativeFunctionPtr, ptr);
		if (InConfig != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameConfig.StaticStruct(), (nint)(&ptr->InConfig), InConfig.NativePtr);
		}
		TArray<FKuroRhythmSkillEffectParam>? obj = InSkillEffectParams;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InSkillEffectParams));
		}
		ptr->InShipActor = InShipActor?.NativePtr ?? IntPtr.Zero;
		ptr->InSpline = InSpline?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __InitializeGame_NativeFunctionPtr, ptr);
		InSkillEffectParams?.MoveAssign((nint)(&ptr->InSkillEffectParams));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__InitializeGame_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe void HandleHoldScoreUpdated(int ScoreGained, int CurrentBeat)
	{
		__HandleHoldScoreUpdated_FunctionParams* ptr = (__HandleHoldScoreUpdated_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HandleHoldScoreUpdated_NativeFunctionPtr, ptr);
		ptr->ScoreGained = ScoreGained;
		ptr->CurrentBeat = CurrentBeat;
		UnrealReflectionUtils.CallUFunction(NativePtr, __HandleHoldScoreUpdated_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void HandleHoldNoteTimeout()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __HandleHoldNoteTimeout_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void HandleHoldNoteInputReleased()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __HandleHoldNoteInputReleased_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe FKuroRhythmGameStatistics GetStatistics()
	{
		__GetStatistics_FunctionParams* ptr = (__GetStatistics_FunctionParams*)(((long)stackalloc byte[59] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStatistics_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStatistics_NativeFunctionPtr, ptr);
		return new FKuroRhythmGameStatistics((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe UKuroRhythmGameShipController? GetShipController()
	{
		__GetShipController_FunctionParams* ptr = (__GetShipController_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetShipController_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetShipController_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRhythmGameShipController>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe FKuroRhythmGameHiddenScore GetHiddenScore()
	{
		__GetHiddenScore_FunctionParams* ptr = (__GetHiddenScore_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetHiddenScore_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetHiddenScore_NativeFunctionPtr, ptr);
		return new FKuroRhythmGameHiddenScore((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe float GetGameplayTime()
	{
		__GetGameplayTime_FunctionParams* ptr = (__GetGameplayTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGameplayTime_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetGameplayTime_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe float GetGameplayDuration()
	{
		__GetGameplayDuration_FunctionParams* ptr = (__GetGameplayDuration_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGameplayDuration_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetGameplayDuration_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FKuroRhythmGameConfig GetGameConfig()
	{
		__GetGameConfig_FunctionParams* ptr = (__GetGameConfig_FunctionParams*)(((long)stackalloc byte[287] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGameConfig_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetGameConfig_NativeFunctionPtr, ptr);
		return new FKuroRhythmGameConfig((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe int GetFeverScore()
	{
		__GetFeverScore_FunctionParams* ptr = (__GetFeverScore_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetFeverScore_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetFeverScore_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetCurrentTrackIndex()
	{
		__GetCurrentTrackIndex_FunctionParams* ptr = (__GetCurrentTrackIndex_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentTrackIndex_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCurrentTrackIndex_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe EKuroRhythmGamePhase GetCurrentPhase()
	{
		__GetCurrentPhase_FunctionParams* ptr = (__GetCurrentPhase_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentPhase_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCurrentPhase_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void Cleanup()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Cleanup_NativeFunctionPtr, null);
	}

	static UKuroRhythmGameManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRhythmGame.KuroRhythmGameManager");
	}

	protected UKuroRhythmGameManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
