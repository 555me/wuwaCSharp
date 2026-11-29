#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIBaseActor")]
[UnrealStructLayout(1664, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1664)]
public abstract class AUIBaseActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIBaseActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CurBindingSeqActors;

	private TMap<FSoftObjectPath, ALevelSequenceActor>? _CurBindingSeqActors;

	internal static int __PropertyOffset_OnSequencePlayEvent;

	private FOnSequencePlayEvent? _OnSequencePlayEvent;

	internal static int __PropertyOffset_OnPreDestroyed;

	private FUIBaseActorPreDestroyedSignature? _OnPreDestroyed;

	internal static int __PropertyOffset_LGUIGuid;

	internal static int __PropertyOffset_AllSequencePlayContexts;

	private TMap<FSoftObjectPath, USequencePlayContext>? _AllSequencePlayContexts;

	internal static int __PropertyOffset_PlayContextsByKey;

	private TMap<string, USequencePlayContext>? _PlayContextsByKey;

	public TMap<FSoftObjectPath, ALevelSequenceActor> CurBindingSeqActors
	{
		get
		{
			FastCheckIsValid();
			return _CurBindingSeqActors ?? (_CurBindingSeqActors = new TMap<FSoftObjectPath, ALevelSequenceActor>(NativePtr + __PropertyOffset_CurBindingSeqActors, this));
		}
		set
		{
			CurBindingSeqActors.CopyAssign(value);
		}
	}

	public FOnSequencePlayEvent OnSequencePlayEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnSequencePlayEvent ?? (_OnSequencePlayEvent = new FOnSequencePlayEvent(NativePtr + __PropertyOffset_OnSequencePlayEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSequencePlayEvent, value?.NativePtr ?? 0);
		}
	}

	public FUIBaseActorPreDestroyedSignature OnPreDestroyed
	{
		get
		{
			FastCheckIsValid();
			return _OnPreDestroyed ?? (_OnPreDestroyed = new FUIBaseActorPreDestroyedSignature(NativePtr + __PropertyOffset_OnPreDestroyed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPreDestroyed, value?.NativePtr ?? 0);
		}
	}

	public unsafe FGuid LGUIGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_LGUIGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_LGUIGuid) = value;
		}
	}

	public TMap<FSoftObjectPath, USequencePlayContext> AllSequencePlayContexts
	{
		get
		{
			FastCheckIsValid();
			return _AllSequencePlayContexts ?? (_AllSequencePlayContexts = new TMap<FSoftObjectPath, USequencePlayContext>(NativePtr + __PropertyOffset_AllSequencePlayContexts, this));
		}
		set
		{
			AllSequencePlayContexts.CopyAssign(value);
		}
	}

	public TMap<string, USequencePlayContext> PlayContextsByKey
	{
		get
		{
			FastCheckIsValid();
			return _PlayContextsByKey ?? (_PlayContextsByKey = new TMap<string, USequencePlayContext>(NativePtr + __PropertyOffset_PlayContextsByKey, this));
		}
		set
		{
			PlayContextsByKey.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public unsafe void StopSequenceByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__StopSequenceByKey_Internal(NativePtr, in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe void SequencePlayReverseByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__SequencePlayReverseByKey_Internal(NativePtr, in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe void SequenceJumpToSecondByKey(string Name, in FFrameTime? Time)
	{
		FString Name2 = FString.AllocTemp(Name);
		__SequenceJumpToSecondByKey_Internal(NativePtr, in Name2, (Time ?? new FFrameTime()).NativePtr);
		FString.NativeDestruct(&Name2);
	}

	public void SequenceJumpToEnd(in FSoftObjectPath? SoftPath)
	{
		__SequenceJumpToEnd_Internal(NativePtr, (SoftPath ?? new FSoftObjectPath()).NativePtr);
	}

	public unsafe void ResumeSequenceByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__ResumeSequenceByKey_Internal(NativePtr, in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe void ReplaySequenceByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__ReplaySequenceByKey_Internal(NativePtr, in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe void PlayLevelSequenceByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__PlayLevelSequenceByKey_Internal(NativePtr, in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe void PauseSequenceByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__PauseSequenceByKey_Internal(NativePtr, in Name2);
		FString.NativeDestruct(&Name2);
	}

	public unsafe void LoadSequenceAssetAsyncByKey(string Key, in FSequenceLoadedEvent? OnLoaded)
	{
		FString Key2 = FString.AllocTemp(Key);
		__LoadSequenceAssetAsyncByKey_Internal(NativePtr, in Key2, OnLoaded?.NativePtr ?? 0);
		FString.NativeDestruct(&Key2);
	}

	public UUIItem? GetUIItem()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetUIItem_Internal(NativePtr));
	}

	public unsafe ALevelSequenceActor? GetSequencePlayerByKey(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		ALevelSequenceActor? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ALevelSequenceActor>(__GetSequencePlayerByKey_Internal(NativePtr, in Name2));
		FString.NativeDestruct(&Name2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe USequencePlayContext? GetSequencePlayContextOfKey(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		USequencePlayContext? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USequencePlayContext>(__GetSequencePlayContextOfKey_Internal(NativePtr, in Key2));
		FString.NativeDestruct(&Key2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe FSequenceInfo GetSeqInfoByKey(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		FSequenceInfo result = new FSequenceInfo(__GetSeqInfoByKey_Internal(NativePtr, in Key2), null);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe void ExecuteSequencePlayEvent(string sequenceName, string eventName)
	{
		FString sequenceName2 = FString.AllocTemp(sequenceName);
		FString eventName2 = FString.AllocTemp(eventName);
		__ExecuteSequencePlayEvent_Internal(NativePtr, in sequenceName2, in eventName2);
		FString.NativeDestruct(&sequenceName2);
		FString.NativeDestruct(&eventName2);
	}

	public void ClearAllSequence()
	{
		__ClearAllSequence_Internal(NativePtr);
	}

	public void CleanIdleAnimSeqActorCache()
	{
		__CleanIdleAnimSeqActorCache_Internal(NativePtr);
	}

	public void ActivateAllChildrenInteraction()
	{
		__ActivateAllChildrenInteraction_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopSequenceByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SequencePlayReverseByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SequenceJumpToSecondByKey_Internal(nint @this, in FString Name, nint Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SequenceJumpToEnd_Internal(nint @this, nint SoftPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeSequenceByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReplaySequenceByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayLevelSequenceByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseSequenceByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadSequenceAssetAsyncByKey_Internal(nint @this, in FString Key, nint OnLoaded);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetUIItem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequencePlayerByKey_Internal(nint @this, in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequencePlayContextOfKey_Internal(nint @this, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSeqInfoByKey_Internal(nint @this, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteSequencePlayEvent_Internal(nint @this, in FString sequenceName, in FString eventName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAllSequence_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CleanIdleAnimSeqActorCache_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActivateAllChildrenInteraction_Internal(nint @this);

	static AUIBaseActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIBaseActor");
	}

	protected AUIBaseActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected AUIBaseActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
