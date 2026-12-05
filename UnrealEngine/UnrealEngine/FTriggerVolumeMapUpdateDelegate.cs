using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FTriggerVolumeMapUpdateDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FTriggerVolumeMapUpdateDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FName ActorKey;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.TriggerVolumeMapUpdateDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.TriggerVolumeMapUpdateDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FTriggerVolumeMapUpdateDelegate()
	{
	}

	public FTriggerVolumeMapUpdateDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTriggerVolumeMapUpdateDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FName>) ?? ((Action<FName>)Delegate.CreateDelegate(typeof(Action<FName>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FName> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FName> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FName ActorKey)
	{
		__FTriggerVolumeMapUpdateDelegate_DelegateParams* ptr = (__FTriggerVolumeMapUpdateDelegate_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ActorKey = ActorKey;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FTriggerVolumeMapUpdateDelegate_DelegateParams*)__Parameters)->ActorKey);
	}
}
