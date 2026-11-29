using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnKSCEntitySpawn : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnKSCEntitySpawn_ScriptDelegate(FTransformDouble OwnerTransform, in TArray<FKSC_SpawnEntity>? SpawnEntities);

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	private ref struct __FOnKSCEntitySpawn_DelegateParams
	{
		[FieldOffset(0)]
		public FTransformDouble OwnerTransform;

		[FieldOffset(64)]
		public byte SpawnEntities;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCEntitySpawn__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCEntitySpawn__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCEntitySpawn()
	{
	}

	public FOnKSCEntitySpawn(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCEntitySpawn(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnKSCEntitySpawn_ScriptDelegate) ?? ((FOnKSCEntitySpawn_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnKSCEntitySpawn_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnKSCEntitySpawn_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FTransformDouble OwnerTransform, in TArray<FKSC_SpawnEntity>? SpawnEntities)
	{
		__FOnKSCEntitySpawn_DelegateParams* ptr = (__FOnKSCEntitySpawn_DelegateParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OwnerTransform = OwnerTransform;
		TArray<FKSC_SpawnEntity>? obj = SpawnEntities;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->SpawnEntities));
		}
		ExecuteInternal(ptr);
		SpawnEntities?.MoveAssign((nint)(&ptr->SpawnEntities));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnKSCEntitySpawn_ScriptDelegate obj = (target as FOnKSCEntitySpawn_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FKSC_SpawnEntity> SpawnEntities = new TArray<FKSC_SpawnEntity>((nint)(&((__FOnKSCEntitySpawn_DelegateParams*)__Parameters)->SpawnEntities), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(((__FOnKSCEntitySpawn_DelegateParams*)__Parameters)->OwnerTransform, in SpawnEntities);
		SpawnEntities?.CopyTo((nint)(&((__FOnKSCEntitySpawn_DelegateParams*)__Parameters)->SpawnEntities));
	}
}
