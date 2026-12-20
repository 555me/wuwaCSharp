using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseSeqCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using AkiClient.Game.Aki.Sequence.Interface;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Seq_BP;

[UnrealObjectPath("/Game/Aki/Sequence/Seq_BP/BP_SeqNPC.BP_SeqNPC_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SeqNPC_C : BP_NpcCombinedMesh_C, IUnrealUObject, IUnrealObject, IBPI_SeqAudio_C, IUnrealBlueprintInterface, IUnrealInterface, IBPI_SeqTalkActor_C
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

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected new ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Game/Aki/Sequence/Seq_BP/BP_SeqNPC.BP_SeqNPC_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SeqAudio_Seq_V2;

	internal static int __PropertyOffset_ABPC_Body_V2;

	internal static int __PropertyOffset_NPC_DA;

	internal static int __PropertyOffset_MaxLod;

	internal static int __PropertyOffset_LodBias;

	internal static int __PropertyOffset_IgnoreSockets;

	internal static int __PropertyOffset_TalkID;

	internal static int __PropertyOffset_TalkID_SP;

	internal static int __PropertyOffset_Float_Curve_Data;

	private TMap<FName, FTransform>? _Float_Curve_Data;

	internal static int __PropertyOffset_开启阴影投射;

	internal static int __PropertyOffset_开启阴影投射Cache;

	internal static int __PropertyOffset_SetMobileCustomStencil;

	internal static int __PropertyOffset_StencilVal;

	internal static int __PropertyOffset_SetForceDisableBoneBounds;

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

	private static nint __UpdateNpcByDa_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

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

	public unsafe PD_NpcSetupData_C? NPC_DA
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_NpcSetupData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NPC_DA));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NPC_DA), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int MaxLod
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxLod);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxLod) = value;
		}
	}

	public unsafe int LodBias
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LodBias);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LodBias) = value;
		}
	}

	public unsafe bool IgnoreSockets
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreSockets);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreSockets) = value;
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

	public unsafe bool 开启阴影投射
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启阴影投射);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启阴影投射) = value;
		}
	}

	public unsafe bool 开启阴影投射Cache
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启阴影投射Cache);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启阴影投射Cache) = value;
		}
	}

	public unsafe bool SetMobileCustomStencil
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetMobileCustomStencil);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetMobileCustomStencil) = value;
		}
	}

	public unsafe int StencilVal
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StencilVal);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StencilVal) = value;
		}
	}

	public unsafe bool SetForceDisableBoneBounds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetForceDisableBoneBounds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetForceDisableBoneBounds) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Seq_BP/BP_SeqNPC.BP_SeqNPC_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SeqNPC_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SeqNPC_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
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
	public unsafe virtual void UpdateNpcByDa()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateNpcByDa_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe override void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_SeqNPC_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
