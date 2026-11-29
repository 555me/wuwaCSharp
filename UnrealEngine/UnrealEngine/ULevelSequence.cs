#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LevelSequence.LevelSequence")]
[UnrealStructLayout(648, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 648)]
public class ULevelSequence : UMovieSceneSequence, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LevelSequence.LevelSequence";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MovieScene;

	internal static int __PropertyOffset_DirectorClass;

	internal static int __PropertyOffset_bOverrideCenterOffset;

	internal static int __PropertyOffset_DefaultCenterOffset;

	internal static int __PropertyOffset_bUseAnimAudio;

	internal static int __PropertyOffset_KuroSequenceConsoleCommandDataAsset;

	internal static int __PropertyOffset_SequenceDataAsset;

	internal static int __PropertyOffset_CustomGuidToBindingGuidMap;

	private TMap<FGuid, FGuid>? _CustomGuidToBindingGuidMap;

	public unsafe UMovieScene? MovieScene
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieScene>((void**)(NativePtr + __PropertyOffset_MovieScene));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MovieScene), value);
		}
	}

	public unsafe UClassStackOnlyPtr DirectorClass
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_DirectorClass);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_DirectorClass) = value;
		}
	}

	public unsafe bool bOverrideCenterOffset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideCenterOffset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideCenterOffset) = value;
		}
	}

	public unsafe FVector DefaultCenterOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DefaultCenterOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DefaultCenterOffset) = value;
		}
	}

	public unsafe bool bUseAnimAudio
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAnimAudio);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAnimAudio) = value;
		}
	}

	public unsafe UKuroSequenceConsoleCommandDataAsset? KuroSequenceConsoleCommandDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroSequenceConsoleCommandDataAsset>((void**)(NativePtr + __PropertyOffset_KuroSequenceConsoleCommandDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroSequenceConsoleCommandDataAsset), value);
		}
	}

	public unsafe UKuroSequenceConsoleCommandDataAsset? SequenceDataAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroSequenceConsoleCommandDataAsset>((void**)(NativePtr + __PropertyOffset_SequenceDataAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SequenceDataAsset), value);
		}
	}

	public TMap<FGuid, FGuid> CustomGuidToBindingGuidMap
	{
		get
		{
			FastCheckIsValid();
			return _CustomGuidToBindingGuidMap ?? (_CustomGuidToBindingGuidMap = new TMap<FGuid, FGuid>(NativePtr + __PropertyOffset_CustomGuidToBindingGuidMap, this));
		}
		set
		{
			CustomGuidToBindingGuidMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULevelSequence()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULevelSequence(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetCenterOffset(FVector InCenterOffset)
	{
		__SetCenterOffset_Internal(NativePtr, InCenterOffset);
	}

	public void SetAnimAudio(bool Value)
	{
		__SetAnimAudio_Internal(NativePtr, Value);
	}

	public void RemoveMetaDataByClass(UClassStackOnlyPtr InClass)
	{
		__RemoveMetaDataByClass_Internal(NativePtr, InClass._NativePtr);
	}

	public UMovieScene? GetMovieScene()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieScene>(__GetMovieScene_Internal(NativePtr));
	}

	public unsafe bool GetCenterOffset(ref FVector OutCenterOffset)
	{
		fixed (FVector* ptr = &OutCenterOffset)
		{
			void* ptr2 = ptr;
			return __GetCenterOffset_Internal(NativePtr, ref OutCenterOffset);
		}
	}

	public bool GetAnimAudio()
	{
		return __GetAnimAudio_Internal(NativePtr);
	}

	public UObject? FindOrAddMetaDataByClass(UClassStackOnlyPtr InClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__FindOrAddMetaDataByClass_Internal(NativePtr, InClass._NativePtr));
	}

	public UObject? FindMetaDataByClass(UClassStackOnlyPtr InClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__FindMetaDataByClass_Internal(NativePtr, InClass._NativePtr));
	}

	public unsafe bool D_GetCenterOffset(ref FVectorDouble OutCenterOffset)
	{
		fixed (FVectorDouble* ptr = &OutCenterOffset)
		{
			void* ptr2 = ptr;
			return __D_GetCenterOffset_Internal(NativePtr, ref OutCenterOffset);
		}
	}

	public UObject? CopyMetaData(UObject? InMetaData)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__CopyMetaData_Internal(NativePtr, InMetaData?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCenterOffset_Internal(nint @this, FVector InCenterOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimAudio_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveMetaDataByClass_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMovieScene_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCenterOffset_Internal(nint @this, ref FVector OutCenterOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAnimAudio_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindOrAddMetaDataByClass_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindMetaDataByClass_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_GetCenterOffset_Internal(nint @this, ref FVectorDouble OutCenterOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CopyMetaData_Internal(nint @this, nint InMetaData);

	static ULevelSequence()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LevelSequence.LevelSequence");
	}

	protected ULevelSequence(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
