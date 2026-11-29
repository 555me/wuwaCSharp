using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSpineBeforeUpdateWorldTransformDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FSpineBeforeUpdateWorldTransformDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint skeleton;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SpinePlugin.SpineBeforeUpdateWorldTransformDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SpinePlugin.SpineBeforeUpdateWorldTransformDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSpineBeforeUpdateWorldTransformDelegate()
	{
	}

	public FSpineBeforeUpdateWorldTransformDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpineBeforeUpdateWorldTransformDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USpineSkeletonComponent>) ?? ((Action<USpineSkeletonComponent>)Delegate.CreateDelegate(typeof(Action<USpineSkeletonComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USpineSkeletonComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USpineSkeletonComponent?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USpineSkeletonComponent? skeleton)
	{
		__FSpineBeforeUpdateWorldTransformDelegate_DelegateParams* ptr = (__FSpineBeforeUpdateWorldTransformDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->skeleton = skeleton?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USpineSkeletonComponent> obj = (target as Action<USpineSkeletonComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		USpineSkeletonComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USpineSkeletonComponent>(((__FSpineBeforeUpdateWorldTransformDelegate_DelegateParams*)__Parameters)->skeleton);
		obj(orCreateUObjectByNativePointer);
	}
}
