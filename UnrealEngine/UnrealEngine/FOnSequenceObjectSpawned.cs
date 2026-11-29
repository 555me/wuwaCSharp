using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnSequenceObjectSpawned : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnSequenceObjectSpawned_DelegateParams
	{
		[FieldOffset(0)]
		public nint LevelSequence;

		[FieldOffset(8)]
		public FGuid Guid;

		[FieldOffset(24)]
		public nint Object;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LevelSequence.OnSequenceObjectSpawned__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LevelSequence.OnSequenceObjectSpawned__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnSequenceObjectSpawned()
	{
	}

	public FOnSequenceObjectSpawned(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnSequenceObjectSpawned(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ULevelSequence, FGuid, UObject>) ?? ((Action<ULevelSequence, FGuid, UObject>)Delegate.CreateDelegate(typeof(Action<ULevelSequence, FGuid, UObject>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ULevelSequence?, FGuid, UObject?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ULevelSequence?, FGuid, UObject?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ULevelSequence? LevelSequence, FGuid Guid, UObject? Object)
	{
		__FOnSequenceObjectSpawned_DelegateParams* ptr = (__FOnSequenceObjectSpawned_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->LevelSequence = LevelSequence?.NativePtr ?? IntPtr.Zero;
		ptr->Guid = Guid;
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<ULevelSequence, FGuid, UObject>) ?? throw new ArgumentException(target?.GetType().ToString()))(BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(((__FOnSequenceObjectSpawned_DelegateParams*)__Parameters)->LevelSequence), arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(((__FOnSequenceObjectSpawned_DelegateParams*)__Parameters)->Object), arg2: ((__FOnSequenceObjectSpawned_DelegateParams*)__Parameters)->Guid);
	}
}
