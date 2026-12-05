using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraActor")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class ANiagaraActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OnNiagaraSystemFinished_FunctionParams
	{
		[FieldOffset(0)]
		public nint FinishedComponent;
	}

	public new const string __ObjectPath = "/Script/Niagara.NiagaraActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NiagaraComponent;

	internal static int __PropertyOffset_bDestroyOnSystemFinish;

	internal static byte __PropertyMask_bDestroyOnSystemFinish;

	private static nint __OnNiagaraSystemFinished_NativeFunctionPtr;

	public unsafe UNiagaraComponent? NiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_NiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraComponent), value);
		}
	}

	public unsafe bool bDestroyOnSystemFinish
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDestroyOnSystemFinish) & __PropertyMask_bDestroyOnSystemFinish) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDestroyOnSystemFinish) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDestroyOnSystemFinish) & ~__PropertyMask_bDestroyOnSystemFinish) | (value ? __PropertyMask_bDestroyOnSystemFinish : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ANiagaraActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ANiagaraActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetDestroyOnSystemFinish(bool bShouldDestroyOnSystemFinish)
	{
		__SetDestroyOnSystemFinish_Internal(NativePtr, bShouldDestroyOnSystemFinish);
	}

	[SkipLocalsInit]
	public unsafe void OnNiagaraSystemFinished(UNiagaraComponent? FinishedComponent)
	{
		__OnNiagaraSystemFinished_FunctionParams* ptr = (__OnNiagaraSystemFinished_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnNiagaraSystemFinished_NativeFunctionPtr, ptr);
		ptr->FinishedComponent = FinishedComponent?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnNiagaraSystemFinished_NativeFunctionPtr, ptr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDestroyOnSystemFinish_Internal(nint @this, bool bShouldDestroyOnSystemFinish);

	static ANiagaraActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraActor");
	}

	protected ANiagaraActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
