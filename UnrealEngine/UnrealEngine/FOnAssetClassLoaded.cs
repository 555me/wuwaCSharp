using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnAssetClassLoaded : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnAssetClassLoaded_ScriptDelegate(UClassStackOnlyPtr Loaded);

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnAssetClassLoaded_DelegateParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr Loaded;
	}

	public const string __ObjectPath = "/Script/Engine.KismetSystemLibrary:OnAssetClassLoaded__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UKismetSystemLibrary.__OnAssetClassLoaded__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UKismetSystemLibrary.__OnAssetClassLoaded__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.KismetSystemLibrary:OnAssetClassLoaded__DelegateSignature");
		}
		return UKismetSystemLibrary.__OnAssetClassLoaded__DelegateSignature_NativeFunctionPtr;
	}

	public FOnAssetClassLoaded()
	{
	}

	public FOnAssetClassLoaded(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnAssetClassLoaded(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnAssetClassLoaded_ScriptDelegate) ?? ((FOnAssetClassLoaded_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnAssetClassLoaded_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnAssetClassLoaded_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UClassStackOnlyPtr Loaded)
	{
		__FOnAssetClassLoaded_DelegateParams* ptr = (__FOnAssetClassLoaded_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Loaded = Loaded;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as FOnAssetClassLoaded_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnAssetClassLoaded_DelegateParams*)__Parameters)->Loaded);
	}
}
