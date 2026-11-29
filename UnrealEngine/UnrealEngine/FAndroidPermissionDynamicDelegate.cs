using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FAndroidPermissionDynamicDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FAndroidPermissionDynamicDelegate_ScriptDelegate(in TArray<string>? Permissions, in TArray<bool>? GrantResults);

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FAndroidPermissionDynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public byte Permissions;

		[FieldOffset(16)]
		public byte GrantResults;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/AndroidPermission.AndroidPermissionDynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/AndroidPermission.AndroidPermissionDynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FAndroidPermissionDynamicDelegate()
	{
	}

	public FAndroidPermissionDynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAndroidPermissionDynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FAndroidPermissionDynamicDelegate_ScriptDelegate) ?? ((FAndroidPermissionDynamicDelegate_ScriptDelegate)Delegate.CreateDelegate(typeof(FAndroidPermissionDynamicDelegate_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FAndroidPermissionDynamicDelegate_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FAndroidPermissionDynamicDelegate_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in TArray<string>? Permissions, in TArray<bool>? GrantResults)
	{
		__FAndroidPermissionDynamicDelegate_DelegateParams* ptr = (__FAndroidPermissionDynamicDelegate_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<string>? obj = Permissions;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Permissions));
		}
		TArray<bool>? obj2 = GrantResults;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->GrantResults));
		}
		BroadcastInternal(ptr);
		Permissions?.MoveAssign((nint)(&ptr->Permissions));
		GrantResults?.MoveAssign((nint)(&ptr->GrantResults));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FAndroidPermissionDynamicDelegate_ScriptDelegate obj = (target as FAndroidPermissionDynamicDelegate_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<string> Permissions = new TArray<string>((nint)(&((__FAndroidPermissionDynamicDelegate_DelegateParams*)__Parameters)->Permissions), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<bool> GrantResults = new TArray<bool>((nint)(&((__FAndroidPermissionDynamicDelegate_DelegateParams*)__Parameters)->GrantResults), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in Permissions, in GrantResults);
		Permissions?.CopyTo((nint)(&((__FAndroidPermissionDynamicDelegate_DelegateParams*)__Parameters)->Permissions));
		GrantResults?.CopyTo((nint)(&((__FAndroidPermissionDynamicDelegate_DelegateParams*)__Parameters)->GrantResults));
	}
}
