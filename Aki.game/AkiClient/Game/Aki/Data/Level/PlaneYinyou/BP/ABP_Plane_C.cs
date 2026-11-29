using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.PlaneYinyou.BP;

[UnrealObjectPath("/Game/Aki/Data/Level/PlaneYinyou/BP/ABP_Plane.ABP_Plane_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_Plane_C : UAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Data/Level/PlaneYinyou/BP/ABP_Plane.ABP_Plane_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_InputRollL;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_InputRollR;

	internal static int __PropertyOffset_Horzontal;

	internal static int __PropertyOffset_Jump_0;

	internal static int __PropertyOffset_InputJump;

	internal static int __PropertyOffset_InputRollL3;

	internal static int __PropertyOffset_InputRollR3;

	internal static int __PropertyOffset_BlendTime;

	internal static int __PropertyOffset_InputSwingL;

	internal static int __PropertyOffset_InputSwingR;

	internal static int __PropertyOffset_InputMoveL;

	internal static int __PropertyOffset_InputMoveR;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	public unsafe bool InputRollL
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollL);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollL) = value;
		}
	}

	public unsafe float Direction
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction) = value;
		}
	}

	public unsafe bool InputRollR
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollR);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollR) = value;
		}
	}

	public unsafe float Horzontal
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Horzontal);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Horzontal) = value;
		}
	}

	public unsafe float Jump_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Jump_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Jump_0) = value;
		}
	}

	public unsafe bool InputJump
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputJump);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputJump) = value;
		}
	}

	public unsafe bool InputRollL3
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollL3);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollL3) = value;
		}
	}

	public unsafe bool InputRollR3
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollR3);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputRollR3) = value;
		}
	}

	public unsafe float BlendTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendTime) = value;
		}
	}

	public unsafe bool InputSwingL
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputSwingL);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputSwingL) = value;
		}
	}

	public unsafe bool InputSwingR
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputSwingR);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputSwingR) = value;
		}
	}

	public unsafe bool InputMoveL
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputMoveL);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputMoveL) = value;
		}
	}

	public unsafe bool InputMoveR
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputMoveR);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputMoveR) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/PlaneYinyou/BP/ABP_Plane.ABP_Plane_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_Plane_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_Plane_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_Plane_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
