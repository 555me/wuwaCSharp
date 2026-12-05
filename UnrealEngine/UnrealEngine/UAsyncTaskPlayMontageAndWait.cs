#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskPlayMontageAndWait")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public class UAsyncTaskPlayMontageAndWait : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __ListenRemainForPlayMontage_FunctionParams
	{
		[FieldOffset(0)]
		public nint AnimInstance;

		[FieldOffset(8)]
		public nint MontageToPlay;

		[FieldOffset(16)]
		public float PlayRate;

		[FieldOffset(20)]
		public float StartingPosition;

		[FieldOffset(24)]
		public FName StartingSection;

		[FieldOffset(36)]
		public float RemainedTrigger;

		[FieldOffset(40)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __ListenForPlayMontage_FunctionParams
	{
		[FieldOffset(0)]
		public nint AnimInstance;

		[FieldOffset(8)]
		public nint MontageToPlay;

		[FieldOffset(16)]
		public float PlayRate;

		[FieldOffset(20)]
		public float StartingPosition;

		[FieldOffset(24)]
		public FName StartingSection;

		[FieldOffset(40)]
		public nint __Result;
	}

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

	private static nint __StopMontage_NativeFunctionPtr;

	private static nint __ListenRemainForPlayMontage_NativeFunctionPtr;

	private static nint __ListenForPlayMontage_NativeFunctionPtr;

	private static nint __EndTask_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void StopMontage()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __StopMontage_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static UAsyncTaskPlayMontageAndWait? ListenRemainForPlayMontage(UAnimInstance? AnimInstance, UAnimMontage? MontageToPlay, float PlayRate, float StartingPosition, FName StartingSection, float RemainedTrigger)
	{
		__ListenRemainForPlayMontage_FunctionParams* ptr = (__ListenRemainForPlayMontage_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ListenRemainForPlayMontage_NativeFunctionPtr, ptr);
		ptr->AnimInstance = AnimInstance?.NativePtr ?? IntPtr.Zero;
		ptr->MontageToPlay = MontageToPlay?.NativePtr ?? IntPtr.Zero;
		ptr->PlayRate = PlayRate;
		ptr->StartingPosition = StartingPosition;
		ptr->StartingSection = StartingSection;
		ptr->RemainedTrigger = RemainedTrigger;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ListenRemainForPlayMontage_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskPlayMontageAndWait>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static UAsyncTaskPlayMontageAndWait? ListenForPlayMontage(UAnimInstance? AnimInstance, UAnimMontage? MontageToPlay, float PlayRate, float StartingPosition, FName StartingSection)
	{
		__ListenForPlayMontage_FunctionParams* ptr = (__ListenForPlayMontage_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ListenForPlayMontage_NativeFunctionPtr, ptr);
		ptr->AnimInstance = AnimInstance?.NativePtr ?? IntPtr.Zero;
		ptr->MontageToPlay = MontageToPlay?.NativePtr ?? IntPtr.Zero;
		ptr->PlayRate = PlayRate;
		ptr->StartingPosition = StartingPosition;
		ptr->StartingSection = StartingSection;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ListenForPlayMontage_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskPlayMontageAndWait>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void EndTask()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EndTask_NativeFunctionPtr, null);
	}

	static UAsyncTaskPlayMontageAndWait()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskPlayMontageAndWait");
	}

	protected UAsyncTaskPlayMontageAndWait(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
