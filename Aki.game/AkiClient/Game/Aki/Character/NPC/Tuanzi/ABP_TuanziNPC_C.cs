using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Tuanzi;

[UnrealObjectPath("/Game/Aki/Character/NPC/Tuanzi/ABP_TuanziNPC.ABP_TuanziNPC_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_TuanziNPC_C : UAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __StartJumpBackwardWithParams_FunctionParams
	{
		[FieldOffset(0)]
		public float JumpHeight;

		[FieldOffset(4)]
		public float JumpDistance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __StartActionPerform_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EDangoActionPerformType> ActionPerformType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartStandPerform_FunctionParams
	{
		[FieldOffset(0)]
		public int StandbyPerformIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __StartJumpWithParams_FunctionParams
	{
		[FieldOffset(0)]
		public float JumpHeight;

		[FieldOffset(4)]
		public float JumpDistance;
	}

	public const string __ObjectPath = "/Game/Aki/Character/NPC/Tuanzi/ABP_TuanziNPC.ABP_TuanziNPC_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_JumpHeight;

	internal static int __PropertyOffset_JumpDistance;

	internal static int __PropertyOffset_CurrentState;

	internal static int __PropertyOffset_IsBeginStandbyPerform;

	internal static int __PropertyOffset_StandbyPerformIndex;

	internal static int __PropertyOffset_ActionPerformType;

	internal static int __PropertyOffset_IsJumpForward;

	internal static int __PropertyOffset_bForceReturnToStand;

	private static nint __StartJumpBackwardWithParams_NativeFunctionPtr;

	private static nint __ReturnStand_NativeFunctionPtr;

	private static nint __StartActionPerform_NativeFunctionPtr;

	private static nint __StartStandPerform_NativeFunctionPtr;

	private static nint __StartJumpWithParams_NativeFunctionPtr;

	public unsafe float JumpHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpHeight) = value;
		}
	}

	public unsafe float JumpDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpDistance) = value;
		}
	}

	public unsafe TEnumAsByte<EDangoState> CurrentState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDangoState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentState), value);
		}
	}

	public unsafe bool IsBeginStandbyPerform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeginStandbyPerform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeginStandbyPerform) = value;
		}
	}

	public unsafe int StandbyPerformIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandbyPerformIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandbyPerformIndex) = value;
		}
	}

	public unsafe TEnumAsByte<EDangoActionPerformType> ActionPerformType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDangoActionPerformType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionPerformType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionPerformType), value);
		}
	}

	public unsafe bool IsJumpForward
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsJumpForward);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsJumpForward) = value;
		}
	}

	public unsafe bool bForceReturnToStand
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceReturnToStand);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceReturnToStand) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/Tuanzi/ABP_TuanziNPC.ABP_TuanziNPC_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_TuanziNPC_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_TuanziNPC_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void StartJumpBackwardWithParams(float JumpHeight, float JumpDistance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__StartJumpBackwardWithParams_FunctionParams* ptr = (__StartJumpBackwardWithParams_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__StartJumpBackwardWithParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->JumpHeight = JumpHeight;
		ptr->JumpDistance = JumpDistance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartJumpBackwardWithParams_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ReturnStand()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReturnStand_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void StartActionPerform(EDangoActionPerformType ActionPerformType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__StartActionPerform_FunctionParams* ptr = (__StartActionPerform_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__StartActionPerform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ActionPerformType, TEnumAsByte<EDangoActionPerformType>.op_Implicit(ActionPerformType));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartActionPerform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void StartStandPerform(int StandbyPerformIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__StartStandPerform_FunctionParams* ptr = (__StartStandPerform_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__StartStandPerform_NativeFunctionPtr), (void*)ptr, 1);
		ptr->StandbyPerformIndex = StandbyPerformIndex;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartStandPerform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void StartJumpWithParams(float JumpHeight, float JumpDistance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__StartJumpWithParams_FunctionParams* ptr = (__StartJumpWithParams_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__StartJumpWithParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->JumpHeight = JumpHeight;
		ptr->JumpDistance = JumpDistance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartJumpWithParams_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_TuanziNPC_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
