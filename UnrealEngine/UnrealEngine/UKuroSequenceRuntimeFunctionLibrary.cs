using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroSequenceRuntimeFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroSequenceRuntimeFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroSequenceRuntimeFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSequenceRuntimeFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSequenceRuntimeFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool StopEasingPlayRate(ALevelSequenceActor? SequenceActor, int HandleId, bool JumpToTarget = false)
	{
		return __StopEasingPlayRate_Internal(SequenceActor?.NativePtr ?? IntPtr.Zero, HandleId, JumpToTarget);
	}

	public static bool SetSequenceInUiScene(UMovieSceneSequence? Sequence, bool IsEnable)
	{
		return __SetSequenceInUiScene_Internal(Sequence?.NativePtr ?? IntPtr.Zero, IsEnable);
	}

	public static void SetBindings(ALevelSequenceActor? SequenceActor, in TArray<FMovieSceneObjectBindingID>? Bindings, in TArray<AActor>? Actors, bool bAllowBindingsFromAsset = false)
	{
		__SetBindings_Internal(SequenceActor?.NativePtr ?? IntPtr.Zero, (Bindings ?? new TArray<FMovieSceneObjectBindingID>()).NativePtr, (Actors ?? new TArray<AActor>()).NativePtr, bAllowBindingsFromAsset);
	}

	public static bool SectionContains(UMovieSceneSection? Section, FFrameTime? Frame)
	{
		return __SectionContains_Internal(Section?.NativePtr ?? IntPtr.Zero, (Frame ?? new FFrameTime()).NativePtr);
	}

	public static void SearchAttachAndReattach(UMovieSceneSequence? Sequence, TArray<FName>? InBindingNames, FName Tag)
	{
		__SearchAttachAndReattach_Internal(Sequence?.NativePtr ?? IntPtr.Zero, (InBindingNames ?? new TArray<FName>()).NativePtr, Tag);
	}

	public static void ResetMovieSceneCompiledData(UMovieSceneSequence? Sequence)
	{
		__ResetMovieSceneCompiledData_Internal(Sequence?.NativePtr ?? IntPtr.Zero);
	}

	public static UKuroActorStreamingHandle? RequestActorExternalStreaming(UObject? WorldContextObject, in TArray<FSoftObjectPath>? ActorRefs)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroActorStreamingHandle>(__RequestActorExternalStreaming_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (ActorRefs ?? new TArray<FSoftObjectPath>()).NativePtr));
	}

	public static void MuteTrackByTag(UMovieSceneSequence? Sequence, FName Tag, bool bIsMuted = true)
	{
		__MuteTrackByTag_Internal(Sequence?.NativePtr ?? IntPtr.Zero, Tag, bIsMuted);
	}

	public static void MuteTrackByName(UMovieSceneSequence? Sequence, FName Name, bool bIsMuted = true)
	{
		__MuteTrackByName_Internal(Sequence?.NativePtr ?? IntPtr.Zero, Name, bIsMuted);
	}

	public static bool HandleSeqTexStreaming(ULevelSequence? LevelSequences, bool bStartForceStreamIn, bool bCollectExtraTexture = false)
	{
		return __HandleSeqTexStreaming_Internal(LevelSequences?.NativePtr ?? IntPtr.Zero, bStartForceStreamIn, bCollectExtraTexture);
	}

	public static TArray<UMovieSceneTrack> GetTracks(in FSequencerBindingRuntimeProxy? InBinding)
	{
		return new TArray<UMovieSceneTrack>(__GetTracks_Internal((InBinding ?? new FSequencerBindingRuntimeProxy()).NativePtr), null);
	}

	public static int GetStartFrame(UMovieSceneSection? Section)
	{
		return __GetStartFrame_Internal(Section?.NativePtr ?? IntPtr.Zero);
	}

	public static TArray<FSequencerBindingRuntimeProxy> GetSpawnables(UMovieSceneSequence? Sequence)
	{
		return new TArray<FSequencerBindingRuntimeProxy>(__GetSpawnables_Internal(Sequence?.NativePtr ?? IntPtr.Zero), null);
	}

	public static TArray<UMovieSceneSection> GetSections(UMovieSceneTrack? Track)
	{
		return new TArray<UMovieSceneSection>(__GetSections_Internal(Track?.NativePtr ?? IntPtr.Zero), null);
	}

	public static int GetPlaybackStart(UMovieSceneSequence? Sequence)
	{
		return __GetPlaybackStart_Internal(Sequence?.NativePtr ?? IntPtr.Zero);
	}

	public static int GetPlaybackEnd(UMovieSceneSequence? Sequence)
	{
		return __GetPlaybackEnd_Internal(Sequence?.NativePtr ?? IntPtr.Zero);
	}

	public static UObject? GetObjectTemplate(in FSequencerBindingRuntimeProxy? InBinding)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetObjectTemplate_Internal((InBinding ?? new FSequencerBindingRuntimeProxy()).NativePtr));
	}

	public static TArray<UMovieSceneTrack> GetMasterTracks(UMovieSceneSequence? Sequence)
	{
		return new TArray<UMovieSceneTrack>(__GetMasterTracks_Internal(Sequence?.NativePtr ?? IntPtr.Zero), null);
	}

	public unsafe static bool GetFrameTransformByTag(UMovieSceneSequence? Sequence, FName Tag, int OutsideFrame, ref FTransform OutTransfom)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTransfom;
		bool result = __GetFrameTransformByTag_Internal(Sequence?.NativePtr ?? IntPtr.Zero, Tag, OutsideFrame, ref reference);
		OutTransfom = reference;
		return result;
	}

	public static FTransform GetFrameTransform(UMovieSceneTrack? Track, FFrameTime? Frame)
	{
		return __GetFrameTransform_Internal(Track?.NativePtr ?? IntPtr.Zero, (Frame ?? new FFrameTime()).NativePtr);
	}

	public static float GetFadeAmountAt(UMovieSceneFadeSection? Section, FFrameTime? Frame)
	{
		return __GetFadeAmountAt_Internal(Section?.NativePtr ?? IntPtr.Zero, (Frame ?? new FFrameTime()).NativePtr);
	}

	public static int GetEndFrame(UMovieSceneSection? Section)
	{
		return __GetEndFrame_Internal(Section?.NativePtr ?? IntPtr.Zero);
	}

	public static TArray<UMovieSceneTrack> FindTracksByType(in FSequencerBindingRuntimeProxy? InBinding, TSubclassOf<UMovieSceneTrack> TrackType)
	{
		return new TArray<UMovieSceneTrack>(__FindTracksByType_Internal((InBinding ?? new FSequencerBindingRuntimeProxy()).NativePtr, TrackType._NativePtr), null);
	}

	public static TArray<FMovieSceneObjectBindingID> FindMatchAllTagsBinding(in TArray<FName>? Tags, ULevelSequence? LevelSequence)
	{
		return new TArray<FMovieSceneObjectBindingID>(__FindMatchAllTagsBinding_Internal((Tags ?? new TArray<FName>()).NativePtr, LevelSequence?.NativePtr ?? IntPtr.Zero), null);
	}

	public static TArray<UMovieSceneTrack> FindMasterTracksByType(UMovieSceneSequence? Sequence, TSubclassOf<UMovieSceneTrack> TrackType)
	{
		return new TArray<UMovieSceneTrack>(__FindMasterTracksByType_Internal(Sequence?.NativePtr ?? IntPtr.Zero, TrackType._NativePtr), null);
	}

	public static FSequencerBindingRuntimeProxy FindBindingById(UMovieSceneSequence? Sequence, FGuid BindingId)
	{
		return new FSequencerBindingRuntimeProxy(__FindBindingById_Internal(Sequence?.NativePtr ?? IntPtr.Zero, BindingId), null);
	}

	public static int EasePlayRateTo(ALevelSequenceActor? SequenceActor, float TargetPlayRate, EKuroEasingFuncType EaseType, float Duration, float Exp)
	{
		return __EasePlayRateTo_Internal(SequenceActor?.NativePtr ?? IntPtr.Zero, TargetPlayRate, EaseType, Duration, Exp);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AddOrRemoveRenderAssetsQueryViewInfo(in FVector ViewOrigin, float Duration = 0f, float BoostFactor = 1.2f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StopEasingPlayRate_Internal(nint SequenceActor, int HandleId, bool JumpToTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetSequenceInUiScene_Internal(nint Sequence, bool IsEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBindings_Internal(nint SequenceActor, nint Bindings, nint Actors, bool bAllowBindingsFromAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SectionContains_Internal(nint Section, nint Frame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SearchAttachAndReattach_Internal(nint Sequence, nint InBindingNames, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetMovieSceneCompiledData_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RequestActorExternalStreaming_Internal(nint WorldContextObject, nint ActorRefs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MuteTrackByTag_Internal(nint Sequence, FName Tag, bool bIsMuted);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MuteTrackByName_Internal(nint Sequence, FName Name, bool bIsMuted);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HandleSeqTexStreaming_Internal(nint LevelSequences, bool bStartForceStreamIn, bool bCollectExtraTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTracks_Internal(nint InBinding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetStartFrame_Internal(nint Section);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSpawnables_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSections_Internal(nint Track);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPlaybackStart_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPlaybackEnd_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetObjectTemplate_Internal(nint InBinding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMasterTracks_Internal(nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFrameTransformByTag_Internal(nint Sequence, FName Tag, int OutsideFrame, ref FTransform OutTransfom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetFrameTransform_Internal(nint Track, nint Frame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFadeAmountAt_Internal(nint Section, nint Frame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEndFrame_Internal(nint Section);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindTracksByType_Internal(nint InBinding, nint TrackType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindMatchAllTagsBinding_Internal(nint Tags, nint LevelSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindMasterTracksByType_Internal(nint Sequence, nint TrackType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindBindingById_Internal(nint Sequence, FGuid BindingId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __EasePlayRateTo_Internal(nint SequenceActor, float TargetPlayRate, EKuroEasingFuncType EaseType, float Duration, float Exp);

	static UKuroSequenceRuntimeFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroSequenceRuntimeFunctionLibrary");
	}

	protected UKuroSequenceRuntimeFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
