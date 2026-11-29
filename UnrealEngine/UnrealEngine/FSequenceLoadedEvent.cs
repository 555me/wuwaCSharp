using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSequenceLoadedEvent : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FSequenceLoadedEvent_DelegateParams
	{
		[FieldOffset(0)]
		public nint Sequence;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.SequenceLoadedEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.SequenceLoadedEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSequenceLoadedEvent()
	{
	}

	public FSequenceLoadedEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSequenceLoadedEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<ULevelSequence>) ?? ((Action<ULevelSequence>)Delegate.CreateDelegate(typeof(Action<ULevelSequence>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<ULevelSequence?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(ULevelSequence? Sequence)
	{
		__FSequenceLoadedEvent_DelegateParams* ptr = (__FSequenceLoadedEvent_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Sequence = Sequence?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ULevelSequence> obj = (target as Action<ULevelSequence>) ?? throw new ArgumentException(target?.GetType().ToString());
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(((__FSequenceLoadedEvent_DelegateParams*)__Parameters)->Sequence);
		obj(orCreateUObjectByNativePointer);
	}
}
