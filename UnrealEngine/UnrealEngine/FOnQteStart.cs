using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnQteStart : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 184)]
	private ref struct __FOnQteStart_DelegateParams
	{
		[FieldOffset(0)]
		public byte Param;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnQteStart__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnQteStart__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnQteStart()
	{
	}

	public FOnQteStart(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnQteStart(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FMovieSceneQteEventParam>) ?? ((Action<FMovieSceneQteEventParam>)Delegate.CreateDelegate(typeof(Action<FMovieSceneQteEventParam>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FMovieSceneQteEventParam> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FMovieSceneQteEventParam> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FMovieSceneQteEventParam? Param)
	{
		__FOnQteStart_DelegateParams* ptr = (__FOnQteStart_DelegateParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (Param != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneQteEventParam.StaticStruct(), (nint)(&ptr->Param), Param.NativePtr);
		}
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FMovieSceneQteEventParam> obj = (target as Action<FMovieSceneQteEventParam>) ?? throw new ArgumentException(target?.GetType().ToString());
		FMovieSceneQteEventParam obj2 = new FMovieSceneQteEventParam((nint)(&((__FOnQteStart_DelegateParams*)__Parameters)->Param), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
