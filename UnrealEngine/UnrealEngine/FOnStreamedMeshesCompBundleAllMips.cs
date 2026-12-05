using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnStreamedMeshesCompBundleAllMips : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnStreamedMeshesCompBundleAllMips_ScriptDelegate(in TArray<USkeletalMesh>? SkeletalMeshes, in TArray<UStaticMesh>? StaticMeshes);

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnStreamedMeshesCompBundleAllMips_DelegateParams
	{
		[FieldOffset(0)]
		public byte SkeletalMeshes;

		[FieldOffset(16)]
		public byte StaticMeshes;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnStreamedMeshesCompBundleAllMips__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnStreamedMeshesCompBundleAllMips__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnStreamedMeshesCompBundleAllMips()
	{
	}

	public FOnStreamedMeshesCompBundleAllMips(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnStreamedMeshesCompBundleAllMips(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnStreamedMeshesCompBundleAllMips_ScriptDelegate) ?? ((FOnStreamedMeshesCompBundleAllMips_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnStreamedMeshesCompBundleAllMips_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnStreamedMeshesCompBundleAllMips_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<USkeletalMesh>? SkeletalMeshes, in TArray<UStaticMesh>? StaticMeshes)
	{
		__FOnStreamedMeshesCompBundleAllMips_DelegateParams* ptr = (__FOnStreamedMeshesCompBundleAllMips_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<USkeletalMesh>? obj = SkeletalMeshes;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->SkeletalMeshes));
		}
		TArray<UStaticMesh>? obj2 = StaticMeshes;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->StaticMeshes));
		}
		ExecuteInternal(ptr);
		SkeletalMeshes?.MoveAssign((nint)(&ptr->SkeletalMeshes));
		StaticMeshes?.MoveAssign((nint)(&ptr->StaticMeshes));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnStreamedMeshesCompBundleAllMips_ScriptDelegate obj = (target as FOnStreamedMeshesCompBundleAllMips_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<USkeletalMesh> SkeletalMeshes = new TArray<USkeletalMesh>((nint)(&((__FOnStreamedMeshesCompBundleAllMips_DelegateParams*)__Parameters)->SkeletalMeshes), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<UStaticMesh> StaticMeshes = new TArray<UStaticMesh>((nint)(&((__FOnStreamedMeshesCompBundleAllMips_DelegateParams*)__Parameters)->StaticMeshes), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in SkeletalMeshes, in StaticMeshes);
		SkeletalMeshes?.CopyTo((nint)(&((__FOnStreamedMeshesCompBundleAllMips_DelegateParams*)__Parameters)->SkeletalMeshes));
		StaticMeshes?.CopyTo((nint)(&((__FOnStreamedMeshesCompBundleAllMips_DelegateParams*)__Parameters)->StaticMeshes));
	}
}
