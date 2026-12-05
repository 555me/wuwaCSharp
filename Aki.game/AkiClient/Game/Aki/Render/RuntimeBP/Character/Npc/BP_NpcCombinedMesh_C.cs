using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Npc/BP_NpcCombinedMesh.BP_NpcCombinedMesh_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_NpcCombinedMesh_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetSkelTickableWhenPaused_FunctionParams
	{
		[FieldOffset(0)]
		public bool bTickableWhenPaused;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetupCastShadow_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIgnoreCastShadow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 808)]
	protected ref struct __Set_Skeletal_Mesh_Material_FunctionParams
	{
		[FieldOffset(0)]
		public nint ReplaceMaterial;

		[FieldOffset(8)]
		public nint SkeletalMeshComp;

		[FieldOffset(16)]
		public FName ParamName01;

		[FieldOffset(28)]
		public FName ParamName02;

		[FieldOffset(40)]
		public FName SkinColorName;

		[FieldOffset(52)]
		public int NumSlots;

		[FieldOffset(56)]
		public int MaterialIndex;

		[FieldOffset(60)]
		public TEnumAsByte<EBodyPartName> BodyType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Test_FunctionParams
	{
		[FieldOffset(0)]
		public nint SKMesh;

		[FieldOffset(8)]
		public nint MI;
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

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __Set_Skeleton_Mesh_DI_FunctionParams
	{
		[FieldOffset(0)]
		public nint SKMesh;

		[FieldOffset(8)]
		public FName ParamName01;

		[FieldOffset(20)]
		public FName ParamName02;

		[FieldOffset(32)]
		public TEnumAsByte<EBodyPartName> BodyType;

		[FieldOffset(36)]
		public FName SkinColorName;

		[FieldOffset(48)]
		public byte Materials;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __AddSkeletalComponent_FunctionParams
	{
		[FieldOffset(0)]
		public FName Name;

		[FieldOffset(16)]
		public nint SkeletalComp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 608)]
	protected ref struct __Setup_Skeletal_Mesh_Component_FunctionParams
	{
		[FieldOffset(0)]
		public nint InSkeletalMesh;

		[FieldOffset(8)]
		public TEnumAsByte<EBodyPartName> BodyType;

		[FieldOffset(12)]
		public int Index;

		[FieldOffset(16)]
		public bool Suc;

		[FieldOffset(24)]
		public nint SkeletalComp;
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

	[StructLayout(LayoutKind.Explicit, Size = 592)]
	protected ref struct __Setup_Socket_FunctionParams
	{
		[FieldOffset(0)]
		public FName SocketName;

		[FieldOffset(16)]
		public FTransform Transform;

		[FieldOffset(64)]
		public nint SkeletalMesh;

		[FieldOffset(72)]
		public byte MorphTargets;

		[FieldOffset(88)]
		public byte Materials;

		[FieldOffset(104)]
		public int index;

		[FieldOffset(108)]
		public bool Suc;

		[FieldOffset(112)]
		public nint SkeletalComp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __SetupSkeletalMeshComponents_FunctionParams
	{
		[FieldOffset(0)]
		public bool Suc;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetupNpcMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;

		[FieldOffset(8)]
		public bool bIgnoreSockets;

		[FieldOffset(9)]
		public bool bIgnoreCastShadow;

		[FieldOffset(10)]
		public bool IsSuc;

		[FieldOffset(16)]
		public byte SkleMain;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/Npc/BP_NpcCombinedMesh.BP_NpcCombinedMesh_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Skel_Main;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_NpcData;

	internal static int __PropertyOffset_OriginalSkeletalVisible;

	internal static int __PropertyOffset_AllSubSkeletalComponents;

	private TMap<FName, SNpcSetupPartInfo>? _AllSubSkeletalComponents;

	internal static int __PropertyOffset_Target;

	internal static int __PropertyOffset_AllBodyPartName;

	private TMap<FName, TEnumAsByte<EBodyPartName>>? _AllBodyPartName;

	internal static int __PropertyOffset_ColorNPC01;

	internal static int __PropertyOffset_ColorNPC02;

	internal static int __PropertyOffset_Forced_LOD;

	internal static int __PropertyOffset_SkinColor;

	internal static int __PropertyOffset_SkelMeshArray;

	private TArray<USkeletalMeshComponent>? _SkelMeshArray;

	internal static int __PropertyOffset_MINPCs;

	private TArray<UMaterialInstance>? _MINPCs;

	internal static int __PropertyOffset_AdaptMaterialController;

	internal static int __PropertyOffset_Ticked;

	internal static int __PropertyOffset_SkelTickableWhenPaused;

	private static nint __ApplySkelTickableWhenPaused_NativeFunctionPtr;

	private static nint __SetSkelTickableWhenPaused_NativeFunctionPtr;

	private static nint __SetupCastShadow_NativeFunctionPtr;

	private static nint __SetupHiddenBones_NativeFunctionPtr;

	private static nint __SetupChildParts_NativeFunctionPtr;

	private static nint __Set_Skeletal_Mesh_Material_NativeFunctionPtr;

	private static nint __预览MorphTarget_NativeFunctionPtr;

	private static nint __Test_NativeFunctionPtr;

	private static nint __GetHeadTransform_NativeFunctionPtr;

	private static nint __Set_Skeleton_Mesh_DI_NativeFunctionPtr;

	private static nint __AddSkeletalComponent_NativeFunctionPtr;

	private static nint __Setup_Skeletal_Mesh_Component_NativeFunctionPtr;

	private static nint __GetWaistTransform_NativeFunctionPtr;

	private static nint __GetBackTransform_NativeFunctionPtr;

	private static nint __GetLegTransform_NativeFunctionPtr;

	private static nint __GetWeaponTransform_NativeFunctionPtr;

	private static nint __GetArmTransform_NativeFunctionPtr;

	private static nint __Setup_Socket_NativeFunctionPtr;

	private static nint __SetupSockets_NativeFunctionPtr;

	private static nint __SetupSkeletalMeshComponents_NativeFunctionPtr;

	private static nint __ResetNpcMesh_NativeFunctionPtr;

	private static nint __SetupNpcMesh_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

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

	public unsafe PD_NpcSetupData_C? NpcData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_NpcSetupData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcData), (IUnrealUObject)(object)value);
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

	public TMap<FName, SNpcSetupPartInfo> AllSubSkeletalComponents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AllSubSkeletalComponents ?? (_AllSubSkeletalComponents = new TMap<FName, SNpcSetupPartInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_AllSubSkeletalComponents, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, SNpcSetupPartInfo>(AllSubSkeletalComponents, value);
		}
	}

	public unsafe BP_NpcCombinedMesh_C? Target
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_NpcCombinedMesh_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target), (IUnrealUObject)(object)value);
		}
	}

	public TMap<FName, TEnumAsByte<EBodyPartName>> AllBodyPartName
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AllBodyPartName ?? (_AllBodyPartName = new TMap<FName, TEnumAsByte<EBodyPartName>>(((UnrealObject)this).NativePtr + __PropertyOffset_AllBodyPartName, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, TEnumAsByte<EBodyPartName>>(AllBodyPartName, value);
		}
	}

	public unsafe FLinearColor ColorNPC01
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorNPC01));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorNPC01), value);
		}
	}

	public unsafe FLinearColor ColorNPC02
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorNPC02));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorNPC02), value);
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

	public unsafe FLinearColor SkinColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinColor), value);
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

	public TArray<UMaterialInstance> MINPCs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MINPCs ?? (_MINPCs = new TArray<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_MINPCs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstance>(MINPCs, value);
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

	public unsafe bool Ticked
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Ticked);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Ticked) = value;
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

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/Npc/BP_NpcCombinedMesh.BP_NpcCombinedMesh_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_NpcCombinedMesh_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_NpcCombinedMesh_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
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
	public unsafe virtual void SetupCastShadow(bool bIgnoreCastShadow)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetupCastShadow_FunctionParams* ptr = (__SetupCastShadow_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupCastShadow_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bIgnoreCastShadow = bIgnoreCastShadow;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupCastShadow_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupHiddenBones()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupHiddenBones_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupChildParts()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupChildParts_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Skeletal_Mesh_Material(UMaterialInterface? ReplaceMaterial, USkeletalMeshComponent? SkeletalMeshComp, FName ParamName01, FName ParamName02, FName SkinColorName, int NumSlots, int MaterialIndex, EBodyPartName BodyType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		__Set_Skeletal_Mesh_Material_FunctionParams* ptr = (__Set_Skeletal_Mesh_Material_FunctionParams*)(((long)stackalloc byte[823] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Skeletal_Mesh_Material_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ReplaceMaterial = ((ReplaceMaterial != null) ? ((UnrealObject)ReplaceMaterial).NativePtr : IntPtr.Zero);
		ptr->SkeletalMeshComp = ((SkeletalMeshComp != null) ? ((UnrealObject)SkeletalMeshComp).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->ParamName01, ParamName01);
		Unsafe.Write(&ptr->ParamName02, ParamName02);
		Unsafe.Write(&ptr->SkinColorName, SkinColorName);
		ptr->NumSlots = NumSlots;
		ptr->MaterialIndex = MaterialIndex;
		Unsafe.Write(&ptr->BodyType, TEnumAsByte<EBodyPartName>.op_Implicit(BodyType));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Skeletal_Mesh_Material_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 预览MorphTarget()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __预览MorphTarget_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Test(USkeletalMeshComponent? SKMesh, UMaterialInstance? MI)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Test_FunctionParams* ptr = (__Test_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Test_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SKMesh = ((SKMesh != null) ? ((UnrealObject)SKMesh).NativePtr : IntPtr.Zero);
		ptr->MI = ((MI != null) ? ((UnrealObject)MI).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Test_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void Set_Skeleton_Mesh_DI(USkeletalMeshComponent? SKMesh, FName ParamName01, FName ParamName02, EBodyPartName BodyType, FName SkinColorName, ref TArray<UMaterialInterface>? Materials)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		__Set_Skeleton_Mesh_DI_FunctionParams* ptr = (__Set_Skeleton_Mesh_DI_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Skeleton_Mesh_DI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SKMesh = ((SKMesh != null) ? ((UnrealObject)SKMesh).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->ParamName01, ParamName01);
		Unsafe.Write(&ptr->ParamName02, ParamName02);
		Unsafe.Write(&ptr->BodyType, TEnumAsByte<EBodyPartName>.op_Implicit(BodyType));
		Unsafe.Write(&ptr->SkinColorName, SkinColorName);
		TArray<UMaterialInterface>? obj = Materials;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UMaterialInterface>(obj, (nint)(&ptr->Materials));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Skeleton_Mesh_DI_NativeFunctionPtr, (void*)ptr);
		TArray<UMaterialInterface>? obj2 = Materials;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->Materials));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Skeleton_Mesh_DI_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void AddSkeletalComponent(FName Name, USkeletalMeshComponent? SkeletalComp)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__AddSkeletalComponent_FunctionParams* ptr = (__AddSkeletalComponent_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddSkeletalComponent_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Name, Name);
		ptr->SkeletalComp = ((SkeletalComp != null) ? ((UnrealObject)SkeletalComp).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddSkeletalComponent_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Setup_Skeletal_Mesh_Component(USkeletalMesh? InSkeletalMesh, EBodyPartName BodyType, int Index, ref bool Suc, ref USkeletalMeshComponent? SkeletalComp)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		__Setup_Skeletal_Mesh_Component_FunctionParams* ptr = (__Setup_Skeletal_Mesh_Component_FunctionParams*)(((long)stackalloc byte[623] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Setup_Skeletal_Mesh_Component_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InSkeletalMesh = ((InSkeletalMesh != null) ? ((UnrealObject)InSkeletalMesh).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->BodyType, TEnumAsByte<EBodyPartName>.op_Implicit(BodyType));
		ptr->Index = Index;
		ptr->Suc = Suc;
		USkeletalMeshComponent? obj = SkeletalComp;
		ptr->SkeletalComp = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Setup_Skeletal_Mesh_Component_NativeFunctionPtr, (void*)ptr);
		Suc = ptr->Suc;
		SkeletalComp = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(ptr->SkeletalComp);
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
	public unsafe virtual void Setup_Socket(FName SocketName, FTransform Transform, USkeletalMesh? SkeletalMesh, ref TArray<FMorphTargetPreviewItem>? MorphTargets, ref TArray<SNpcHookPartMaterial>? Materials, int index, ref bool Suc, ref USkeletalMeshComponent? SkeletalComp)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		__Setup_Socket_FunctionParams* ptr = (__Setup_Socket_FunctionParams*)(((long)stackalloc byte[607] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Setup_Socket_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->SocketName, SocketName);
		Unsafe.Write(&ptr->Transform, Transform);
		ptr->SkeletalMesh = ((SkeletalMesh != null) ? ((UnrealObject)SkeletalMesh).NativePtr : IntPtr.Zero);
		TArray<FMorphTargetPreviewItem>? obj = MorphTargets;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FMorphTargetPreviewItem>(obj, (nint)(&ptr->MorphTargets));
		}
		TArray<SNpcHookPartMaterial>? obj2 = Materials;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<SNpcHookPartMaterial>(obj2, (nint)(&ptr->Materials));
		}
		ptr->index = index;
		ptr->Suc = Suc;
		USkeletalMeshComponent? obj3 = SkeletalComp;
		ptr->SkeletalComp = ((obj3 != null) ? ((UnrealObject)obj3).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Setup_Socket_NativeFunctionPtr, (void*)ptr);
		TArray<FMorphTargetPreviewItem>? obj4 = MorphTargets;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->MorphTargets));
		}
		TArray<SNpcHookPartMaterial>? obj5 = Materials;
		if (obj5 != null)
		{
			((UnrealProxyObject)obj5).MoveAssign((nint)(&ptr->Materials));
		}
		Suc = ptr->Suc;
		SkeletalComp = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(ptr->SkeletalComp);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__Setup_Socket_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupSockets()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupSockets_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupSkeletalMeshComponents(ref bool Suc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetupSkeletalMeshComponents_FunctionParams* ptr = (__SetupSkeletalMeshComponents_FunctionParams*)(((long)stackalloc byte[127] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupSkeletalMeshComponents_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Suc = Suc;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupSkeletalMeshComponents_NativeFunctionPtr, (void*)ptr);
		Suc = ptr->Suc;
	}

	[SkipLocalsInit]
	public unsafe virtual void ResetNpcMesh()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ResetNpcMesh_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetupNpcMesh(PD_NpcSetupData_C? Data, bool bIgnoreSockets, bool bIgnoreCastShadow, ref bool IsSuc, ref TArray<USkeletalMeshComponent>? SkleMain)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		__SetupNpcMesh_FunctionParams* ptr = (__SetupNpcMesh_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupNpcMesh_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->bIgnoreSockets = bIgnoreSockets;
		ptr->bIgnoreCastShadow = bIgnoreCastShadow;
		ptr->IsSuc = IsSuc;
		TArray<USkeletalMeshComponent>? obj = SkleMain;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<USkeletalMeshComponent>(obj, (nint)(&ptr->SkleMain));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetupNpcMesh_NativeFunctionPtr, (void*)ptr);
		IsSuc = ptr->IsSuc;
		TArray<USkeletalMeshComponent>? obj2 = SkleMain;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->SkleMain));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetupNpcMesh_NativeFunctionPtr), (void*)ptr, 1);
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

	protected BP_NpcCombinedMesh_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
