using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroBuildingGridIntersectingCellDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FKuroBuildingGridIntersectingCellDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString GridGuid;

		[FieldOffset(16)]
		public FKuroBuildingGridCellVector Coords;

		[FieldOffset(24)]
		public int CellIndex;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroBuildingGridSystem.KuroBuildingGridIntersectingCellDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroBuildingGridSystem.KuroBuildingGridIntersectingCellDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroBuildingGridIntersectingCellDelegate()
	{
	}

	public FKuroBuildingGridIntersectingCellDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBuildingGridIntersectingCellDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, FKuroBuildingGridCellVector, int>) ?? ((Action<string, FKuroBuildingGridCellVector, int>)Delegate.CreateDelegate(typeof(Action<string, FKuroBuildingGridCellVector, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, FKuroBuildingGridCellVector, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string GridGuid, in FKuroBuildingGridCellVector Coords, int CellIndex)
	{
		__FKuroBuildingGridIntersectingCellDelegate_DelegateParams* ptr = (__FKuroBuildingGridIntersectingCellDelegate_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->GridGuid, GridGuid);
		ptr->Coords = Coords;
		ptr->CellIndex = CellIndex;
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, FKuroBuildingGridCellVector, int> obj = (target as Action<string, FKuroBuildingGridCellVector, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FKuroBuildingGridIntersectingCellDelegate_DelegateParams*)__Parameters)->GridGuid);
		obj(arg, ((__FKuroBuildingGridIntersectingCellDelegate_DelegateParams*)__Parameters)->Coords, ((__FKuroBuildingGridIntersectingCellDelegate_DelegateParams*)__Parameters)->CellIndex);
	}
}
