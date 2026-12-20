#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskPlayMontageAndWait")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public class UAsyncTaskPlayMontageAndWait : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskPlayMontageAndWait";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EndCallback;

	private FOnMontagePlayCallback? _EndCallback;

	internal static int __PropertyOffset_BlendOutCallback;

	private FOnMontagePlayCallback? _BlendOutCallback;

	internal static int __PropertyOffset_RemainCallback;

	private FOnMontageRemainCallback? _RemainCallback;

	internal static int __PropertyOffset_MontageLength;

	internal static int __PropertyOffset_AnimInstance;

	internal static int __PropertyOffset_MontageToPlay;

	public FOnMontagePlayCallback EndCallback
	{
		get
		{
			FastCheckIsValid();
			return _EndCallback ?? (_EndCallback = new FOnMontagePlayCallback(NativePtr + __PropertyOffset_EndCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_EndCallback, value?.NativePtr ?? 0);
		}
	}

	public FOnMontagePlayCallback BlendOutCallback
	{
		get
		{
			FastCheckIsValid();
			return _BlendOutCallback ?? (_BlendOutCallback = new FOnMontagePlayCallback(NativePtr + __PropertyOffset_BlendOutCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_BlendOutCallback, value?.NativePtr ?? 0);
		}
	}

	public FOnMontageRemainCallback RemainCallback
	{
		get
		{
			FastCheckIsValid();
			return _RemainCallback ?? (_RemainCallback = new FOnMontageRemainCallback(NativePtr + __PropertyOffset_RemainCallback, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_RemainCallback, value?.NativePtr ?? 0);
		}
	}

	public unsafe float MontageLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MontageLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MontageLength) = value;
		}
	}

	public unsafe UAnimInstance? AnimInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimInstance>((void**)(NativePtr + __PropertyOffset_AnimInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimInstance), value);
		}
	}

	public unsafe UAnimMontage? MontageToPlay
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(NativePtr + __PropertyOffset_MontageToPlay));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MontageToPlay), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAsyncTaskPlayMontageAndWait()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAsyncTaskPlayMontageAndWait(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopMontage()
	{
		__StopMontage_Internal(NativePtr);
	}

	public static UAsyncTaskPlayMontageAndWait? ListenRemainForPlayMontage(UAnimInstance? AnimInstance, UAnimMontage? MontageToPlay, float PlayRate, float StartingPosition, FName StartingSection, float RemainedTrigger)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskPlayMontageAndWait>(__ListenRemainForPlayMontage_Internal(AnimInstance?.NativePtr ?? IntPtr.Zero, MontageToPlay?.NativePtr ?? IntPtr.Zero, PlayRate, StartingPosition, StartingSection, RemainedTrigger));
	}

	public static UAsyncTaskPlayMontageAndWait? ListenForPlayMontage(UAnimInstance? AnimInstance, UAnimMontage? MontageToPlay, float PlayRate, float StartingPosition, FName StartingSection)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskPlayMontageAndWait>(__ListenForPlayMontage_Internal(AnimInstance?.NativePtr ?? IntPtr.Zero, MontageToPlay?.NativePtr ?? IntPtr.Zero, PlayRate, StartingPosition, StartingSection));
	}

	public void EndTask()
	{
		__EndTask_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ListenRemainForPlayMontage_Internal(nint AnimInstance, nint MontageToPlay, float PlayRate, float StartingPosition, FName StartingSection, float RemainedTrigger);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ListenForPlayMontage_Internal(nint AnimInstance, nint MontageToPlay, float PlayRate, float StartingPosition, FName StartingSection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndTask_Internal(nint @this);

	static UAsyncTaskPlayMontageAndWait()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskPlayMontageAndWait");
	}

	protected UAsyncTaskPlayMontageAndWait(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
