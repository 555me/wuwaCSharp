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

[UnrealObjectPath("/Game/Aki/Sequence/Seq_BP/BP_SeqSkeletal.BP_SeqSkeletal_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SeqSkeletal_C : AActor, IUnrealUObject, IUnrealObject, IBPI_SeqAudio_C, IUnrealBlueprintInterface, IUnrealInterface, IBPI_SeqTalkActor_C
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

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqAudio_FunctionParams
	{
		[FieldOffset(0)]
		public nint SeqAudio;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetABPC_Body_V2_FunctionParams
	{
		[FieldOffset(0)]
		public nint ABPC_Body_V2;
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

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __SetAnimDataVector_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Game/Aki/Sequence/Seq_BP/BP_SeqSkeletal.BP_SeqSkeletal_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SeqAudio_Seq_V2;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_ABPC_Body_V2;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_TalkID;

	internal static int __PropertyOffset_TalkID_SP;

	internal static int __PropertyOffset_BoneData;

	private TMap<FName, FTransform>? _BoneData;

	private static nint __GetSeqTalkId_NativeFunctionPtr;

	private static nint __GetSeqMouthAnimInstance_NativeFunctionPtr;

	private static nint __GetSeqAudio_NativeFunctionPtr;

	private static nint __GetABPC_Body_V2_NativeFunctionPtr;

	private static nint __GetAnimDataTransform_NativeFunctionPtr;

	private static nint __IsCustomSupport_NativeFunctionPtr;

	private static nint __SetAnimDataTransform_NativeFunctionPtr;

	private static nint __GetAnimDataVector_NativeFunctionPtr;

	private static nint __GetSupportGroupNames_NativeFunctionPtr;

	private static nint __SetAnimDataVector_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	public unsafe SeqAudio_Seq_V2_C? SeqAudio_Seq_V2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<SeqAudio_Seq_V2_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqAudio_Seq_V2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqAudio_Seq_V2), (IUnrealUObject)(object)value);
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

	public TMap<FName, FTransform> BoneData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BoneData ?? (_BoneData = new TMap<FName, FTransform>(((UnrealObject)this).NativePtr + __PropertyOffset_BoneData, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FTransform>(BoneData, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Seq_BP/BP_SeqSkeletal.BP_SeqSkeletal_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SeqSkeletal_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SeqSkeletal_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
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
	public unsafe virtual void GetSeqAudio(ref SeqAudio_Seq_V2_C? SeqAudio)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqAudio_FunctionParams* ptr = (__GetSeqAudio_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqAudio_NativeFunctionPtr), (void*)ptr, 1);
		SeqAudio_Seq_V2_C? obj = SeqAudio;
		ptr->SeqAudio = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSeqAudio_NativeFunctionPtr, (void*)ptr);
		SeqAudio = BuiltinUtils.GetOrCreateUObjectByNativePointer<SeqAudio_Seq_V2_C>(ptr->SeqAudio);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetABPC_Body_V2(ref ABPC_Seq_Body_V2_C? ABPC_Body_V2)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetABPC_Body_V2_FunctionParams* ptr = (__GetABPC_Body_V2_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetABPC_Body_V2_NativeFunctionPtr), (void*)ptr, 1);
		ABPC_Seq_Body_V2_C? obj = ABPC_Body_V2;
		ptr->ABPC_Body_V2 = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetABPC_Body_V2_NativeFunctionPtr, (void*)ptr);
		ABPC_Body_V2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ABPC_Seq_Body_V2_C>(ptr->ABPC_Body_V2);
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
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataVector_FunctionParams* ptr = (__SetAnimDataVector_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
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
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		__SetAnimDataVector_FunctionParams* ptr = (__SetAnimDataVector_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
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
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	protected BP_SeqSkeletal_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
