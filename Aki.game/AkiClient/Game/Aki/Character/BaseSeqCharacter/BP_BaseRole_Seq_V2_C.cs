using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Sequence.Interface;
using AkiClient.Game.Aki.Sequence.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseSeqCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseSeqCharacter/BP_BaseRole_Seq_V2.BP_BaseRole_Seq_V2_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BaseRole_Seq_V2_C : APawn, IUnrealUObject, IUnrealObject, IBPI_SeqAudio_C, IUnrealBlueprintInterface, IUnrealInterface, IBPI_SeqBindingActor_C, IBPI_SeqBlendActor_C, IBPI_SeqTalkActor_C, IBPI_SeqCostumeState_C, IBPI_SeqRoleMesh_C, IBPI_SequenceVelocity_C
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetSequenceVelocity_FunctionParams
	{
		[FieldOffset(0)]
		public float Velocity;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSeqMeshRef_FunctionParams
	{
		[FieldOffset(0)]
		public byte MeshRef;
	}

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
	protected ref struct __GetSeqBlendMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetSeqBindingTag_FunctionParams
	{
		[FieldOffset(0)]
		public FName Tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqAudio_FunctionParams
	{
		[FieldOffset(0)]
		public nint SeqAudio;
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

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSupportGroupNames_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetAnimDataVector_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __SetAnimDataVector_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetABPC_Body_V2_FunctionParams
	{
		[FieldOffset(0)]
		public nint ABPC_Body_V2;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __EndSwitchPose_ToBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint To;

		[FieldOffset(8)]
		public bool Log;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __EndSwitchPose_ToSeq_FunctionParams
	{
		[FieldOffset(0)]
		public nint To;

		[FieldOffset(8)]
		public bool Log;
	}

	[StructLayout(LayoutKind.Explicit, Size = 216)]
	protected ref struct __BeginSwitchPose_ToBP_FunctionParams
	{
		[FieldOffset(0)]
		public nint From;

		[FieldOffset(8)]
		public nint To;

		[FieldOffset(16)]
		public float SwitchTime;

		[FieldOffset(20)]
		public bool ErrorLog;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __Begin_Switch_Pose_to_Seq_FunctionParams
	{
		[FieldOffset(0)]
		public nint From;

		[FieldOffset(8)]
		public nint To;

		[FieldOffset(16)]
		public float SwitchTime;

		[FieldOffset(20)]
		public bool ErrorLog;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __ChangeHuluState_FunctionParams
	{
		[FieldOffset(0)]
		public int State;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SwitchMeshTransform_FunctionParams
	{
		[FieldOffset(0)]
		public bool LevelA;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __EndSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint To;

		[FieldOffset(8)]
		public bool Log;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __BeginSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint From;

		[FieldOffset(8)]
		public nint To;

		[FieldOffset(16)]
		public float SwitchTime;

		[FieldOffset(20)]
		public bool ErrorLog;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __BeginSeqSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint From;

		[FieldOffset(8)]
		public nint To;

		[FieldOffset(16)]
		public float SwitchTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __EndSeqSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint To;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ApplySeqCostumeState_FunctionParams
	{
		[FieldOffset(0)]
		public int State;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseSeqCharacter/BP_BaseRole_Seq_V2.BP_BaseRole_Seq_V2_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SeqAudio_Seq_V2;

	internal static int __PropertyOffset_Hulu;

	internal static int __PropertyOffset_ABPC_Body_V2;

	internal static int __PropertyOffset_SkeletalMeshComponent0;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_TalkID;

	internal static int __PropertyOffset_BindingTag;

	internal static int __PropertyOffset_HuluFX_Handle;

	internal static int __PropertyOffset_CharFX_Group_Handle;

	internal static int __PropertyOffset_CharFX_Handle;

	internal static int __PropertyOffset_DataGroup;

	internal static int __PropertyOffset_Data;

	internal static int __PropertyOffset_BPScanning;

	internal static int __PropertyOffset_CharRenderingComponent;

	internal static int __PropertyOffset_TalkID_SP;

	internal static int __PropertyOffset_EnableKeyLightChan;

	internal static int __PropertyOffset_ToonLightChan0;

	internal static int __PropertyOffset_ToonLightChan1;

	internal static int __PropertyOffset_ToonLightChan2;

	internal static int __PropertyOffset_CustomData;

	private TMap<FName, FTransform>? _CustomData;

	internal static int __PropertyOffset_MeshRef;

	internal static int __PropertyOffset_SequenceVelocity;

	private static nint __GetSequenceVelocity_NativeFunctionPtr;

	private static nint __GetSeqMeshRef_NativeFunctionPtr;

	private static nint __GetSeqTalkId_NativeFunctionPtr;

	private static nint __GetSeqMouthAnimInstance_NativeFunctionPtr;

	private static nint __GetSeqBlendMesh_NativeFunctionPtr;

	private static nint __GetSeqBindingTag_NativeFunctionPtr;

	private static nint __GetSeqAudio_NativeFunctionPtr;

	private static nint __GetAnimDataTransform_NativeFunctionPtr;

	private static nint __IsCustomSupport_NativeFunctionPtr;

	private static nint __SetAnimDataTransform_NativeFunctionPtr;

	private static nint __GetSupportGroupNames_NativeFunctionPtr;

	private static nint __GetAnimDataVector_NativeFunctionPtr;

	private static nint __SetAnimDataVector_NativeFunctionPtr;

	private static nint __GetABPC_Body_V2_NativeFunctionPtr;

	private static nint __LightChanel_NativeFunctionPtr;

	private static nint __EndSwitchPose_ToBP_NativeFunctionPtr;

	private static nint __EndSwitchPose_ToSeq_NativeFunctionPtr;

	private static nint __BeginSwitchPose_ToBP_NativeFunctionPtr;

	private static nint __Begin_Switch_Pose_to_Seq_NativeFunctionPtr;

	private static nint __添加扫描效果_NativeFunctionPtr;

	private static nint __卸载角色材质控制器_NativeFunctionPtr;

	private static nint __添加角色材质控制器_NativeFunctionPtr;

	private static nint __卸载角色材质控制器组_NativeFunctionPtr;

	private static nint __添加角色材质控制器组_NativeFunctionPtr;

	private static nint __CleanHuluState_NativeFunctionPtr;

	private static nint __ChangeHuluState_NativeFunctionPtr;

	private static nint __SwitchMeshTransform_NativeFunctionPtr;

	private static nint __EndSwitchPose_NativeFunctionPtr;

	private static nint __BeginSwitchPose_NativeFunctionPtr;

	private static nint __JumpFrame_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveDestroyed_NativeFunctionPtr;

	private static nint __BeginSeqSwitchPose_NativeFunctionPtr;

	private static nint __EndSeqSwitchPose_NativeFunctionPtr;

	private static nint __ApplySeqCostumeState_NativeFunctionPtr;

	private static nint __ClearSeqCostumeState_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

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

	public unsafe UChildActorComponent? Hulu
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Hulu));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Hulu), (IUnrealUObject)(object)value);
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

	public unsafe USkeletalMeshComponent? SkeletalMeshComponent0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshComponent0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshComponent0), (IUnrealUObject)(object)value);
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

	public unsafe FName BindingTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BindingTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BindingTag), value);
		}
	}

	public unsafe float HuluFX_Handle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HuluFX_Handle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HuluFX_Handle) = value;
		}
	}

	public unsafe float CharFX_Group_Handle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharFX_Group_Handle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharFX_Group_Handle) = value;
		}
	}

	public unsafe float CharFX_Handle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharFX_Handle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharFX_Handle) = value;
		}
	}

	public unsafe PD_CharacterControllerDataGroup_C? DataGroup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerDataGroup_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DataGroup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DataGroup), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PD_CharacterControllerData_C? Data
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Data));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Data), (IUnrealUObject)(object)value);
		}
	}

	public unsafe BP_Fx_Scanning_C? BPScanning
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_Fx_Scanning_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BPScanning));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BPScanning), (IUnrealUObject)(object)value);
		}
	}

	public unsafe CharRenderingComponent? CharRenderingComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<CharRenderingComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharRenderingComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharRenderingComponent), (IUnrealUObject)(object)value);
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

	public unsafe bool EnableKeyLightChan
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableKeyLightChan);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableKeyLightChan) = value;
		}
	}

	public unsafe bool ToonLightChan0
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightChan0);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightChan0) = value;
		}
	}

	public unsafe bool ToonLightChan1
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightChan1);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightChan1) = value;
		}
	}

	public unsafe bool ToonLightChan2
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightChan2);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToonLightChan2) = value;
		}
	}

	public TMap<FName, FTransform> CustomData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomData ?? (_CustomData = new TMap<FName, FTransform>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomData, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FTransform>(CustomData, value);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> MeshRef
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_MeshRef, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MeshRef, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float SequenceVelocity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceVelocity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceVelocity) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseSeqCharacter/BP_BaseRole_Seq_V2.BP_BaseRole_Seq_V2_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BaseRole_Seq_V2_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BaseRole_Seq_V2_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSequenceVelocity(ref float Velocity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSequenceVelocity_FunctionParams* ptr = (__GetSequenceVelocity_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSequenceVelocity_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Velocity = Velocity;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSequenceVelocity_NativeFunctionPtr, (void*)ptr);
		Velocity = ptr->Velocity;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSeqMeshRef(ref TSoftObjectPtr<USkeletalMesh> MeshRef)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqMeshRef_FunctionParams* ptr = (__GetSeqMeshRef_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqMeshRef_NativeFunctionPtr), (void*)ptr, 1);
		if (MeshRef != (TSoftObjectPtr<USkeletalMesh>)null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->MeshRef), ((UnrealObject)MeshRef).NativePtr, 1);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSeqMeshRef_NativeFunctionPtr, (void*)ptr);
		if (MeshRef != (TSoftObjectPtr<USkeletalMesh>)null)
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)MeshRef).NativePtr, (nint)(&ptr->MeshRef), 1);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqMeshRef_NativeFunctionPtr), (void*)ptr, 1);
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
	public unsafe virtual void GetSeqBlendMesh(ref USkeletalMeshComponent? Mesh)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqBlendMesh_FunctionParams* ptr = (__GetSeqBlendMesh_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqBlendMesh_NativeFunctionPtr), (void*)ptr, 1);
		USkeletalMeshComponent? obj = Mesh;
		ptr->Mesh = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSeqBlendMesh_NativeFunctionPtr, (void*)ptr);
		Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(ptr->Mesh);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetSeqBindingTag(ref FName Tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqBindingTag_FunctionParams* ptr = (__GetSeqBindingTag_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetSeqBindingTag_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Tag, Tag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetSeqBindingTag_NativeFunctionPtr, (void*)ptr);
		Tag = ptr->Tag;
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
	public unsafe virtual void LightChanel()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __LightChanel_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndSwitchPose_ToBP(AActor? To, bool Log)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndSwitchPose_ToBP_FunctionParams* ptr = (__EndSwitchPose_ToBP_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EndSwitchPose_ToBP_NativeFunctionPtr), (void*)ptr, 1);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->Log = Log;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndSwitchPose_ToBP_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndSwitchPose_ToSeq(AActor? To, bool Log)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndSwitchPose_ToSeq_FunctionParams* ptr = (__EndSwitchPose_ToSeq_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EndSwitchPose_ToSeq_NativeFunctionPtr), (void*)ptr, 1);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->Log = Log;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndSwitchPose_ToSeq_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BeginSwitchPose_ToBP(AActor? From, AActor? To, float SwitchTime, bool ErrorLog)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__BeginSwitchPose_ToBP_FunctionParams* ptr = (__BeginSwitchPose_ToBP_FunctionParams*)(((long)stackalloc byte[231] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginSwitchPose_ToBP_NativeFunctionPtr), (void*)ptr, 1);
		ptr->From = ((From != null) ? ((UnrealObject)From).NativePtr : IntPtr.Zero);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->SwitchTime = SwitchTime;
		ptr->ErrorLog = ErrorLog;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeginSwitchPose_ToBP_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Begin_Switch_Pose_to_Seq(AActor? From, AActor? To, float SwitchTime, bool ErrorLog)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__Begin_Switch_Pose_to_Seq_FunctionParams* ptr = (__Begin_Switch_Pose_to_Seq_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Begin_Switch_Pose_to_Seq_NativeFunctionPtr), (void*)ptr, 1);
		ptr->From = ((From != null) ? ((UnrealObject)From).NativePtr : IntPtr.Zero);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->SwitchTime = SwitchTime;
		ptr->ErrorLog = ErrorLog;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Begin_Switch_Pose_to_Seq_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 添加扫描效果()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __添加扫描效果_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 卸载角色材质控制器()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __卸载角色材质控制器_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 添加角色材质控制器()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __添加角色材质控制器_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 卸载角色材质控制器组()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __卸载角色材质控制器组_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 添加角色材质控制器组()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __添加角色材质控制器组_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CleanHuluState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CleanHuluState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ChangeHuluState(int State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ChangeHuluState_FunctionParams* ptr = (__ChangeHuluState_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ChangeHuluState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->State = State;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ChangeHuluState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SwitchMeshTransform(bool LevelA)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SwitchMeshTransform_FunctionParams* ptr = (__SwitchMeshTransform_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SwitchMeshTransform_NativeFunctionPtr), (void*)ptr, 1);
		ptr->LevelA = LevelA;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SwitchMeshTransform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndSwitchPose(AActor? To, bool Log)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndSwitchPose_FunctionParams* ptr = (__EndSwitchPose_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EndSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->Log = Log;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndSwitchPose_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BeginSwitchPose(AActor? From, AActor? To, float SwitchTime, bool ErrorLog)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BeginSwitchPose_FunctionParams* ptr = (__BeginSwitchPose_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->From = ((From != null) ? ((UnrealObject)From).NativePtr : IntPtr.Zero);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->SwitchTime = SwitchTime;
		ptr->ErrorLog = ErrorLog;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeginSwitchPose_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void JumpFrame()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __JumpFrame_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe override void ReceiveDestroyed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveDestroyed_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BeginSeqSwitchPose(AActor? From, AActor? To, float SwitchTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BeginSeqSwitchPose_FunctionParams* ptr = (__BeginSeqSwitchPose_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BeginSeqSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->From = ((From != null) ? ((UnrealObject)From).NativePtr : IntPtr.Zero);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->SwitchTime = SwitchTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeginSeqSwitchPose_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndSeqSwitchPose(AActor? To)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndSeqSwitchPose_FunctionParams* ptr = (__EndSeqSwitchPose_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EndSeqSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndSeqSwitchPose_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplySeqCostumeState(int State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ApplySeqCostumeState_FunctionParams* ptr = (__ApplySeqCostumeState_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ApplySeqCostumeState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->State = State;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplySeqCostumeState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearSeqCostumeState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearSeqCostumeState_NativeFunctionPtr, (void*)null);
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
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_BaseRole_Seq_V2_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
