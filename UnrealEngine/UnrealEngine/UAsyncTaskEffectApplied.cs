#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.AsyncTaskEffectApplied")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UAsyncTaskEffectApplied : UBlueprintAsyncActionBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __ListenForEffectApplied_FunctionParams
	{
		[FieldOffset(0)]
		public nint AbilitySystemComponent;

		[FieldOffset(8)]
		public FGameplayTag EffectGameplayTag;

		[FieldOffset(20)]
		public FGameplayTag IgnoreGameplayTag;

		[FieldOffset(32)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/KuroGAS.AsyncTaskEffectApplied";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnEffectApplied;

	private FOnEffectApplied? _OnEffectApplied;

	internal static int __PropertyOffset_ASC;

	private static nint __ListenForEffectApplied_NativeFunctionPtr;

	private static nint __EndTask_NativeFunctionPtr;

	public FOnEffectApplied OnEffectApplied
	{
		get
		{
			FastCheckIsValid();
			return _OnEffectApplied ?? (_OnEffectApplied = new FOnEffectApplied(NativePtr + __PropertyOffset_OnEffectApplied, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEffectApplied, value?.NativePtr ?? 0);
		}
	}

	public unsafe UAbilitySystemComponent? ASC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAbilitySystemComponent>((void**)(NativePtr + __PropertyOffset_ASC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ASC), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAsyncTaskEffectApplied()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAsyncTaskEffectApplied(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static UAsyncTaskEffectApplied? ListenForEffectApplied(UAbilitySystemComponent? AbilitySystemComponent, FGameplayTag EffectGameplayTag, FGameplayTag IgnoreGameplayTag)
	{
		__ListenForEffectApplied_FunctionParams* ptr = (__ListenForEffectApplied_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ListenForEffectApplied_NativeFunctionPtr, ptr);
		ptr->AbilitySystemComponent = AbilitySystemComponent?.NativePtr ?? IntPtr.Zero;
		ptr->EffectGameplayTag = EffectGameplayTag;
		ptr->IgnoreGameplayTag = IgnoreGameplayTag;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ListenForEffectApplied_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAsyncTaskEffectApplied>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void EndTask()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EndTask_NativeFunctionPtr, null);
	}

	static UAsyncTaskEffectApplied()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.AsyncTaskEffectApplied");
	}

	protected UAsyncTaskEffectApplied(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
