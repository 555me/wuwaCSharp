#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneDialogueSubsystem")]
[UnrealStructLayout(560, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 560)]
public class UMovieSceneDialogueSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneDialogueSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnShowDialogue;

	private FOnDialogueEvent? _OnShowDialogue;

	internal static int __PropertyOffset_OnShowDialogueWithUnison;

	private FOnDialogueWithUnisonEvent? _OnShowDialogueWithUnison;

	internal static int __PropertyOffset_OnShowDialogueAudio;

	private FOnDialogueAudioEvent? _OnShowDialogueAudio;

	internal static int __PropertyOffset_QteManager;

	internal static int __PropertyOffset_AutoTransformActor;

	internal static int __PropertyOffset_AutoTransformDataTrack;

	internal static int __PropertyOffset_AutoTransformPropertyTracks;

	private TArray<UMovieScenePropertyTrack>? _AutoTransformPropertyTracks;

	public FOnDialogueEvent OnShowDialogue
	{
		get
		{
			FastCheckIsValid();
			return _OnShowDialogue ?? (_OnShowDialogue = new FOnDialogueEvent(NativePtr + __PropertyOffset_OnShowDialogue, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnShowDialogue, value?.NativePtr ?? 0);
		}
	}

	public FOnDialogueWithUnisonEvent OnShowDialogueWithUnison
	{
		get
		{
			FastCheckIsValid();
			return _OnShowDialogueWithUnison ?? (_OnShowDialogueWithUnison = new FOnDialogueWithUnisonEvent(NativePtr + __PropertyOffset_OnShowDialogueWithUnison, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnShowDialogueWithUnison, value?.NativePtr ?? 0);
		}
	}

	public FOnDialogueAudioEvent OnShowDialogueAudio
	{
		get
		{
			FastCheckIsValid();
			return _OnShowDialogueAudio ?? (_OnShowDialogueAudio = new FOnDialogueAudioEvent(NativePtr + __PropertyOffset_OnShowDialogueAudio, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnShowDialogueAudio, value?.NativePtr ?? 0);
		}
	}

	public unsafe UMovieSceneQteManager? QteManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneQteManager>((void**)(NativePtr + __PropertyOffset_QteManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_QteManager), value);
		}
	}

	public unsafe AActor? AutoTransformActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_AutoTransformActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AutoTransformActor), value);
		}
	}

	public unsafe UMovieScene3DTransformTrack? AutoTransformDataTrack
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieScene3DTransformTrack>((void**)(NativePtr + __PropertyOffset_AutoTransformDataTrack));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AutoTransformDataTrack), value);
		}
	}

	public TArray<UMovieScenePropertyTrack> AutoTransformPropertyTracks
	{
		get
		{
			FastCheckIsValid();
			return _AutoTransformPropertyTracks ?? (_AutoTransformPropertyTracks = new TArray<UMovieScenePropertyTrack>(NativePtr + __PropertyOffset_AutoTransformPropertyTracks, this));
		}
		set
		{
			AutoTransformPropertyTracks.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneDialogueSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneDialogueSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool TryGetAutoTransformByOffsetTime(ref FTransform OutTrans, float OffsetTime, bool bApplyCameraProperties = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutTrans;
		bool result = __TryGetAutoTransformByOffsetTime_Internal(NativePtr, ref reference, OffsetTime, bApplyCameraProperties);
		OutTrans = reference;
		return result;
	}

	public unsafe void ShowDialogueAudio(bool bShow, string AudioKey, int AudioTransitionDuration)
	{
		FString AudioKey2 = FString.AllocTemp(AudioKey);
		__ShowDialogueAudio_Internal(NativePtr, bShow, in AudioKey2, AudioTransitionDuration);
		FString.NativeDestruct(&AudioKey2);
	}

	public void ShowDialogue(bool bShow, in FText DialogueID, int GuardTime, int AudioDelay, int AudioTransitionDuration, ELanguageAudio LanguageType, int AutoPlayDelay, in TArray<int>? UnisonIdList)
	{
		__ShowDialogue_Internal(NativePtr, bShow, DialogueID?.NativePtr ?? IntPtr.Zero, GuardTime, AudioDelay, AudioTransitionDuration, LanguageType, AutoPlayDelay, (UnisonIdList ?? new TArray<int>()).NativePtr);
	}

	public UMovieSceneQteManager? GetQteManager()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieSceneQteManager>(__GetQteManager_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryGetAutoTransformByOffsetTime_Internal(nint @this, ref FTransform OutTrans, float OffsetTime, bool bApplyCameraProperties);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowDialogueAudio_Internal(nint @this, bool bShow, in FString AudioKey, int AudioTransitionDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowDialogue_Internal(nint @this, bool bShow, nint DialogueID, int GuardTime, int AudioDelay, int AudioTransitionDuration, ELanguageAudio LanguageType, int AutoPlayDelay, nint UnisonIdList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetQteManager_Internal(nint @this);

	static UMovieSceneDialogueSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneDialogueSubsystem");
	}

	protected UMovieSceneDialogueSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
