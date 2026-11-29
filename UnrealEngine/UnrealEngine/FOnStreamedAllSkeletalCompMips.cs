using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnStreamedAllSkeletalCompMips : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnStreamedAllSkeletalCompMips_DelegateParams
	{
		[FieldOffset(0)]
		public nint SkeletalMesh;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnStreamedAllSkeletalCompMips__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnStreamedAllSkeletalCompMips__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnStreamedAllSkeletalCompMips()
	{
	}

	public FOnStreamedAllSkeletalCompMips(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnStreamedAllSkeletalCompMips(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<USkeletalMesh>) ?? ((Action<USkeletalMesh>)Delegate.CreateDelegate(typeof(Action<USkeletalMesh>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<USkeletalMesh?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(USkeletalMesh? SkeletalMesh)
	{
		__FOnStreamedAllSkeletalCompMips_DelegateParams* ptr = (__FOnStreamedAllSkeletalCompMips_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SkeletalMesh = SkeletalMesh?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USkeletalMesh> obj = (target as Action<USkeletalMesh>) ?? throw new ArgumentException(target?.GetType().ToString());
		USkeletalMesh orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMesh>(((__FOnStreamedAllSkeletalCompMips_DelegateParams*)__Parameters)->SkeletalMesh);
		obj(orCreateUObjectByNativePointer);
	}
}
