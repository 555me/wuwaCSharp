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

[UnrealObjectPath("/Game/Aki/Sequence/Seq_BP/BP_SeqNPCV2.BP_SeqNPCV2_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SeqNPCV2_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_SeqAudio_C, IUnrealBlueprintInterface, IUnrealInterface, IBPI_SeqTalkActor_C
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
	protected ref struct __SetAnimDataVector_FunctionParams
	{
		[FieldOffset(0)]
		public byte VectorCurveData;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetHairMorphWeight_FunctionParams
	{
		[FieldOffset(0)]
		public float NewWeight;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetHeadTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;

		[FieldOffset(48)]
		public int Index;

		[FieldOffset(64)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetWaistTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;

		[FieldOffset(48)]
		public int Index;

		[FieldOffset(64)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetBackTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;

		[FieldOffset(48)]
		public int Index;

		[FieldOffset(64)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetLegTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;

		[FieldOffset(48)]
		public int Index;

		[FieldOffset(64)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetWeaponTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;

		[FieldOffset(48)]
		public int Index;

		[FieldOffset(64)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __GetArmTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform InTransform;

		[FieldOffset(48)]
		public int Index;

		[FieldOffset(64)]
		public FTransform OutTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetupCastShadow_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIgnoreCastShadow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetSkelTickableWhenPaused_FunctionParams
	{
		[FieldOffset(0)]
		public bool bTickableWhenPaused;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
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

	public const string __ObjectPath = "/Game/Aki/Sequence/Seq_BP/BP_SeqNPCV2.BP_SeqNPCV2_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Skel_Main;

	internal static int __PropertyOffset_SeqRoot;

	internal static int __PropertyOffset_SeqAudio_Seq_V2;

	internal static int __PropertyOffset_ABPC_Body_V2;

	internal static int __PropertyOffset_NpcData;

	internal static int __PropertyOffset_NPC_DA;

	internal static int __PropertyOffset_MaxLod;

	internal static int __PropertyOffset_Forced_LOD;

	internal static int __PropertyOffset_IgnoreSockets;

	internal static int __PropertyOffset_TalkID;

	internal static int __PropertyOffset_TalkID_SP;

	internal static int __PropertyOffset_Float_Curve_Data;

	private TMap<FName, FTransform>? _Float_Curve_Data;

	internal static int __PropertyOffset_SetMobileCustomStencil;

	internal static int __PropertyOffset_StencilVal;

	internal static int __PropertyOffset_SkelTickableWhenPaused;

	internal static int __PropertyOffset_隐藏原有挂件;

	private TArray<FName>? _隐藏原有挂件;

	internal static int __PropertyOffset_HiddenBones;

	private TArray<FName>? _HiddenBones;

	internal static int __PropertyOffset_AssembledMeshes;

	private TArray<USkeletalMeshComponent>? _AssembledMeshes;

	internal static int __PropertyOffset_AssemblyError;

	internal static int __PropertyOffset_AssemblySucceeded;

	internal static int __PropertyOffset_AppliedHiddenBones;

	private TArray<FName>? _AppliedHiddenBones;

	internal static int __PropertyOffset_开启阴影投射;

	internal static int __PropertyOffset_开启阴影投射Cache;

	internal static int __PropertyOffset_HairEffectParts;

	private TArray<FName>? _HairEffectParts;

	internal static int __PropertyOffset_AdaptMaterialController;

	internal static int __PropertyOffset_OriginalSkeletalVisible;

	internal static int __PropertyOffset_SkelMeshArray;

	private TArray<USkeletalMeshComponent>? _SkelMeshArray;

	internal static int __PropertyOffset_LodBias;

	internal static int __PropertyOffset_HairMorphName;

	internal static int __PropertyOffset_HairMorphWeight;

	internal static int __PropertyOffset_CachedSequenceHairMorphComponent;

	internal static int __PropertyOffset_CachedSequenceHairMorphName;

	internal static int __PropertyOffset_CachedSequenceHairMorphWeight;

	internal static int __PropertyOffset_SequenceHairMesh;

	internal static int __PropertyOffset_LastAppliedSequenceHairMorphWeight;

	private static nint __GetSeqTalkId_NativeFunctionPtr;

	private static nint __GetSeqMouthAnimInstance_NativeFunctionPtr;

	private static nint __GetSeqAudio_NativeFunctionPtr;

	private static nint __GetABPC_Body_V2_NativeFunctionPtr;

	private static nint __GetAnimDataTransform_NativeFunctionPtr;

	private static nint __GetAnimDataVector_NativeFunctionPtr;

	private static nint __GetSupportGroupNames_NativeFunctionPtr;

	private static nint __IsCustomSupport_NativeFunctionPtr;

	private static nint __SetAnimDataTransform_NativeFunctionPtr;

	private static nint __SetAnimDataVector_NativeFunctionPtr;

	private static nint __SetHairMorphWeight_NativeFunctionPtr;

	private static nint __ApplySequenceHairMorph_NativeFunctionPtr;

	private static nint __RestoreSequenceHairMorph_NativeFunctionPtr;

	private static nint __ApplyMobileStencil_NativeFunctionPtr;

	private static nint __GetHeadTransform_NativeFunctionPtr;

	private static nint __GetWaistTransform_NativeFunctionPtr;

	private static nint __GetBackTransform_NativeFunctionPtr;

	private static nint __GetLegTransform_NativeFunctionPtr;

	private static nint __GetWeaponTransform_NativeFunctionPtr;

	private static nint __GetArmTransform_NativeFunctionPtr;

	private static nint __SetupHiddenBones_NativeFunctionPtr;

	private static nint __SetupCastShadow_NativeFunctionPtr;

	private static nint __ApplySkelTickableWhenPaused_NativeFunctionPtr;

	private static nint __SetSkelTickableWhenPaused_NativeFunctionPtr;

	private static nint __Clear_Untracked_Construction_Meshes_NativeFunctionPtr;

	private static nint __ApplyHairEffects_NativeFunctionPtr;

	private static nint __UpdateMaterialEffects_NativeFunctionPtr;

	private static nint __ClearAssembledNpc_NativeFunctionPtr;

	private static nint __UpdateNpcByDa_NativeFunctionPtr;

	private static nint __RefreshDynamicSettings_NativeFunctionPtr;

	private static nint __ApplyAssemblyOptions_NativeFunctionPtr;

	private static nint __ApplyRenderSettings_NativeFunctionPtr;

	private static nint __ApplyHiddenBones_NativeFunctionPtr;

	private static nint __BuildEffectiveNpcAsset_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	public unsafe USkeletalMeshComponent? Skel_Main
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Main));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Main), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? SeqRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SeqRoot), (IUnrealUObject)(object)value);
		}
	}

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

	public unsafe UKuroNpcCombineAsset? NpcData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroNpcCombineAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcData), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroNpcCombineAsset? NPC_DA
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroNpcCombineAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NPC_DA));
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

	public unsafe int Forced_LOD
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Forced_LOD);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Forced_LOD) = value;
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

	public unsafe bool SkelTickableWhenPaused
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkelTickableWhenPaused);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkelTickableWhenPaused) = value;
		}
	}

	public TArray<FName> 隐藏原有挂件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _隐藏原有挂件 ?? (_隐藏原有挂件 = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_隐藏原有挂件, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(隐藏原有挂件, value);
		}
	}

	public TArray<FName> HiddenBones
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HiddenBones ?? (_HiddenBones = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_HiddenBones, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(HiddenBones, value);
		}
	}

	public TArray<USkeletalMeshComponent> AssembledMeshes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AssembledMeshes ?? (_AssembledMeshes = new TArray<USkeletalMeshComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_AssembledMeshes, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<USkeletalMeshComponent>(AssembledMeshes, value);
		}
	}

	public unsafe string AssemblyError
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssemblyError));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssemblyError), value);
		}
	}

	public unsafe bool AssemblySucceeded
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssemblySucceeded);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssemblySucceeded) = value;
		}
	}

	public TArray<FName> AppliedHiddenBones
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AppliedHiddenBones ?? (_AppliedHiddenBones = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_AppliedHiddenBones, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(AppliedHiddenBones, value);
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

	public TArray<FName> HairEffectParts
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HairEffectParts ?? (_HairEffectParts = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_HairEffectParts, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(HairEffectParts, value);
		}
	}

	public unsafe bool AdaptMaterialController
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdaptMaterialController);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdaptMaterialController) = value;
		}
	}

	public unsafe bool OriginalSkeletalVisible
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginalSkeletalVisible);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginalSkeletalVisible) = value;
		}
	}

	public TArray<USkeletalMeshComponent> SkelMeshArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkelMeshArray ?? (_SkelMeshArray = new TArray<USkeletalMeshComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_SkelMeshArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<USkeletalMeshComponent>(SkelMeshArray, value);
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

	public unsafe FName HairMorphName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HairMorphName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HairMorphName), value);
		}
	}

	public unsafe float HairMorphWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HairMorphWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HairMorphWeight) = value;
		}
	}

	public unsafe USkeletalMeshComponent? CachedSequenceHairMorphComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedSequenceHairMorphComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedSequenceHairMorphComponent), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName CachedSequenceHairMorphName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedSequenceHairMorphName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedSequenceHairMorphName), value);
		}
	}

	public unsafe float CachedSequenceHairMorphWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedSequenceHairMorphWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedSequenceHairMorphWeight) = value;
		}
	}

	public unsafe USkeletalMeshComponent? SequenceHairMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceHairMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SequenceHairMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float LastAppliedSequenceHairMorphWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastAppliedSequenceHairMorphWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastAppliedSequenceHairMorphWeight) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Seq_BP/BP_SeqNPCV2.BP_SeqNPCV2_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SeqNPCV2_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SeqNPCV2_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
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
	public unsafe virtual void SetHairMorphWeight(float NewWeight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetHairMorphWeight_FunctionParams* ptr = (__SetHairMorphWeight_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetHairMorphWeight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->NewWeight = NewWeight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetHairMorphWeight_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplySequenceHairMorph()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplySequenceHairMorph_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RestoreSequenceHairMorph()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RestoreSequenceHairMorph_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyMobileStencil()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyMobileStencil_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetHeadTransform(FTransform InTransform, int Index, ref FTransform OutTransform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetHeadTransform_FunctionParams* ptr = (__GetHeadTransform_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetHeadTransform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTransform, InTransform);
		ptr->Index = Index;
		Unsafe.Write(&ptr->OutTransform, OutTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetHeadTransform_NativeFunctionPtr, (void*)ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetWaistTransform(FTransform InTransform, int Index, ref FTransform OutTransform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetWaistTransform_FunctionParams* ptr = (__GetWaistTransform_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetWaistTransform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTransform, InTransform);
		ptr->Index = Index;
		Unsafe.Write(&ptr->OutTransform, OutTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetWaistTransform_NativeFunctionPtr, (void*)ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetBackTransform(FTransform InTransform, int Index, ref FTransform OutTransform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetBackTransform_FunctionParams* ptr = (__GetBackTransform_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetBackTransform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTransform, InTransform);
		ptr->Index = Index;
		Unsafe.Write(&ptr->OutTransform, OutTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetBackTransform_NativeFunctionPtr, (void*)ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetLegTransform(FTransform InTransform, int Index, ref FTransform OutTransform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetLegTransform_FunctionParams* ptr = (__GetLegTransform_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetLegTransform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTransform, InTransform);
		ptr->Index = Index;
		Unsafe.Write(&ptr->OutTransform, OutTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetLegTransform_NativeFunctionPtr, (void*)ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetWeaponTransform(FTransform InTransform, int Index, ref FTransform OutTransform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetWeaponTransform_FunctionParams* ptr = (__GetWeaponTransform_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetWeaponTransform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTransform, InTransform);
		ptr->Index = Index;
		Unsafe.Write(&ptr->OutTransform, OutTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetWeaponTransform_NativeFunctionPtr, (void*)ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetArmTransform(FTransform InTransform, int Index, ref FTransform OutTransform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		__GetArmTransform_FunctionParams* ptr = (__GetArmTransform_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetArmTransform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTransform, InTransform);
		ptr->Index = Index;
		Unsafe.Write(&ptr->OutTransform, OutTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetArmTransform_NativeFunctionPtr, (void*)ptr);
		OutTransform = ptr->OutTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupHiddenBones()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupHiddenBones_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupCastShadow(bool bIgnoreCastShadow)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetupCastShadow_FunctionParams* ptr = (__SetupCastShadow_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupCastShadow_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bIgnoreCastShadow = bIgnoreCastShadow;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupCastShadow_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplySkelTickableWhenPaused()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplySkelTickableWhenPaused_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetSkelTickableWhenPaused(bool bTickableWhenPaused)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetSkelTickableWhenPaused_FunctionParams* ptr = (__SetSkelTickableWhenPaused_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSkelTickableWhenPaused_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bTickableWhenPaused = bTickableWhenPaused;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetSkelTickableWhenPaused_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Clear_Untracked_Construction_Meshes()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Clear_Untracked_Construction_Meshes_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyHairEffects()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyHairEffects_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateMaterialEffects()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateMaterialEffects_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearAssembledNpc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearAssembledNpc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateNpcByDa()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateNpcByDa_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RefreshDynamicSettings()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshDynamicSettings_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyAssemblyOptions()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyAssemblyOptions_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyRenderSettings()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyRenderSettings_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyHiddenBones()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyHiddenBones_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BuildEffectiveNpcAsset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BuildEffectiveNpcAsset_NativeFunctionPtr, (void*)null);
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
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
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

	protected BP_SeqNPCV2_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
