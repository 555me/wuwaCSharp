using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnKSCEntitySummon : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnKSCEntitySummon_ScriptDelegate(FTransformDouble OwnerTransform, in TArray<FKSC_SpawnEntity>? SummonEntities, int SummonerID);

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	private ref struct __FOnKSCEntitySummon_DelegateParams
	{
		[FieldOffset(0)]
		public FTransformDouble OwnerTransform;

		[FieldOffset(64)]
		public byte SummonEntities;

		[FieldOffset(80)]
		public int SummonerID;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCEntitySummon__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCEntitySummon__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCEntitySummon()
	{
	}

	public FOnKSCEntitySummon(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCEntitySummon(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnKSCEntitySummon_ScriptDelegate) ?? ((FOnKSCEntitySummon_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnKSCEntitySummon_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnKSCEntitySummon_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FTransformDouble OwnerTransform, in TArray<FKSC_SpawnEntity>? SummonEntities, int SummonerID)
	{
		__FOnKSCEntitySummon_DelegateParams* ptr = (__FOnKSCEntitySummon_DelegateParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->OwnerTransform = OwnerTransform;
		TArray<FKSC_SpawnEntity>? obj = SummonEntities;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->SummonEntities));
		}
		ptr->SummonerID = SummonerID;
		ExecuteInternal(ptr);
		SummonEntities?.MoveAssign((nint)(&ptr->SummonEntities));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnKSCEntitySummon_ScriptDelegate obj = (target as FOnKSCEntitySummon_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FKSC_SpawnEntity> SummonEntities = new TArray<FKSC_SpawnEntity>((nint)(&((__FOnKSCEntitySummon_DelegateParams*)__Parameters)->SummonEntities), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(((__FOnKSCEntitySummon_DelegateParams*)__Parameters)->OwnerTransform, in SummonEntities, ((__FOnKSCEntitySummon_DelegateParams*)__Parameters)->SummonerID);
		SummonEntities?.CopyTo((nint)(&((__FOnKSCEntitySummon_DelegateParams*)__Parameters)->SummonEntities));
	}
}
