using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Sequence.Seq_BP;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/BP_Cinematics_Tick.BP_Cinematics_Tick_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Cinematics_Tick_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UpdateCameraCollision_FunctionParams
	{
		[FieldOffset(0)]
		public nint InActor;

		[FieldOffset(8)]
		public bool IsDisableCameraCollision;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __EulerToForward_FunctionParams
	{
		[FieldOffset(0)]
		public float Pitch;

		[FieldOffset(4)]
		public float Yaw;

		[FieldOffset(8)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __UpdateMeshAndEffectState_FunctionParams
	{
		[FieldOffset(0)]
		public nint InActor;

		[FieldOffset(8)]
		public bool IsHideMesh;

		[FieldOffset(9)]
		public bool IsHideEffect;

		[FieldOffset(10)]
		public bool isDestroyed;

		[FieldOffset(11)]
		public bool IsHideNpcMesh;

		[FieldOffset(12)]
		public bool IsHideNpcEffect;

		[FieldOffset(16)]
		public float HideDistance;

		[FieldOffset(24)]
		public FString BasisBoneName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetActorLight_FunctionParams
	{
		[FieldOffset(0)]
		public nint InActor;

		[FieldOffset(8)]
		public float LightYaw;

		[FieldOffset(12)]
		public float LightPitch;

		[FieldOffset(16)]
		public float FaceLightYaw;

		[FieldOffset(20)]
		public bool IsRevert;

		[FieldOffset(21)]
		public bool UsePointLight;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __ProcessCombinNPC_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;

		[FieldOffset(8)]
		public float LightYaw;

		[FieldOffset(12)]
		public float FaceLightYaw;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __RevertLightDirection_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetLightDirection_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;

		[FieldOffset(8)]
		public float LightYaw;

		[FieldOffset(12)]
		public float LightPitch;

		[FieldOffset(16)]
		public float FaceLightYaw;

		[FieldOffset(20)]
		public bool UsePointLight;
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

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialController/BP_Cinematics_Tick.BP_Cinematics_Tick_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Is_Tick;

	internal static int __PropertyOffset_BP_Character_1;

	internal static int __PropertyOffset_Character_1_LightYaw;

	internal static int __PropertyOffset_Character_1_FaceLightYaw;

	internal static int __PropertyOffset_BP_Character_2;

	internal static int __PropertyOffset_Character_2_LightYaw;

	internal static int __PropertyOffset_Character_2_FaceLightYaw;

	internal static int __PropertyOffset_BP_Character_3;

	internal static int __PropertyOffset_Character_3_LightYaw;

	internal static int __PropertyOffset_Character_3_FaceLightYaw;

	internal static int __PropertyOffset_BP_Character_4;

	internal static int __PropertyOffset_Character_4_LightYaw;

	internal static int __PropertyOffset_Character_4_FaceLightYaw;

	internal static int __PropertyOffset_SkeletalMesh_1;

	internal static int __PropertyOffset_SkeletalMesh_1_LightYaw;

	internal static int __PropertyOffset_SkeletalMesh_1_FaceLightYaw;

	internal static int __PropertyOffset_SkeletalMesh_2;

	internal static int __PropertyOffset_SkeletalMesh_2_LightYaw;

	internal static int __PropertyOffset_SkeletalMesh_2_FaceLightYaw;

	internal static int __PropertyOffset_SkeletalMesh_3;

	internal static int __PropertyOffset_SkeletalMesh_3_LightYaw;

	internal static int __PropertyOffset_SkeletalMesh_3_FaceLightYaw;

	internal static int __PropertyOffset_SkeletalMesh_4;

	internal static int __PropertyOffset_SkeletalMesh_4_LightYaw;

	internal static int __PropertyOffset_SkeletalMesh_4_FaceLightYaw;

	internal static int __PropertyOffset_SkeletalMesh_5;

	internal static int __PropertyOffset_SkeletalMesh_5_LightYaw;

	internal static int __PropertyOffset_SkeletalMesh_5_FaceLightYaw;

	internal static int __PropertyOffset_SkeletalMesh_6;

	internal static int __PropertyOffset_SkeletalMesh_6_LightYaw;

	internal static int __PropertyOffset_SkeletalMesh_6_FaceLightYaw;

	internal static int __PropertyOffset_UISceneRole;

	internal static int __PropertyOffset_UISceneRole_2;

	internal static int __PropertyOffset_BP_NanzhuSeqV2;

	internal static int __PropertyOffset_BP_NanzhuSeqV2_LightYaw;

	internal static int __PropertyOffset_BP_NanzhuSeqV2_LightPitch;

	internal static int __PropertyOffset_BP_NanzhuSeqV2_FaceLightYaw;

	internal static int __PropertyOffset_BP_NanzhuSeqV2_UsePointLight;

	internal static int __PropertyOffset_BP_NvzhuSeqV2;

	internal static int __PropertyOffset_BP_NvzhuSeqV2_LightYaw;

	internal static int __PropertyOffset_BP_NvzhuSeqV2_LightPitch;

	internal static int __PropertyOffset_BP_NvzhuSeqV2_FaceLightYaw;

	internal static int __PropertyOffset_BP_NvzhuSeqV2_UsePointLight;

	internal static int __PropertyOffset_Target_1;

	internal static int __PropertyOffset_Target_1_LightYaw;

	internal static int __PropertyOffset_Target_1_LightPitch;

	internal static int __PropertyOffset_Target_1_FaceLightYaw;

	internal static int __PropertyOffset_Target_1_UsePointLight;

	internal static int __PropertyOffset_Target_2;

	internal static int __PropertyOffset_Target_2_LightYaw;

	internal static int __PropertyOffset_Target_2_LightPitch;

	internal static int __PropertyOffset_Target_2_FaceLightYaw;

	internal static int __PropertyOffset_Target_2_UsePointLight;

	internal static int __PropertyOffset_Target_3;

	internal static int __PropertyOffset_Target_3_LightYaw;

	internal static int __PropertyOffset_Target_3_LightPitch;

	internal static int __PropertyOffset_Target_3_FaceLightYaw;

	internal static int __PropertyOffset_Target_3_UsePointLight;

	internal static int __PropertyOffset_Target_4;

	internal static int __PropertyOffset_Target_4_LightYaw;

	internal static int __PropertyOffset_Target_4_LightPitch;

	internal static int __PropertyOffset_Target_4_FaceLightYaw;

	internal static int __PropertyOffset_Target_4_UsePointLight;

	internal static int __PropertyOffset_Target_5;

	internal static int __PropertyOffset_Target_5_LightYaw;

	internal static int __PropertyOffset_Target_5_LightPitch;

	internal static int __PropertyOffset_Target_5_FaceLightYaw;

	internal static int __PropertyOffset_Target_5_UsePointLight;

	internal static int __PropertyOffset_Target_6;

	internal static int __PropertyOffset_Target_6_LightYaw;

	internal static int __PropertyOffset_Target_6_LightPitch;

	internal static int __PropertyOffset_Target_6_FaceLightYaw;

	internal static int __PropertyOffset_IsHideMesh;

	internal static int __PropertyOffset_IsHideEffect;

	internal static int __PropertyOffset_LightShakeSpeed_Float;

	internal static int __PropertyOffset_LightShakeSpeed_Float_Default;

	internal static int __PropertyOffset_LightShakePositionX_Float;

	internal static int __PropertyOffset_LightShakePositionX_Float_Default;

	internal static int __PropertyOffset_LightShakePositionY_Float;

	internal static int __PropertyOffset_LightShakePositionY_Float_Default;

	internal static int __PropertyOffset_LightShakeScale_Float;

	internal static int __PropertyOffset_LightShakeScale_Float_Default;

	internal static int __PropertyOffset_MainTexColorTint_Vector;

	internal static int __PropertyOffset_MainTexColorTint_Vector_Default;

	internal static int __PropertyOffset_MaterialControllerToggle;

	internal static int __PropertyOffset_ReceiveRoleLight;

	internal static int __PropertyOffset_IsDisableCameraCollision;

	internal static int __PropertyOffset_IsAutonomousHideMesh;

	internal static int __PropertyOffset_IsAutonomousHideEffect;

	internal static int __PropertyOffset_IsAutonomousHideNpcMesh;

	internal static int __PropertyOffset_IsAutonomousHideNpcEffect;

	internal static int __PropertyOffset_IsHideNpcMesh;

	internal static int __PropertyOffset_IsHideNpcEffect;

	internal static int __PropertyOffset_HideDistance;

	internal static int __PropertyOffset_BasisBoneName;

	internal static int __PropertyOffset_Target_6_UsePointLight;

	internal static int __PropertyOffset_LightYawNotAddRotate;

	internal static int __PropertyOffset_SubCameraSize1;

	internal static int __PropertyOffset_SubCameraName1;

	internal static int __PropertyOffset_SubCameraLocation1;

	internal static int __PropertyOffset_SubCameraSize2;

	internal static int __PropertyOffset_SubCameraName2;

	internal static int __PropertyOffset_SubCameraLocation2;

	internal static int __PropertyOffset_SeamlessSubCamera1;

	internal static int __PropertyOffset_SeamlessSubCamera2;

	internal static int __PropertyOffset_IsHideTeammateMesh;

	internal static int __PropertyOffset_IsHideTeammateEffect;

	internal static int __PropertyOffset_IsAutonomousHideTeammateMesh;

	internal static int __PropertyOffset_IsAutonomousHideTeammateEffect;

	private static nint __UpdateSeparateCamera_NativeFunctionPtr;

	private static nint __UpdateCameraCollision_NativeFunctionPtr;

	private static nint __EulerToForward_NativeFunctionPtr;

	private static nint __UpdateMeshAndEffectState_NativeFunctionPtr;

	private static nint __SetActorLight_NativeFunctionPtr;

	private static nint __ProcessCombinNPC_NativeFunctionPtr;

	private static nint __RevertLightDirection_NativeFunctionPtr;

	private static nint __SetLightDirection_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveDestroyed_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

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

	public unsafe int Is_Tick
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_Tick);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Is_Tick) = value;
		}
	}

	public unsafe ABaseCharacter? BP_Character_1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Character_1_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_1_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_1_LightYaw) = value;
		}
	}

	public unsafe float Character_1_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_1_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_1_FaceLightYaw) = value;
		}
	}

	public unsafe ABaseCharacter? BP_Character_2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Character_2_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_2_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_2_LightYaw) = value;
		}
	}

	public unsafe float Character_2_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_2_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_2_FaceLightYaw) = value;
		}
	}

	public unsafe ABaseCharacter? BP_Character_3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Character_3_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_3_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_3_LightYaw) = value;
		}
	}

	public unsafe float Character_3_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_3_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_3_FaceLightYaw) = value;
		}
	}

	public unsafe ABaseCharacter? BP_Character_4
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_4));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_Character_4), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Character_4_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_4_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_4_LightYaw) = value;
		}
	}

	public unsafe float Character_4_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_4_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Character_4_FaceLightYaw) = value;
		}
	}

	public unsafe ASkeletalMeshActor? SkeletalMesh_1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float SkeletalMesh_1_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_1_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_1_LightYaw) = value;
		}
	}

	public unsafe float SkeletalMesh_1_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_1_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_1_FaceLightYaw) = value;
		}
	}

	public unsafe ASkeletalMeshActor? SkeletalMesh_2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float SkeletalMesh_2_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_2_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_2_LightYaw) = value;
		}
	}

	public unsafe float SkeletalMesh_2_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_2_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_2_FaceLightYaw) = value;
		}
	}

	public unsafe ASkeletalMeshActor? SkeletalMesh_3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float SkeletalMesh_3_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_3_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_3_LightYaw) = value;
		}
	}

	public unsafe float SkeletalMesh_3_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_3_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_3_FaceLightYaw) = value;
		}
	}

	public unsafe ASkeletalMeshActor? SkeletalMesh_4
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_4));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_4), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float SkeletalMesh_4_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_4_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_4_LightYaw) = value;
		}
	}

	public unsafe float SkeletalMesh_4_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_4_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_4_FaceLightYaw) = value;
		}
	}

	public unsafe ASkeletalMeshActor? SkeletalMesh_5
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_5));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_5), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float SkeletalMesh_5_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_5_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_5_LightYaw) = value;
		}
	}

	public unsafe float SkeletalMesh_5_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_5_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_5_FaceLightYaw) = value;
		}
	}

	public unsafe ASkeletalMeshActor? SkeletalMesh_6
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASkeletalMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_6));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_6), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float SkeletalMesh_6_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_6_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_6_LightYaw) = value;
		}
	}

	public unsafe float SkeletalMesh_6_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_6_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh_6_FaceLightYaw) = value;
		}
	}

	public unsafe USkeletalMeshComponent? UISceneRole
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UISceneRole));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UISceneRole), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? UISceneRole_2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UISceneRole_2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UISceneRole_2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? BP_NanzhuSeqV2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float BP_NanzhuSeqV2_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_LightYaw) = value;
		}
	}

	public unsafe float BP_NanzhuSeqV2_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_LightPitch) = value;
		}
	}

	public unsafe float BP_NanzhuSeqV2_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_FaceLightYaw) = value;
		}
	}

	public unsafe bool BP_NanzhuSeqV2_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NanzhuSeqV2_UsePointLight) = value;
		}
	}

	public unsafe AActor? BP_NvzhuSeqV2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float BP_NvzhuSeqV2_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_LightYaw) = value;
		}
	}

	public unsafe float BP_NvzhuSeqV2_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_LightPitch) = value;
		}
	}

	public unsafe float BP_NvzhuSeqV2_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_FaceLightYaw) = value;
		}
	}

	public unsafe bool BP_NvzhuSeqV2_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BP_NvzhuSeqV2_UsePointLight) = value;
		}
	}

	public unsafe AActor? Target_1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Target_1_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_LightYaw) = value;
		}
	}

	public unsafe float Target_1_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_LightPitch) = value;
		}
	}

	public unsafe float Target_1_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_FaceLightYaw) = value;
		}
	}

	public unsafe bool Target_1_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_1_UsePointLight) = value;
		}
	}

	public unsafe AActor? Target_2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Target_2_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_LightYaw) = value;
		}
	}

	public unsafe float Target_2_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_LightPitch) = value;
		}
	}

	public unsafe float Target_2_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_FaceLightYaw) = value;
		}
	}

	public unsafe bool Target_2_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_2_UsePointLight) = value;
		}
	}

	public unsafe AActor? Target_3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Target_3_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_LightYaw) = value;
		}
	}

	public unsafe float Target_3_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_LightPitch) = value;
		}
	}

	public unsafe float Target_3_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_FaceLightYaw) = value;
		}
	}

	public unsafe bool Target_3_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_3_UsePointLight) = value;
		}
	}

	public unsafe AActor? Target_4
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Target_4_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_LightYaw) = value;
		}
	}

	public unsafe float Target_4_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_LightPitch) = value;
		}
	}

	public unsafe float Target_4_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_FaceLightYaw) = value;
		}
	}

	public unsafe bool Target_4_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_4_UsePointLight) = value;
		}
	}

	public unsafe AActor? Target_5
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Target_5_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_LightYaw) = value;
		}
	}

	public unsafe float Target_5_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_LightPitch) = value;
		}
	}

	public unsafe float Target_5_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_FaceLightYaw) = value;
		}
	}

	public unsafe bool Target_5_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_5_UsePointLight) = value;
		}
	}

	public unsafe AActor? Target_6
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Target_6_LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_LightYaw) = value;
		}
	}

	public unsafe float Target_6_LightPitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_LightPitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_LightPitch) = value;
		}
	}

	public unsafe float Target_6_FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_FaceLightYaw) = value;
		}
	}

	public unsafe bool IsHideMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideMesh) = value;
		}
	}

	public unsafe bool IsHideEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideEffect) = value;
		}
	}

	public unsafe float LightShakeSpeed_Float
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeSpeed_Float);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeSpeed_Float) = value;
		}
	}

	public unsafe float LightShakeSpeed_Float_Default
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeSpeed_Float_Default);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeSpeed_Float_Default) = value;
		}
	}

	public unsafe float LightShakePositionX_Float
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionX_Float);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionX_Float) = value;
		}
	}

	public unsafe float LightShakePositionX_Float_Default
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionX_Float_Default);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionX_Float_Default) = value;
		}
	}

	public unsafe float LightShakePositionY_Float
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionY_Float);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionY_Float) = value;
		}
	}

	public unsafe float LightShakePositionY_Float_Default
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionY_Float_Default);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakePositionY_Float_Default) = value;
		}
	}

	public unsafe float LightShakeScale_Float
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeScale_Float);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeScale_Float) = value;
		}
	}

	public unsafe float LightShakeScale_Float_Default
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeScale_Float_Default);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightShakeScale_Float_Default) = value;
		}
	}

	public unsafe FVector MainTexColorTint_Vector
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainTexColorTint_Vector));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainTexColorTint_Vector), value);
		}
	}

	public unsafe FVector MainTexColorTint_Vector_Default
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainTexColorTint_Vector_Default));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainTexColorTint_Vector_Default), value);
		}
	}

	public unsafe bool MaterialControllerToggle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialControllerToggle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialControllerToggle) = value;
		}
	}

	public unsafe bool ReceiveRoleLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReceiveRoleLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReceiveRoleLight) = value;
		}
	}

	public unsafe bool IsDisableCameraCollision
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDisableCameraCollision);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDisableCameraCollision) = value;
		}
	}

	public unsafe bool IsAutonomousHideMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideMesh) = value;
		}
	}

	public unsafe bool IsAutonomousHideEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideEffect) = value;
		}
	}

	public unsafe bool IsAutonomousHideNpcMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideNpcMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideNpcMesh) = value;
		}
	}

	public unsafe bool IsAutonomousHideNpcEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideNpcEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideNpcEffect) = value;
		}
	}

	public unsafe bool IsHideNpcMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideNpcMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideNpcMesh) = value;
		}
	}

	public unsafe bool IsHideNpcEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideNpcEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideNpcEffect) = value;
		}
	}

	public unsafe float HideDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideDistance) = value;
		}
	}

	public unsafe string BasisBoneName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BasisBoneName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BasisBoneName), value);
		}
	}

	public unsafe bool Target_6_UsePointLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_UsePointLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target_6_UsePointLight) = value;
		}
	}

	public unsafe bool LightYawNotAddRotate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYawNotAddRotate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYawNotAddRotate) = value;
		}
	}

	public unsafe FVector2D SubCameraSize1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraSize1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraSize1), value);
		}
	}

	public unsafe string SubCameraName1
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraName1));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraName1), value);
		}
	}

	public unsafe FVector2D SubCameraLocation1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraLocation1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraLocation1), value);
		}
	}

	public unsafe FVector2D SubCameraSize2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraSize2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraSize2), value);
		}
	}

	public unsafe string SubCameraName2
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraName2));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraName2), value);
		}
	}

	public unsafe FVector2D SubCameraLocation2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraLocation2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraLocation2), value);
		}
	}

	public unsafe bool SeamlessSubCamera1
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeamlessSubCamera1);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeamlessSubCamera1) = value;
		}
	}

	public unsafe bool SeamlessSubCamera2
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeamlessSubCamera2);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeamlessSubCamera2) = value;
		}
	}

	public unsafe bool IsHideTeammateMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideTeammateMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideTeammateMesh) = value;
		}
	}

	public unsafe bool IsHideTeammateEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideTeammateEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHideTeammateEffect) = value;
		}
	}

	public unsafe bool IsAutonomousHideTeammateMesh
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideTeammateMesh);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideTeammateMesh) = value;
		}
	}

	public unsafe bool IsAutonomousHideTeammateEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideTeammateEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutonomousHideTeammateEffect) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/MaterialController/BP_Cinematics_Tick.BP_Cinematics_Tick_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Cinematics_Tick_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Cinematics_Tick_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateSeparateCamera()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateSeparateCamera_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCameraCollision(AActor? InActor, bool IsDisableCameraCollision)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateCameraCollision_FunctionParams* ptr = (__UpdateCameraCollision_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateCameraCollision_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InActor = ((InActor != null) ? ((UnrealObject)InActor).NativePtr : IntPtr.Zero);
		ptr->IsDisableCameraCollision = IsDisableCameraCollision;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCameraCollision_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual FVector EulerToForward(float Pitch, float Yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		__EulerToForward_FunctionParams* ptr = (__EulerToForward_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EulerToForward_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Pitch = Pitch;
		ptr->Yaw = Yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EulerToForward_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateMeshAndEffectState(AActor? InActor, bool IsHideMesh, bool IsHideEffect, bool isDestroyed, bool IsHideNpcMesh, bool IsHideNpcEffect, float HideDistance, string BasisBoneName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		__UpdateMeshAndEffectState_FunctionParams* ptr = (__UpdateMeshAndEffectState_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateMeshAndEffectState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InActor = ((InActor != null) ? ((UnrealObject)InActor).NativePtr : IntPtr.Zero);
		ptr->IsHideMesh = IsHideMesh;
		ptr->IsHideEffect = IsHideEffect;
		ptr->isDestroyed = isDestroyed;
		ptr->IsHideNpcMesh = IsHideNpcMesh;
		ptr->IsHideNpcEffect = IsHideNpcEffect;
		ptr->HideDistance = HideDistance;
		FString.CopyFrom((void*)(&ptr->BasisBoneName), BasisBoneName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateMeshAndEffectState_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateMeshAndEffectState_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetActorLight(AActor? InActor, float LightYaw, float LightPitch, float FaceLightYaw, bool IsRevert, bool UsePointLight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetActorLight_FunctionParams* ptr = (__SetActorLight_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetActorLight_NativeFunctionPtr), (void*)ptr, 1);
		ptr->InActor = ((InActor != null) ? ((UnrealObject)InActor).NativePtr : IntPtr.Zero);
		ptr->LightYaw = LightYaw;
		ptr->LightPitch = LightPitch;
		ptr->FaceLightYaw = FaceLightYaw;
		ptr->IsRevert = IsRevert;
		ptr->UsePointLight = UsePointLight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetActorLight_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ProcessCombinNPC(BP_SeqNPC_C? Mesh, float LightYaw, float FaceLightYaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ProcessCombinNPC_FunctionParams* ptr = (__ProcessCombinNPC_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ProcessCombinNPC_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->LightYaw = LightYaw;
		ptr->FaceLightYaw = FaceLightYaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ProcessCombinNPC_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void RevertLightDirection(USkeletalMeshComponent? Mesh)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__RevertLightDirection_FunctionParams* ptr = (__RevertLightDirection_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RevertLightDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RevertLightDirection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetLightDirection(USkeletalMeshComponent? Mesh, float LightYaw, float LightPitch, float FaceLightYaw, bool UsePointLight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetLightDirection_FunctionParams* ptr = (__SetLightDirection_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetLightDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->LightYaw = LightYaw;
		ptr->LightPitch = LightPitch;
		ptr->FaceLightYaw = FaceLightYaw;
		ptr->UsePointLight = UsePointLight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetLightDirection_NativeFunctionPtr, (void*)ptr);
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
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	protected BP_Cinematics_Tick_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
