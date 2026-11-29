#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIInturnAnimController")]
[UnrealStructLayout(336, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 336)]
public class UUIInturnAnimController : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIInturnAnimController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnFinish;

	private FInturnSequenceEvent? _OnFinish;

	internal static int __PropertyOffset_AnimName;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_bPlayInSameTime;

	internal static int __PropertyOffset_Interval;

	internal static int __PropertyOffset_CustomAnimDuration;

	internal static int __PropertyOffset_bItemDefaultActive;

	internal static int __PropertyOffset_bItemDefaultAlphaZero;

	internal static int __PropertyOffset_PlayFromIndex;

	public FInturnSequenceEvent OnFinish
	{
		get
		{
			FastCheckIsValid();
			return _OnFinish ?? (_OnFinish = new FInturnSequenceEvent(NativePtr + __PropertyOffset_OnFinish, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnFinish, value?.NativePtr ?? 0);
		}
	}

	public unsafe string AnimName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AnimName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AnimName), value);
		}
	}

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public unsafe bool bPlayInSameTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayInSameTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayInSameTime) = value;
		}
	}

	public unsafe float Interval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Interval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Interval) = value;
		}
	}

	public unsafe float CustomAnimDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomAnimDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomAnimDuration) = value;
		}
	}

	public unsafe bool bItemDefaultActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bItemDefaultActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bItemDefaultActive) = value;
		}
	}

	public unsafe bool bItemDefaultAlphaZero
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bItemDefaultAlphaZero);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bItemDefaultAlphaZero) = value;
		}
	}

	public unsafe int PlayFromIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlayFromIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlayFromIndex) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIInturnAnimController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIInturnAnimController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void SetItemDefaultAlphaZero(bool IsItemDefaultAlphaZero)
	{
		__SetItemDefaultAlphaZero_Internal(NativePtr, IsItemDefaultAlphaZero);
	}

	public unsafe void PlayWithItems(in TArray<UUIItem>? SpecChildren, string NewAnimName = "")
	{
		FString NewAnimName2 = FString.AllocTemp(NewAnimName);
		__PlayWithItems_Internal(NativePtr, (SpecChildren ?? new TArray<UUIItem>()).NativePtr, in NewAnimName2);
		FString.NativeDestruct(&NewAnimName2);
	}

	public unsafe void PlayWithActors(in TArray<TWeakObjectPtr<AUIBaseActor>>? SpecChildren, string NewAnimName)
	{
		FString NewAnimName2 = FString.AllocTemp(NewAnimName);
		__PlayWithActors_Internal(NativePtr, (SpecChildren ?? new TArray<TWeakObjectPtr<AUIBaseActor>>()).NativePtr, in NewAnimName2);
		FString.NativeDestruct(&NewAnimName2);
	}

	public void PlayInEditor()
	{
		__PlayInEditor_Internal(NativePtr);
	}

	public unsafe void Play(string NewAnimName = "", int AssignNum = -1, bool bIsScrollViewItem = false)
	{
		FString NewAnimName2 = FString.AllocTemp(NewAnimName);
		__Play_Internal(NativePtr, in NewAnimName2, AssignNum, bIsScrollViewItem);
		FString.NativeDestruct(&NewAnimName2);
	}

	public void OnItemAnimFinish()
	{
		__OnItemAnimFinish_Internal(NativePtr);
	}

	public bool IsPlaying()
	{
		return __IsPlaying_Internal(NativePtr);
	}

	public bool GetItemDefaultAlphaZero()
	{
		return __GetItemDefaultAlphaZero_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetItemDefaultAlphaZero_Internal(nint @this, bool IsItemDefaultAlphaZero);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayWithItems_Internal(nint @this, nint SpecChildren, in FString NewAnimName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayWithActors_Internal(nint @this, nint SpecChildren, in FString NewAnimName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayInEditor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this, in FString NewAnimName, int AssignNum, bool bIsScrollViewItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnItemAnimFinish_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetItemDefaultAlphaZero_Internal(nint @this);

	static UUIInturnAnimController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIInturnAnimController");
	}

	protected UUIInturnAnimController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
