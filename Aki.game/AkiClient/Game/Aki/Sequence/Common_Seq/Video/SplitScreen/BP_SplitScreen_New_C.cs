using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen;

[UnrealObjectPath("/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen_New.BP_SplitScreen_New_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SplitScreen_New_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SetLightDirection_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;

		[FieldOffset(8)]
		public float LightYaw;

		[FieldOffset(12)]
		public float FaceLightYaw;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __EulerToForward_FunctionParams
	{
		[FieldOffset(0)]
		public float Pitch;

		[FieldOffset(4)]
		public float Yaw;

		[FieldOffset(8)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 344)]
	protected ref struct __InitKuroMaterialController_FunctionParams
	{
		[FieldOffset(0)]
		public nint KuroMaterialControllerComponent;

		[FieldOffset(8)]
		public nint CharacterActorComponent;

		[FieldOffset(16)]
		public nint PointLightComponent;

		[FieldOffset(24)]
		public FVector PointLight_Location;

		[FieldOffset(36)]
		public FLinearColor PointLight_ToonLightColor;

		[FieldOffset(52)]
		public FLinearColor EyeLightSimulation_TongKong;

		[FieldOffset(68)]
		public FLinearColor EyeLightSimulation_YanBai;

		[FieldOffset(84)]
		public FLinearColor EyeLightSimulation_Color;

		[FieldOffset(100)]
		public float E_LinkPos;

		[FieldOffset(104)]
		public bool Channel0;

		[FieldOffset(105)]
		public bool Channel1;

		[FieldOffset(106)]
		public bool Channel2;

		[FieldOffset(108)]
		public float LightYaw;

		[FieldOffset(112)]
		public float FaceLightYaw;

		[FieldOffset(116)]
		public int RoleId;

		[FieldOffset(120)]
		public int returnHandle;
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

	public const string __ObjectPath = "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen_New.BP_SplitScreen_New_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CharacterActor_3;

	internal static int __PropertyOffset_Character3;

	internal static int __PropertyOffset_CharacterActor_2;

	internal static int __PropertyOffset_Character2;

	internal static int __PropertyOffset_CharacterActor_1;

	internal static int __PropertyOffset_Character1;

	internal static int __PropertyOffset_PointLight3;

	internal static int __PropertyOffset_PointLight2;

	internal static int __PropertyOffset_PointLight1;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_MPC;

	internal static int __PropertyOffset_Angle_LinePosition__LineDistance;

	internal static int __PropertyOffset_E_LinkPos_1;

	internal static int __PropertyOffset_E_LinkPos_2;

	internal static int __PropertyOffset_E_LinkPos_3;

	internal static int __PropertyOffset_LightYaw1;

	internal static int __PropertyOffset_LightYaw2;

	internal static int __PropertyOffset_LightYaw3;

	internal static int __PropertyOffset_FaceLightYaw1;

	internal static int __PropertyOffset_FaceLightYaw2;

	internal static int __PropertyOffset_FaceLightYaw3;

	internal static int __PropertyOffset_PointLight1_Location;

	internal static int __PropertyOffset_PointLight2_Location;

	internal static int __PropertyOffset_PointLight3_Location;

	internal static int __PropertyOffset_PointLight1_ToonLightColor;

	internal static int __PropertyOffset_PointLight2_ToonLightColor;

	internal static int __PropertyOffset_PointLight3_ToonLightColor;

	internal static int __PropertyOffset_EyeLightSimulation_TongKong1;

	internal static int __PropertyOffset_EyeLightSimulation_TongKong2;

	internal static int __PropertyOffset_EyeLightSimulation_TongKong3;

	internal static int __PropertyOffset_EyeLightSimulation_YanBai1;

	internal static int __PropertyOffset_EyeLightSimulation_YanBai2;

	internal static int __PropertyOffset_EyeLightSimulation_YanBai3;

	internal static int __PropertyOffset_EyeLightSimulation_Color1;

	internal static int __PropertyOffset_EyeLightSimulation_Color2;

	internal static int __PropertyOffset_EyeLightSimulation_Color3;

	internal static int __PropertyOffset_MeshPart;

	internal static int __PropertyOffset_Handle1;

	internal static int __PropertyOffset_Handle2;

	internal static int __PropertyOffset_Handle3;

	internal static int __PropertyOffset_KuroMaterialControllerComponent1;

	internal static int __PropertyOffset_KuroMaterialControllerComponent2;

	internal static int __PropertyOffset_KuroMaterialControllerComponent3;

	internal static int __PropertyOffset_textX;

	internal static int __PropertyOffset_textY;

	internal static int __PropertyOffset_Width;

	internal static int __PropertyOffset_LinkCameraLocation;

	internal static int __PropertyOffset_LinkCameraRelativeLocation;

	internal static int __PropertyOffset_IsThree;

	internal static int __PropertyOffset_RoleId1;

	internal static int __PropertyOffset_RoleId2;

	internal static int __PropertyOffset_RoleId3;

	private static nint __SetLightDirection_NativeFunctionPtr;

	private static nint __EulerToForward_NativeFunctionPtr;

	private static nint __SetPosByViewSize_NativeFunctionPtr;

	private static nint __Reset_NativeFunctionPtr;

	private static nint __InitKuroMaterialController_NativeFunctionPtr;

	private static nint __End_NativeFunctionPtr;

	private static nint __Start_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	public unsafe UChildActorComponent? CharacterActor_3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActor_3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActor_3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? Character3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Character3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Character3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? CharacterActor_2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActor_2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActor_2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? Character2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Character2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Character2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? CharacterActor_1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActor_1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActor_1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? Character1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Character1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Character1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UPointLightComponent? PointLight3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPointLightComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UPointLightComponent? PointLight2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPointLightComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UPointLightComponent? PointLight1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPointLightComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight1), (IUnrealUObject)(object)value);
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

	public unsafe UMaterialParameterCollection? MPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName Angle_LinePosition__LineDistance
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle_LinePosition__LineDistance));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Angle_LinePosition__LineDistance), value);
		}
	}

	public unsafe float E_LinkPos_1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_E_LinkPos_1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_E_LinkPos_1) = value;
		}
	}

	public unsafe float E_LinkPos_2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_E_LinkPos_2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_E_LinkPos_2) = value;
		}
	}

	public unsafe float E_LinkPos_3
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_E_LinkPos_3);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_E_LinkPos_3) = value;
		}
	}

	public unsafe float LightYaw1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw1) = value;
		}
	}

	public unsafe float LightYaw2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw2) = value;
		}
	}

	public unsafe float LightYaw3
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw3);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw3) = value;
		}
	}

	public unsafe float FaceLightYaw1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw1) = value;
		}
	}

	public unsafe float FaceLightYaw2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw2) = value;
		}
	}

	public unsafe float FaceLightYaw3
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw3);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw3) = value;
		}
	}

	public unsafe FVector PointLight1_Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight1_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight1_Location), value);
		}
	}

	public unsafe FVector PointLight2_Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight2_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight2_Location), value);
		}
	}

	public unsafe FVector PointLight3_Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight3_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight3_Location), value);
		}
	}

	public unsafe FLinearColor PointLight1_ToonLightColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight1_ToonLightColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight1_ToonLightColor), value);
		}
	}

	public unsafe FLinearColor PointLight2_ToonLightColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight2_ToonLightColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight2_ToonLightColor), value);
		}
	}

	public unsafe FLinearColor PointLight3_ToonLightColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight3_ToonLightColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight3_ToonLightColor), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_TongKong1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_TongKong1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_TongKong1), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_TongKong2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_TongKong2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_TongKong2), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_TongKong3
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_TongKong3));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_TongKong3), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_YanBai1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_YanBai1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_YanBai1), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_YanBai2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_YanBai2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_YanBai2), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_YanBai3
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_YanBai3));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_YanBai3), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_Color1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color1), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_Color2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color2), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_Color3
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color3));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color3), value);
		}
	}

	public unsafe byte MeshPart
	{
		get
		{
			return *(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_MeshPart);
		}
		set
		{
			*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_MeshPart) = value;
		}
	}

	public unsafe int Handle1
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Handle1);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Handle1) = value;
		}
	}

	public unsafe int Handle2
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Handle2);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Handle2) = value;
		}
	}

	public unsafe int Handle3
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Handle3);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Handle3) = value;
		}
	}

	public unsafe UKuroMaterialControllerComponent? KuroMaterialControllerComponent1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroMaterialControllerComponent1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroMaterialControllerComponent1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroMaterialControllerComponent? KuroMaterialControllerComponent2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroMaterialControllerComponent2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroMaterialControllerComponent2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UKuroMaterialControllerComponent? KuroMaterialControllerComponent3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroMaterialControllerComponent3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroMaterialControllerComponent3), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float textX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_textX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_textX) = value;
		}
	}

	public unsafe float textY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_textY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_textY) = value;
		}
	}

	public unsafe float Width
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Width);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Width) = value;
		}
	}

	public unsafe FVector LinkCameraLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCameraLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCameraLocation), value);
		}
	}

	public unsafe FVector LinkCameraRelativeLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCameraRelativeLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LinkCameraRelativeLocation), value);
		}
	}

	public unsafe bool IsThree
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsThree);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsThree) = value;
		}
	}

	public unsafe int RoleId1
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId1);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId1) = value;
		}
	}

	public unsafe int RoleId2
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId2);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId2) = value;
		}
	}

	public unsafe int RoleId3
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId3);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoleId3) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen_New.BP_SplitScreen_New_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SplitScreen_New_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SplitScreen_New_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetLightDirection(USkeletalMeshComponent? Mesh, float LightYaw, float FaceLightYaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetLightDirection_FunctionParams* ptr = (__SetLightDirection_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetLightDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->LightYaw = LightYaw;
		ptr->FaceLightYaw = FaceLightYaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetLightDirection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual FVector EulerToForward(float Pitch, float Yaw)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		__EulerToForward_FunctionParams* ptr = (__EulerToForward_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EulerToForward_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Pitch = Pitch;
		ptr->Yaw = Yaw;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EulerToForward_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPosByViewSize()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPosByViewSize_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Reset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Reset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitKuroMaterialController(UKuroMaterialControllerComponent? KuroMaterialControllerComponent, UChildActorComponent? CharacterActorComponent, UPointLightComponent? PointLightComponent, FVector PointLight_Location, FLinearColor PointLight_ToonLightColor, FLinearColor EyeLightSimulation_TongKong, FLinearColor EyeLightSimulation_YanBai, FLinearColor EyeLightSimulation_Color, float E_LinkPos, bool Channel0, bool Channel1, bool Channel2, float LightYaw, float FaceLightYaw, int RoleId, ref int returnHandle)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		__InitKuroMaterialController_FunctionParams* ptr = (__InitKuroMaterialController_FunctionParams*)(((long)stackalloc byte[359] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InitKuroMaterialController_NativeFunctionPtr), (void*)ptr, 1);
		ptr->KuroMaterialControllerComponent = ((KuroMaterialControllerComponent != null) ? ((UnrealObject)KuroMaterialControllerComponent).NativePtr : IntPtr.Zero);
		ptr->CharacterActorComponent = ((CharacterActorComponent != null) ? ((UnrealObject)CharacterActorComponent).NativePtr : IntPtr.Zero);
		ptr->PointLightComponent = ((PointLightComponent != null) ? ((UnrealObject)PointLightComponent).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->PointLight_Location, PointLight_Location);
		Unsafe.Write(&ptr->PointLight_ToonLightColor, PointLight_ToonLightColor);
		Unsafe.Write(&ptr->EyeLightSimulation_TongKong, EyeLightSimulation_TongKong);
		Unsafe.Write(&ptr->EyeLightSimulation_YanBai, EyeLightSimulation_YanBai);
		Unsafe.Write(&ptr->EyeLightSimulation_Color, EyeLightSimulation_Color);
		ptr->E_LinkPos = E_LinkPos;
		ptr->Channel0 = Channel0;
		ptr->Channel1 = Channel1;
		ptr->Channel2 = Channel2;
		ptr->LightYaw = LightYaw;
		ptr->FaceLightYaw = FaceLightYaw;
		ptr->RoleId = RoleId;
		ptr->returnHandle = returnHandle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitKuroMaterialController_NativeFunctionPtr, (void*)ptr);
		returnHandle = ptr->returnHandle;
	}

	[SkipLocalsInit]
	public unsafe virtual void End()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __End_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Start()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Start_NativeFunctionPtr, (void*)null);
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

	protected BP_SplitScreen_New_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
