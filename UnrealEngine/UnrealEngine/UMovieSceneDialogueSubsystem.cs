#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneDialogueSubsystem")]
[UnrealStructLayout(560, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 560)]
public class UMovieSceneDialogueSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __TryGetAutoTransformByOffsetTime_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform OutTrans;

		[FieldOffset(48)]
		public float OffsetTime;

		[FieldOffset(52)]
		public bool bApplyCameraProperties;

		[FieldOffset(53)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ShowDialogueAudio_FunctionParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public FString AudioKey;

		[FieldOffset(24)]
		public int AudioTransitionDuration;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __ShowDialogue_FunctionParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public byte DialogueID;

		[FieldOffset(32)]
		public int GuardTime;

		[FieldOffset(36)]
		public int AudioDelay;

		[FieldOffset(40)]
		public int AudioTransitionDuration;

		[FieldOffset(44)]
		public ELanguageAudio LanguageType;

		[FieldOffset(48)]
		public int AutoPlayDelay;

		[FieldOffset(56)]
		public byte UnisonIdList;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetQteManager_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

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

	private static nint __TryGetAutoTransformByOffsetTime_NativeFunctionPtr;

	private static nint __ShowDialogueAudio_NativeFunctionPtr;

	private static nint __ShowDialogue_NativeFunctionPtr;

	private static nint __GetQteManager_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe bool TryGetAutoTransformByOffsetTime(ref FTransform OutTrans, float OffsetTime, bool bApplyCameraProperties = false)
	{
		__TryGetAutoTransformByOffsetTime_FunctionParams* ptr = (__TryGetAutoTransformByOffsetTime_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TryGetAutoTransformByOffsetTime_NativeFunctionPtr, ptr);
		ptr->OutTrans = OutTrans;
		ptr->OffsetTime = OffsetTime;
		ptr->bApplyCameraProperties = bApplyCameraProperties;
		UnrealReflectionUtils.CallUFunction(NativePtr, __TryGetAutoTransformByOffsetTime_NativeFunctionPtr, ptr);
		OutTrans = ptr->OutTrans;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void ShowDialogueAudio(bool bShow, string AudioKey, int AudioTransitionDuration)
	{
		__ShowDialogueAudio_FunctionParams* ptr = (__ShowDialogueAudio_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowDialogueAudio_NativeFunctionPtr, ptr);
		ptr->bShow = bShow;
		FString.CopyFrom(&ptr->AudioKey, AudioKey);
		ptr->AudioTransitionDuration = AudioTransitionDuration;
		UnrealReflectionUtils.CallUFunction(NativePtr, __ShowDialogueAudio_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ShowDialogueAudio_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void ShowDialogue(bool bShow, in FText DialogueID, int GuardTime, int AudioDelay, int AudioTransitionDuration, ELanguageAudio LanguageType, int AutoPlayDelay, in TArray<int>? UnisonIdList)
	{
		__ShowDialogue_FunctionParams* ptr = (__ShowDialogue_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowDialogue_NativeFunctionPtr, ptr);
		ptr->bShow = bShow;
		FText.NativeMove(&ptr->DialogueID, (void*)DialogueID.NativePtr);
		ptr->GuardTime = GuardTime;
		ptr->AudioDelay = AudioDelay;
		ptr->AudioTransitionDuration = AudioTransitionDuration;
		ptr->LanguageType = LanguageType;
		ptr->AutoPlayDelay = AutoPlayDelay;
		TArray<int>? obj = UnisonIdList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->UnisonIdList));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __ShowDialogue_NativeFunctionPtr, ptr);
		UnisonIdList?.MoveAssign((nint)(&ptr->UnisonIdList));
		UnrealReflectionUtils.DestroyStruct(__ShowDialogue_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe UMovieSceneQteManager? GetQteManager()
	{
		__GetQteManager_FunctionParams* ptr = (__GetQteManager_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetQteManager_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetQteManager_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieSceneQteManager>(ptr->__Result);
	}

	static UMovieSceneDialogueSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneDialogueSubsystem");
	}

	protected UMovieSceneDialogueSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
