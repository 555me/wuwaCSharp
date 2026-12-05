using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FLoopTeleportVolumeRegisteredSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FLoopTeleportVolumeRegisteredSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint Volume;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.LoopTeleportVolumeRegisteredSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.LoopTeleportVolumeRegisteredSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLoopTeleportVolumeRegisteredSignature()
	{
	}

	public FLoopTeleportVolumeRegisteredSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLoopTeleportVolumeRegisteredSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AKuroLoopTeleportVolume>) ?? ((Action<AKuroLoopTeleportVolume>)Delegate.CreateDelegate(typeof(Action<AKuroLoopTeleportVolume>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AKuroLoopTeleportVolume?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<AKuroLoopTeleportVolume?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AKuroLoopTeleportVolume? Volume)
	{
		__FLoopTeleportVolumeRegisteredSignature_DelegateParams* ptr = (__FLoopTeleportVolumeRegisteredSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Volume = Volume?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AKuroLoopTeleportVolume> obj = (target as Action<AKuroLoopTeleportVolume>) ?? throw new ArgumentException(target?.GetType().ToString());
		AKuroLoopTeleportVolume orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroLoopTeleportVolume>(((__FLoopTeleportVolumeRegisteredSignature_DelegateParams*)__Parameters)->Volume);
		obj(orCreateUObjectByNativePointer);
	}
}
