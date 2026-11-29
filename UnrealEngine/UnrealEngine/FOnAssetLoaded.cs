using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnAssetLoaded : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnAssetLoaded_DelegateParams
	{
		[FieldOffset(0)]
		public nint Loaded;
	}

	public const string __ObjectPath = "/Script/Engine.KismetSystemLibrary:OnAssetLoaded__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UKismetSystemLibrary.__OnAssetLoaded__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UKismetSystemLibrary.__OnAssetLoaded__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.KismetSystemLibrary:OnAssetLoaded__DelegateSignature");
		}
		return UKismetSystemLibrary.__OnAssetLoaded__DelegateSignature_NativeFunctionPtr;
	}

	public FOnAssetLoaded()
	{
	}

	public FOnAssetLoaded(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnAssetLoaded(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UObject>) ?? ((Action<UObject>)Delegate.CreateDelegate(typeof(Action<UObject>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UObject?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UObject? Loaded)
	{
		__FOnAssetLoaded_DelegateParams* ptr = (__FOnAssetLoaded_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Loaded = Loaded?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UObject> obj = (target as Action<UObject>) ?? throw new ArgumentException(target?.GetType().ToString());
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(((__FOnAssetLoaded_DelegateParams*)__Parameters)->Loaded);
		obj(orCreateUObjectByNativePointer);
	}
}
