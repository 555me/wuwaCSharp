using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnClientEntityStreamingStateChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnClientEntityStreamingStateChanged_ScriptDelegate(in TArray<int>? EntityIDs, EClientEntityStreamingState State);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnClientEntityStreamingStateChanged_DelegateParams
	{
		[FieldOffset(0)]
		public byte EntityIDs;

		[FieldOffset(16)]
		public EClientEntityStreamingState State;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnClientEntityStreamingStateChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnClientEntityStreamingStateChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnClientEntityStreamingStateChanged()
	{
	}

	public FOnClientEntityStreamingStateChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnClientEntityStreamingStateChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnClientEntityStreamingStateChanged_ScriptDelegate) ?? ((FOnClientEntityStreamingStateChanged_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnClientEntityStreamingStateChanged_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnClientEntityStreamingStateChanged_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnClientEntityStreamingStateChanged_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in TArray<int>? EntityIDs, EClientEntityStreamingState State)
	{
		__FOnClientEntityStreamingStateChanged_DelegateParams* ptr = (__FOnClientEntityStreamingStateChanged_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<int>? obj = EntityIDs;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->EntityIDs));
		}
		ptr->State = State;
		BroadcastInternal(ptr);
		EntityIDs?.MoveAssign((nint)(&ptr->EntityIDs));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnClientEntityStreamingStateChanged_ScriptDelegate obj = (target as FOnClientEntityStreamingStateChanged_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<int> EntityIDs = new TArray<int>((nint)(&((__FOnClientEntityStreamingStateChanged_DelegateParams*)__Parameters)->EntityIDs), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in EntityIDs, ((__FOnClientEntityStreamingStateChanged_DelegateParams*)__Parameters)->State);
		EntityIDs?.CopyTo((nint)(&((__FOnClientEntityStreamingStateChanged_DelegateParams*)__Parameters)->EntityIDs));
	}
}
