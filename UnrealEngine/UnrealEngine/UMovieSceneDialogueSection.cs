#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneDialogueSection")]
[UnrealStructLayout(528, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 528)]
public class UMovieSceneDialogueSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetTargetBindingNameOptions_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetEmotionNames_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneDialogueSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DialogueInfo;

	private FText? _DialogueInfo;

	internal static int __PropertyOffset_Index;

	internal static int __PropertyOffset_SpeakerName;

	private FText? _SpeakerName;

	internal static int __PropertyOffset_SpeakerID;

	internal static int __PropertyOffset_DialogueID;

	private FText? _DialogueID;

	internal static int __PropertyOffset_DialogueInfos;

	private TArray<FText>? _DialogueInfos;

	internal static int __PropertyOffset_OptionInfos;

	private TArray<FText>? _OptionInfos;

	internal static int __PropertyOffset_GuardTime;

	internal static int __PropertyOffset_AudioDelay;

	internal static int __PropertyOffset_AudioTransitionDuration;

	internal static int __PropertyOffset_LanguageType;

	internal static int __PropertyOffset_QteId;

	internal static int __PropertyOffset_AutoPlayDelay;

	internal static int __PropertyOffset_EnableGuardTime;

	internal static int __PropertyOffset_EnableAutoPlayDelay;

	internal static int __PropertyOffset_UnisonIdList;

	private TArray<int>? _UnisonIdList;

	internal static int __PropertyOffset_Emotion;

	private static nint __GetTargetBindingNameOptions_NativeFunctionPtr;

	private static nint __GetEmotionNames_NativeFunctionPtr;

	private static nint __CreateAutoMouthAnimation_NativeFunctionPtr;

	public unsafe FText DialogueInfo
	{
		get
		{
			FastCheckIsValid();
			return _DialogueInfo ?? (_DialogueInfo = new FText(NativePtr + __PropertyOffset_DialogueInfo, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_DialogueInfo), (void*)value.NativePtr);
		}
	}

	public unsafe int Index
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Index);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Index) = value;
		}
	}

	public unsafe FText SpeakerName
	{
		get
		{
			FastCheckIsValid();
			return _SpeakerName ?? (_SpeakerName = new FText(NativePtr + __PropertyOffset_SpeakerName, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_SpeakerName), (void*)value.NativePtr);
		}
	}

	public unsafe int SpeakerID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpeakerID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpeakerID) = value;
		}
	}

	public unsafe FText DialogueID
	{
		get
		{
			FastCheckIsValid();
			return _DialogueID ?? (_DialogueID = new FText(NativePtr + __PropertyOffset_DialogueID, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_DialogueID), (void*)value.NativePtr);
		}
	}

	public TArray<FText> DialogueInfos
	{
		get
		{
			FastCheckIsValid();
			return _DialogueInfos ?? (_DialogueInfos = new TArray<FText>(NativePtr + __PropertyOffset_DialogueInfos, this));
		}
		set
		{
			DialogueInfos.CopyAssign(value);
		}
	}

	public TArray<FText> OptionInfos
	{
		get
		{
			FastCheckIsValid();
			return _OptionInfos ?? (_OptionInfos = new TArray<FText>(NativePtr + __PropertyOffset_OptionInfos, this));
		}
		set
		{
			OptionInfos.CopyAssign(value);
		}
	}

	public unsafe int GuardTime
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GuardTime);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GuardTime) = value;
		}
	}

	public unsafe int AudioDelay
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AudioDelay);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AudioDelay) = value;
		}
	}

	public unsafe int AudioTransitionDuration
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AudioTransitionDuration);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AudioTransitionDuration) = value;
		}
	}

	public unsafe ELanguageAudio LanguageType
	{
		get
		{
			return *(ELanguageAudio*)(NativePtr + __PropertyOffset_LanguageType);
		}
		set
		{
			*(ELanguageAudio*)(NativePtr + __PropertyOffset_LanguageType) = value;
		}
	}

	public unsafe int QteId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_QteId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_QteId) = value;
		}
	}

	public unsafe int AutoPlayDelay
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AutoPlayDelay);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AutoPlayDelay) = value;
		}
	}

	public unsafe bool EnableGuardTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableGuardTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableGuardTime) = value;
		}
	}

	public unsafe bool EnableAutoPlayDelay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableAutoPlayDelay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableAutoPlayDelay) = value;
		}
	}

	public TArray<int> UnisonIdList
	{
		get
		{
			FastCheckIsValid();
			return _UnisonIdList ?? (_UnisonIdList = new TArray<int>(NativePtr + __PropertyOffset_UnisonIdList, this));
		}
		set
		{
			UnisonIdList.CopyAssign(value);
		}
	}

	public unsafe FName Emotion
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Emotion);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Emotion) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneDialogueSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneDialogueSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe TArray<string> GetTargetBindingNameOptions()
	{
		__GetTargetBindingNameOptions_FunctionParams* ptr = (__GetTargetBindingNameOptions_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTargetBindingNameOptions_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTargetBindingNameOptions_NativeFunctionPtr, ptr);
		TArray<string> result = new TArray<string>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetTargetBindingNameOptions_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<string> GetEmotionNames()
	{
		__GetEmotionNames_FunctionParams* ptr = (__GetEmotionNames_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEmotionNames_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEmotionNames_NativeFunctionPtr, ptr);
		TArray<string> result = new TArray<string>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetEmotionNames_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe void CreateAutoMouthAnimation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __CreateAutoMouthAnimation_NativeFunctionPtr, null);
	}

	static UMovieSceneDialogueSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneDialogueSection");
	}

	protected UMovieSceneDialogueSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
