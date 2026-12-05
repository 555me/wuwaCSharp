using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseSeqCharacter;
using AkiClient.Game.Aki.Sequence.Interface;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Seq_BP;

[UnrealObjectPath("/Game/Aki/Sequence/Seq_BP/BP_Mascot.BP_Mascot_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Mascot_C : AActor, IUnrealUObject, IUnrealObject, IBPI_SeqTalkActor_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqTalkId_FunctionParams
	{
		[FieldOffset(0)]
		public int TalkID;

		[FieldOffset(4)]
		public int TalkID_SP;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSeqMouthAnimInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint AnimInstance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAddSpineHeadValue_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator AddSpineHead;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetAddSpineValue_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator AddSpine;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetAnimDataTransform_FunctionParams
	{
		[FieldOffset(0)]
		public byte FloatCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsCustomSupport_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __SetAnimDataTransform_FunctionParams
	{
		[FieldOffset(0)]
		public byte FloatCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetAnimDataVector_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSupportGroupNames_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __SetAnimDataVector_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __HasFixCurve_FunctionParams
	{
		[FieldOffset(0)]
		public FName CheckName;

		[FieldOffset(12)]
		public bool Ret;

		[FieldOffset(16)]
		public FName FixName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetFixValue_FunctionParams
	{
		[FieldOffset(0)]
		public float inValue;

		[FieldOffset(4)]
		public float FixValue;
	}

	public const string __ObjectPath = "/Game/Aki/Sequence/Seq_BP/BP_Mascot.BP_Mascot_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ABPC_Body_V2;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Add_Spine;

	internal static int __PropertyOffset_Add_Spine_Head;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_KuroFixCurve;

	private FKuroCurveFloat? _KuroFixCurve;

	internal static int __PropertyOffset_TalkID;

	internal static int __PropertyOffset_TalkID_SP;

	internal static int __PropertyOffset_Float_Curve_Data;

	private TMap<FName, FTransform>? _Float_Curve_Data;

	private static nint __GetSeqTalkId_NativeFunctionPtr;

	private static nint __GetSeqMouthAnimInstance_NativeFunctionPtr;

	private static nint __GetAddSpineHeadValue_NativeFunctionPtr;

	private static nint __GetAddSpineValue_NativeFunctionPtr;

	private static nint __GetAnimDataTransform_NativeFunctionPtr;

	private static nint __IsCustomSupport_NativeFunctionPtr;

	private static nint __SetAnimDataTransform_NativeFunctionPtr;

	private static nint __GetAnimDataVector_NativeFunctionPtr;

	private static nint __GetSupportGroupNames_NativeFunctionPtr;

	private static nint __SetAnimDataVector_NativeFunctionPtr;

	private static nint __HasFixCurve_NativeFunctionPtr;

	private static nint __GetFixValue_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	public unsafe ABPC_Seq_Body_V2_C? ABPC_Body_V2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABPC_Seq_Body_V2_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ABPC_Body_V2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ABPC_Body_V2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? SkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FRotator Add_Spine
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Spine));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Spine), value);
		}
	}

	public unsafe FRotator Add_Spine_Head
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Spine_Head));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add_Spine_Head), value);
		}
	}

	public unsafe USkeletalMesh? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh), (IUnrealUObject)(object)value);
		}
	}

	public FKuroCurveFloat KuroFixCurve
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _KuroFixCurve;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFixCurve, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_KuroFixCurve = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_KuroFixCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int TalkID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TalkID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TalkID) = value;
		}
	}

	public unsafe int TalkID_SP
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TalkID_SP);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TalkID_SP) = value;
		}
	}

	public TMap<FName, FTransform> Float_Curve_Data
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Float_Curve_Data ?? (_Float_Curve_Data = new TMap<FName, FTransform>(((UnrealObject)this).NativePtr + __PropertyOffset_Float_Curve_Data, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FTransform>(Float_Curve_Data, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Seq_BP/BP_Mascot.BP_Mascot_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Mascot_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Mascot_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSeqTalkId(ref int TalkID, ref int TalkID_SP)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqTalkId_FunctionParams* ptr = (__GetSeqTalkId_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqTalkId_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TalkID = TalkID;
		ptr->TalkID_SP = TalkID_SP;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSeqTalkId_NativeFunctionPtr, (void*)ptr);
		TalkID = ptr->TalkID;
		TalkID_SP = ptr->TalkID_SP;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSeqMouthAnimInstance(ref UAnimInstance? AnimInstance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqMouthAnimInstance_FunctionParams* ptr = (__GetSeqMouthAnimInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqMouthAnimInstance_NativeFunctionPtr), (void*)ptr, 1);
		UAnimInstance? obj = AnimInstance;
		ptr->AnimInstance = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSeqMouthAnimInstance_NativeFunctionPtr, (void*)ptr);
		AnimInstance = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(ptr->AnimInstance);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAddSpineHeadValue(ref FRotator AddSpineHead)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetAddSpineHeadValue_FunctionParams* ptr = (__GetAddSpineHeadValue_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAddSpineHeadValue_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->AddSpineHead, AddSpineHead);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAddSpineHeadValue_NativeFunctionPtr, (void*)ptr);
		AddSpineHead = ptr->AddSpineHead;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAddSpineValue(ref FRotator AddSpine)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetAddSpineValue_FunctionParams* ptr = (__GetAddSpineValue_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAddSpineValue_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->AddSpine, AddSpine);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAddSpineValue_NativeFunctionPtr, (void*)ptr);
		AddSpine = ptr->AddSpine;
	}

	[SkipLocalsInit]
	public unsafe virtual bool GetAnimDataTransform(ref TMap<FName, FTransform>? FloatCurveData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__GetAnimDataTransform_FunctionParams* ptr = (__GetAnimDataTransform_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FTransform>? obj = FloatCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FTransform>(obj, (nint)(&ptr->FloatCurveData));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAnimDataTransform_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FTransform>? obj2 = FloatCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->FloatCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool GetAnimDataTransform_Implementation(ref TMap<FName, FTransform>? FloatCurveData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__GetAnimDataTransform_FunctionParams* ptr = (__GetAnimDataTransform_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FTransform>? obj = FloatCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FTransform>(obj, (nint)(&ptr->FloatCurveData));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetAnimDataTransform_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FTransform>? obj2 = FloatCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->FloatCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe virtual bool IsCustomSupport()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsCustomSupport_FunctionParams* ptr = (__IsCustomSupport_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsCustomSupport_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsCustomSupport_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool IsCustomSupport_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsCustomSupport_FunctionParams* ptr = (__IsCustomSupport_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsCustomSupport_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __IsCustomSupport_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual bool SetAnimDataTransform(in TMap<FName, FTransform>? FloatCurveData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataTransform_FunctionParams* ptr = (__SetAnimDataTransform_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FTransform>? obj = FloatCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FTransform>(obj, (nint)(&ptr->FloatCurveData));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetAnimDataTransform_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FTransform>? obj2 = FloatCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->FloatCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool SetAnimDataTransform_Implementation(in TMap<FName, FTransform>? FloatCurveData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataTransform_FunctionParams* ptr = (__SetAnimDataTransform_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FTransform>? obj = FloatCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FTransform>(obj, (nint)(&ptr->FloatCurveData));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __SetAnimDataTransform_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FTransform>? obj2 = FloatCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->FloatCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataTransform_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe virtual bool GetAnimDataVector(ref TMap<FName, FVector>? VectorCurveData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__GetAnimDataVector_FunctionParams* ptr = (__GetAnimDataVector_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FVector>? obj = VectorCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FVector>(obj, (nint)(&ptr->VectorCurveData));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAnimDataVector_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FVector>? obj2 = VectorCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->VectorCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool GetAnimDataVector_Implementation(ref TMap<FName, FVector>? VectorCurveData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__GetAnimDataVector_FunctionParams* ptr = (__GetAnimDataVector_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FVector>? obj = VectorCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FVector>(obj, (nint)(&ptr->VectorCurveData));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetAnimDataVector_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FVector>? obj2 = VectorCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->VectorCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe virtual TArray<FName> GetSupportGroupNames()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetSupportGroupNames_FunctionParams* ptr = (__GetSupportGroupNames_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSupportGroupNames_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSupportGroupNames_NativeFunctionPtr, (void*)ptr);
		TArray<FName> result = new TArray<FName>((nint)(&ptr->__Result), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSupportGroupNames_NativeFunctionPtr), (void*)ptr, 1);
		return result;
	}

	[SkipLocalsInit]
	protected unsafe virtual TArray<FName> GetSupportGroupNames_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetSupportGroupNames_FunctionParams* ptr = (__GetSupportGroupNames_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSupportGroupNames_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetSupportGroupNames_NativeFunctionPtr, (void*)ptr);
		TArray<FName> result = new TArray<FName>((nint)(&ptr->__Result), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSupportGroupNames_NativeFunctionPtr), (void*)ptr, 1);
		return result;
	}

	[SkipLocalsInit]
	public unsafe virtual bool SetAnimDataVector(in TMap<FName, FVector>? VectorCurveData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataVector_FunctionParams* ptr = (__SetAnimDataVector_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FVector>? obj = VectorCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FVector>(obj, (nint)(&ptr->VectorCurveData));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetAnimDataVector_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FVector>? obj2 = VectorCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->VectorCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool SetAnimDataVector_Implementation(in TMap<FName, FVector>? VectorCurveData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataVector_FunctionParams* ptr = (__SetAnimDataVector_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		TMap<FName, FVector>? obj = VectorCurveData;
		if (obj != null)
		{
			TMapExtensions.MoveTo<FName, FVector>(obj, (nint)(&ptr->VectorCurveData));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __SetAnimDataVector_NativeFunctionPtr, (void*)ptr);
		TMap<FName, FVector>? obj2 = VectorCurveData;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->VectorCurveData));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAnimDataVector_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasFixCurve(FName CheckName, ref bool Ret, ref FName FixName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		__HasFixCurve_FunctionParams* ptr = (__HasFixCurve_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasFixCurve_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->CheckName, CheckName);
		ptr->Ret = Ret;
		Unsafe.Write(&ptr->FixName, FixName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasFixCurve_NativeFunctionPtr, (void*)ptr);
		Ret = ptr->Ret;
		FixName = ptr->FixName;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetFixValue(float inValue, ref float FixValue)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetFixValue_FunctionParams* ptr = (__GetFixValue_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetFixValue_NativeFunctionPtr), (void*)ptr, 1);
		ptr->inValue = inValue;
		ptr->FixValue = FixValue;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetFixValue_NativeFunctionPtr, (void*)ptr);
		FixValue = ptr->FixValue;
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	protected BP_Mascot_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
