using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnKSCLandFireSpawn : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnKSCLandFireSpawn_ScriptDelegate(in TArray<FKSC_LandFireContext>? LandFireContext);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnKSCLandFireSpawn_DelegateParams
	{
		[FieldOffset(0)]
		public byte LandFireContext;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCLandFireSpawn__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCLandFireSpawn__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCLandFireSpawn()
	{
	}

	public FOnKSCLandFireSpawn(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCLandFireSpawn(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnKSCLandFireSpawn_ScriptDelegate) ?? ((FOnKSCLandFireSpawn_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnKSCLandFireSpawn_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnKSCLandFireSpawn_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<FKSC_LandFireContext>? LandFireContext)
	{
		__FOnKSCLandFireSpawn_DelegateParams* ptr = (__FOnKSCLandFireSpawn_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<FKSC_LandFireContext>? obj = LandFireContext;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->LandFireContext));
		}
		ExecuteInternal(ptr);
		LandFireContext?.MoveAssign((nint)(&ptr->LandFireContext));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnKSCLandFireSpawn_ScriptDelegate obj = (target as FOnKSCLandFireSpawn_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FKSC_LandFireContext> LandFireContext = new TArray<FKSC_LandFireContext>((nint)(&((__FOnKSCLandFireSpawn_DelegateParams*)__Parameters)->LandFireContext), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in LandFireContext);
		LandFireContext?.CopyTo((nint)(&((__FOnKSCLandFireSpawn_DelegateParams*)__Parameters)->LandFireContext));
	}
}
