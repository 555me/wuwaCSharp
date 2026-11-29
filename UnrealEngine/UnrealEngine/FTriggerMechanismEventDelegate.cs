using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FTriggerMechanismEventDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FTriggerMechanismEventDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FName EventType;

		[FieldOffset(12)]
		public FName EventName;

		[FieldOffset(24)]
		public EMechanismEventExecuteType ExecuteType;

		[FieldOffset(32)]
		public nint Sequence;

		[FieldOffset(40)]
		public uint SectionId;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroMechanismSequenceRuntime.TriggerMechanismEventDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroMechanismSequenceRuntime.TriggerMechanismEventDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FTriggerMechanismEventDelegate()
	{
	}

	public FTriggerMechanismEventDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTriggerMechanismEventDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer, uint>) ?? ((Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer, uint>)Delegate.CreateDelegate(typeof(Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer, uint>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer?, uint> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FName EventType, in FName EventName, EMechanismEventExecuteType ExecuteType, UMovieSceneSequencePlayer? Sequence, uint SectionId)
	{
		__FTriggerMechanismEventDelegate_DelegateParams* ptr = (__FTriggerMechanismEventDelegate_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EventType = EventType;
		ptr->EventName = EventName;
		ptr->ExecuteType = ExecuteType;
		ptr->Sequence = Sequence?.NativePtr ?? IntPtr.Zero;
		ptr->SectionId = SectionId;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName, FName, EMechanismEventExecuteType, UMovieSceneSequencePlayer, uint>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg4: BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieSceneSequencePlayer>(((__FTriggerMechanismEventDelegate_DelegateParams*)__Parameters)->Sequence), arg1: ((__FTriggerMechanismEventDelegate_DelegateParams*)__Parameters)->EventType, arg2: ((__FTriggerMechanismEventDelegate_DelegateParams*)__Parameters)->EventName, arg3: ((__FTriggerMechanismEventDelegate_DelegateParams*)__Parameters)->ExecuteType, arg5: ((__FTriggerMechanismEventDelegate_DelegateParams*)__Parameters)->SectionId);
	}
}
