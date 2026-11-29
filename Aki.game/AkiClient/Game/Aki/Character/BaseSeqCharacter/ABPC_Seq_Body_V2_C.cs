using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseSeqCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseSeqCharacter/ABPC_Seq_Body_V2.ABPC_Seq_Body_V2_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABPC_Seq_Body_V2_C : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetBindingName_FunctionParams
	{
		[FieldOffset(0)]
		public FName __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCurveValue_FunctionParams
	{
		[FieldOffset(0)]
		public FName CurveName;

		[FieldOffset(12)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 220)]
	protected ref struct __ProcessEye_FunctionParams
	{
		[FieldOffset(0)]
		public FVector EyeLookAt;

		[FieldOffset(12)]
		public float AngleScale;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1112)]
	protected ref struct __SetAnimDataVectorByOwner_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorMap;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseSeqCharacter/ABPC_Seq_Body_V2.ABPC_Seq_Body_V2_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_启用物理模拟;

	internal static int __PropertyOffset_物理模拟权重;

	internal static int __PropertyOffset_Add_LookAt;

	internal static int __PropertyOffset_Add_Bip001Head;

	internal static int __PropertyOffset_Add_Bip001Neck;

	internal static int __PropertyOffset_Add_Bip001Spine2;

	internal static int __PropertyOffset_Add_Bip001LClavicle;

	internal static int __PropertyOffset_Add_Bip001LUpperArm;

	internal static int __PropertyOffset_Add_Bip001LForearm;

	internal static int __PropertyOffset_Add_Bip001RClavicle;

	internal static int __PropertyOffset_Add_Bip001RUpperArm;

	internal static int __PropertyOffset_Add_Bip001RForearm;

	internal static int __PropertyOffset_Add_Bip001Spine1;

	internal static int __PropertyOffset_Add_Bip001LHand;

	internal static int __PropertyOffset_Add_Bip001RHand;

	internal static int __PropertyOffset_SeqLHandWeight;

	internal static int __PropertyOffset_SeqRHandWeight;

	internal static int __PropertyOffset_Add_Bip001LThigh;

	internal static int __PropertyOffset_Add_Bip001LCalf;

	internal static int __PropertyOffset_Add_Bip001LFoot;

	internal static int __PropertyOffset_Add_Bip001RThigh;

	internal static int __PropertyOffset_Add_Bip001RCalf;

	internal static int __PropertyOffset_Add_Bip001RFoot;

	private static nint __GetBindingName_NativeFunctionPtr;

	private static nint __GetCurveValue_NativeFunctionPtr;

	private static nint __ProcessEye_NativeFunctionPtr;

	private static nint __SetAnimDataVectorByOwner_NativeFunctionPtr;

	public unsafe bool 启用物理模拟
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用物理模拟);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用物理模拟) = value;
		}
	}

	public unsafe float 物理模拟权重
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物理模拟权重);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物理模拟权重) = value;
		}
	}

	public unsafe FRotator Add_LookAt
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_LookAt));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_LookAt), value);
		}
	}

	public unsafe FRotator Add_Bip001Head
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Head));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Head), value);
		}
	}

	public unsafe FRotator Add_Bip001Neck
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Neck));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Neck), value);
		}
	}

	public unsafe FRotator Add_Bip001Spine2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Spine2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Spine2), value);
		}
	}

	public unsafe FRotator Add_Bip001LClavicle
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LClavicle));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LClavicle), value);
		}
	}

	public unsafe FRotator Add_Bip001LUpperArm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LUpperArm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LUpperArm), value);
		}
	}

	public unsafe FRotator Add_Bip001LForearm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LForearm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LForearm), value);
		}
	}

	public unsafe FRotator Add_Bip001RClavicle
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RClavicle));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RClavicle), value);
		}
	}

	public unsafe FRotator Add_Bip001RUpperArm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RUpperArm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RUpperArm), value);
		}
	}

	public unsafe FRotator Add_Bip001RForearm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RForearm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RForearm), value);
		}
	}

	public unsafe FRotator Add_Bip001Spine1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Spine1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001Spine1), value);
		}
	}

	public unsafe FRotator Add_Bip001LHand
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LHand));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LHand), value);
		}
	}

	public unsafe FRotator Add_Bip001RHand
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RHand));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RHand), value);
		}
	}

	public unsafe float SeqLHandWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqLHandWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqLHandWeight) = value;
		}
	}

	public unsafe float SeqRHandWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqRHandWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqRHandWeight) = value;
		}
	}

	public unsafe FRotator Add_Bip001LThigh
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LThigh));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LThigh), value);
		}
	}

	public unsafe FRotator Add_Bip001LCalf
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LCalf));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LCalf), value);
		}
	}

	public unsafe FRotator Add_Bip001LFoot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LFoot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001LFoot), value);
		}
	}

	public unsafe FRotator Add_Bip001RThigh
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RThigh));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RThigh), value);
		}
	}

	public unsafe FRotator Add_Bip001RCalf
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RCalf));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RCalf), value);
		}
	}

	public unsafe FRotator Add_Bip001RFoot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RFoot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Bip001RFoot), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseSeqCharacter/ABPC_Seq_Body_V2.ABPC_Seq_Body_V2_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABPC_Seq_Body_V2_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABPC_Seq_Body_V2_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual FName GetBindingName()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		__GetBindingName_FunctionParams* ptr = (__GetBindingName_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetBindingName_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetBindingName_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual FName GetBindingName_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		__GetBindingName_FunctionParams* ptr = (__GetBindingName_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetBindingName_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetBindingName_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual float GetCurveValue(FName CurveName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__GetCurveValue_FunctionParams* ptr = (__GetCurveValue_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCurveValue_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->CurveName, CurveName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetCurveValue_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual float GetCurveValue_Implementation(FName CurveName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__GetCurveValue_FunctionParams* ptr = (__GetCurveValue_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCurveValue_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->CurveName, CurveName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetCurveValue_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void ProcessEye(FVector EyeLookAt, float AngleScale)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__ProcessEye_FunctionParams* ptr = (__ProcessEye_FunctionParams*)(((long)stackalloc byte[235] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ProcessEye_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EyeLookAt, EyeLookAt);
		ptr->AngleScale = AngleScale;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ProcessEye_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetAnimDataVectorByOwner(ref TMap<FName, FVector>? VectorMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataVectorByOwner_FunctionParams* ptr = (__SetAnimDataVectorByOwner_FunctionParams*)(((long)stackalloc byte[1127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataVectorByOwner_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FVector>? obj = VectorMap;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FVector>(obj, (nint)(&ptr->VectorMap));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetAnimDataVectorByOwner_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FVector>? obj2 = VectorMap;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->VectorMap));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataVectorByOwner_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected ABPC_Seq_Body_V2_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
