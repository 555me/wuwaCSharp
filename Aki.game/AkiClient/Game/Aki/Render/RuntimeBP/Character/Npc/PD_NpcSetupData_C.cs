using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Npc/PD_NpcSetupData.PD_NpcSetupData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PD_NpcSetupData_C : UKuroNpcDataAsset, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __IsSeq_FunctionParams
	{
		[FieldOffset(0)]
		public bool bSeq;
	}

	[StructLayout(LayoutKind.Explicit, Size = 560)]
	protected ref struct __GetOutlineReference_FunctionParams
	{
		[FieldOffset(0)]
		public bool bSeq;

		[FieldOffset(8)]
		public nint Skel;

		[FieldOffset(16)]
		public nint mat;

		[FieldOffset(24)]
		public byte mat_extra;

		[FieldOffset(40)]
		public byte OutOLMat;
	}

	[StructLayout(LayoutKind.Explicit, Size = 704)]
	protected ref struct __Set_Single_Override_FunctionParams
	{
		[FieldOffset(0)]
		public nint skel_mesh;

		[FieldOffset(8)]
		public nint mat;

		[FieldOffset(16)]
		public byte mat_extra;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetAllPartMaterials_FunctionParams
	{
		[FieldOffset(0)]
		public byte Results;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetAllParts_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutParts;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSkelBody_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSkelBodyDown_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSkelBodyUp_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSkelFace_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSkelHair_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSkelMain_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 13)]
	protected ref struct __IsEmpty_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/Npc/PD_NpcSetupData.PD_NpcSetupData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Skel_Hair;

	internal static int __PropertyOffset_Skel_Hair_Color;

	internal static int __PropertyOffset_Skel_Face;

	internal static int __PropertyOffset_Skel_BodyUp;

	internal static int __PropertyOffset_Skel_BodyUp_Color;

	internal static int __PropertyOffset_Skel_BodyDown;

	internal static int __PropertyOffset_Skel_BodyDown_Color;

	internal static int __PropertyOffset_Skel_Body;

	internal static int __PropertyOffset_bDyeColor;

	internal static int __PropertyOffset_SkinDyeColor;

	internal static int __PropertyOffset_NpcSetupType;

	internal static int __PropertyOffset_Skel_Main;

	internal static int __PropertyOffset_Hook_Arm;

	private TArray<SNpcHookPart>? _Hook_Arm;

	internal static int __PropertyOffset_Hook_Arm_Socket;

	internal static int __PropertyOffset_Hook_Waist;

	private TArray<SNpcHookPart>? _Hook_Waist;

	internal static int __PropertyOffset_Hook_Waist_Socket;

	internal static int __PropertyOffset_Hook_Back;

	private TArray<SNpcHookPart>? _Hook_Back;

	internal static int __PropertyOffset_Hook_Back_Socket;

	internal static int __PropertyOffset_Hook_Weapon;

	private TArray<SNpcHookPart>? _Hook_Weapon;

	internal static int __PropertyOffset_Hook_Weapon_Socket;

	internal static int __PropertyOffset_Hook_Leg;

	private TArray<SNpcHookPart>? _Hook_Leg;

	internal static int __PropertyOffset_Hook_Leg_Socket;

	internal static int __PropertyOffset_Body_Dyecolor01;

	internal static int __PropertyOffset_Body_Dyecolor02;

	internal static int __PropertyOffset_Hook_Head;

	private TArray<SNpcHookPart>? _Hook_Head;

	internal static int __PropertyOffset_Hook_Head_Socket;

	internal static int __PropertyOffset_Hair_Mat;

	internal static int __PropertyOffset_Skel_BodyUp_Mat;

	internal static int __PropertyOffset_Skel_BodyDown_Mat;

	internal static int __PropertyOffset_Skel_Body_Mat;

	internal static int __PropertyOffset_Skel_Body_Mat_Extra;

	private TArray<UMaterialInstance>? _Skel_Body_Mat_Extra;

	internal static int __PropertyOffset_Hair_Mat_Extra;

	private TArray<UMaterialInstance>? _Hair_Mat_Extra;

	internal static int __PropertyOffset_Face_Mat;

	internal static int __PropertyOffset_Face_Mat_Extra;

	private TArray<UMaterialInstance>? _Face_Mat_Extra;

	internal static int __PropertyOffset_Skel_BodyUp_Mat_Extra;

	private TArray<UMaterialInstance>? _Skel_BodyUp_Mat_Extra;

	internal static int __PropertyOffset_Skel_BodyDown_Mat_Extra;

	private TArray<UMaterialInstance>? _Skel_BodyDown_Mat_Extra;

	internal static int __PropertyOffset_ReferencedOulineMaterials;

	private TArray<UMaterialInterface>? _ReferencedOulineMaterials;

	internal static int __PropertyOffset_ChildParts;

	private TArray<SNpcChildPart>? _ChildParts;

	internal static int __PropertyOffset_HideParentBoneNames;

	private TArray<FName>? _HideParentBoneNames;

	internal static int __PropertyOffset_Hook_Arm_L;

	private TArray<SNpcHookPart>? _Hook_Arm_L;

	internal static int __PropertyOffset_Hook_Arm_L_Socket;

	internal static int __PropertyOffset_Hook_Fore;

	private TArray<SNpcHookPart>? _Hook_Fore;

	internal static int __PropertyOffset_Hook_Fore_Socket;

	internal static int __PropertyOffset_Hook_Fore_L;

	private TArray<SNpcHookPart>? _Hook_Fore_L;

	internal static int __PropertyOffset_Hook_Fore_L_Socket;

	internal static int __PropertyOffset_Hook_Leg_L;

	private TArray<SNpcHookPart>? _Hook_Leg_L;

	internal static int __PropertyOffset_Hook_Leg_L_Socket;

	internal static int __PropertyOffset_Hook_Calf;

	private TArray<SNpcHookPart>? _Hook_Calf;

	internal static int __PropertyOffset_Hook_Calf_Socket;

	internal static int __PropertyOffset_Hook_Calf_L;

	private TArray<SNpcHookPart>? _Hook_Calf_L;

	internal static int __PropertyOffset_Hook_Calf_L_Socket;

	internal static int __PropertyOffset_Skel_Face_Skin_Color;

	internal static int __PropertyOffset_Skel_Face_SkinSubsurface_Color;

	internal static int __PropertyOffset_bOverrideSkin;

	internal static int __PropertyOffset_SkinColor;

	internal static int __PropertyOffset_SkinSubsurfaceColor;

	internal static int __PropertyOffset_MorphTarget;

	private FMorphTargetPreviewItem? _MorphTarget;

	private static nint __IsSeq_NativeFunctionPtr;

	private static nint __SetOLReference_NativeFunctionPtr;

	private static nint __GetOutlineReference_NativeFunctionPtr;

	private static nint __FixNPCOutline_NativeFunctionPtr;

	private static nint __Set_Single_Override_NativeFunctionPtr;

	private static nint __Set_Override_NativeFunctionPtr;

	private static nint __GetAllPartMaterials_NativeFunctionPtr;

	private static nint __GetAllParts_NativeFunctionPtr;

	private static nint __HasSkelBody_NativeFunctionPtr;

	private static nint __HasSkelBodyDown_NativeFunctionPtr;

	private static nint __HasSkelBodyUp_NativeFunctionPtr;

	private static nint __HasSkelFace_NativeFunctionPtr;

	private static nint __HasSkelHair_NativeFunctionPtr;

	private static nint __HasSkelMain_NativeFunctionPtr;

	private static nint __IsEmpty_NativeFunctionPtr;

	private static nint __OnPreSave_NativeFunctionPtr;

	public unsafe USkeletalMesh? Skel_Hair
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Hair));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Hair), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FColor Skel_Hair_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Hair_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Hair_Color), value);
		}
	}

	public unsafe USkeletalMesh? Skel_Face
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Face));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Face), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMesh? Skel_BodyUp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FColor Skel_BodyUp_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp_Color), value);
		}
	}

	public unsafe USkeletalMesh? Skel_BodyDown
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FColor Skel_BodyDown_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown_Color), value);
		}
	}

	public unsafe USkeletalMesh? Skel_Body
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Body));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Body), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bDyeColor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bDyeColor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bDyeColor) = value;
		}
	}

	public unsafe FLinearColor SkinDyeColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinDyeColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinDyeColor), value);
		}
	}

	public unsafe TEnumAsByte<ENpcSetupType> NpcSetupType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ENpcSetupType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcSetupType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcSetupType), value);
		}
	}

	public unsafe USkeletalMesh? Skel_Main
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Main));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Main), (IUnrealUObject)(object)value);
		}
	}

	public TArray<SNpcHookPart> Hook_Arm
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Arm ?? (_Hook_Arm = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Arm, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Arm, value);
		}
	}

	public unsafe FName Hook_Arm_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Arm_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Arm_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Waist
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Waist ?? (_Hook_Waist = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Waist, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Waist, value);
		}
	}

	public unsafe FName Hook_Waist_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Waist_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Waist_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Back
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Back ?? (_Hook_Back = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Back, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Back, value);
		}
	}

	public unsafe FName Hook_Back_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Back_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Back_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Weapon
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Weapon ?? (_Hook_Weapon = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Weapon, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Weapon, value);
		}
	}

	public unsafe FName Hook_Weapon_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Weapon_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Weapon_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Leg
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Leg ?? (_Hook_Leg = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Leg, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Leg, value);
		}
	}

	public unsafe FName Hook_Leg_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Leg_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Leg_Socket), value);
		}
	}

	public unsafe FColor Body_Dyecolor01
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Body_Dyecolor01));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Body_Dyecolor01), value);
		}
	}

	public unsafe FColor Body_Dyecolor02
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Body_Dyecolor02));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Body_Dyecolor02), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Head
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Head ?? (_Hook_Head = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Head, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Head, value);
		}
	}

	public unsafe FName Hook_Head_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Head_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Head_Socket), value);
		}
	}

	public unsafe UMaterialInstance? Hair_Mat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Hair_Mat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Hair_Mat), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? Skel_BodyUp_Mat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp_Mat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp_Mat), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? Skel_BodyDown_Mat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown_Mat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown_Mat), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstance? Skel_Body_Mat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Body_Mat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Body_Mat), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UMaterialInstance> Skel_Body_Mat_Extra
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Skel_Body_Mat_Extra ?? (_Skel_Body_Mat_Extra = new TArray<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Body_Mat_Extra, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstance>(Skel_Body_Mat_Extra, value);
		}
	}

	public TArray<UMaterialInstance> Hair_Mat_Extra
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hair_Mat_Extra ?? (_Hair_Mat_Extra = new TArray<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_Hair_Mat_Extra, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstance>(Hair_Mat_Extra, value);
		}
	}

	public unsafe UMaterialInstance? Face_Mat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Face_Mat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Face_Mat), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UMaterialInstance> Face_Mat_Extra
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Face_Mat_Extra ?? (_Face_Mat_Extra = new TArray<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_Face_Mat_Extra, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstance>(Face_Mat_Extra, value);
		}
	}

	public TArray<UMaterialInstance> Skel_BodyUp_Mat_Extra
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Skel_BodyUp_Mat_Extra ?? (_Skel_BodyUp_Mat_Extra = new TArray<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyUp_Mat_Extra, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstance>(Skel_BodyUp_Mat_Extra, value);
		}
	}

	public TArray<UMaterialInstance> Skel_BodyDown_Mat_Extra
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Skel_BodyDown_Mat_Extra ?? (_Skel_BodyDown_Mat_Extra = new TArray<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_BodyDown_Mat_Extra, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstance>(Skel_BodyDown_Mat_Extra, value);
		}
	}

	public TArray<UMaterialInterface> ReferencedOulineMaterials
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ReferencedOulineMaterials ?? (_ReferencedOulineMaterials = new TArray<UMaterialInterface>(((UnrealObject)this).NativePtr + __PropertyOffset_ReferencedOulineMaterials, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInterface>(ReferencedOulineMaterials, value);
		}
	}

	public TArray<SNpcChildPart> ChildParts
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ChildParts ?? (_ChildParts = new TArray<SNpcChildPart>(((UnrealObject)this).NativePtr + __PropertyOffset_ChildParts, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcChildPart>(ChildParts, value);
		}
	}

	public TArray<FName> HideParentBoneNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HideParentBoneNames ?? (_HideParentBoneNames = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_HideParentBoneNames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(HideParentBoneNames, value);
		}
	}

	public TArray<SNpcHookPart> Hook_Arm_L
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Arm_L ?? (_Hook_Arm_L = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Arm_L, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Arm_L, value);
		}
	}

	public unsafe FName Hook_Arm_L_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Arm_L_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Arm_L_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Fore
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Fore ?? (_Hook_Fore = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Fore, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Fore, value);
		}
	}

	public unsafe FName Hook_Fore_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Fore_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Fore_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Fore_L
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Fore_L ?? (_Hook_Fore_L = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Fore_L, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Fore_L, value);
		}
	}

	public unsafe FName Hook_Fore_L_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Fore_L_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Fore_L_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Leg_L
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Leg_L ?? (_Hook_Leg_L = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Leg_L, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Leg_L, value);
		}
	}

	public unsafe FName Hook_Leg_L_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Leg_L_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Leg_L_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Calf
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Calf ?? (_Hook_Calf = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Calf, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Calf, value);
		}
	}

	public unsafe FName Hook_Calf_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Calf_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Calf_Socket), value);
		}
	}

	public TArray<SNpcHookPart> Hook_Calf_L
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Hook_Calf_L ?? (_Hook_Calf_L = new TArray<SNpcHookPart>(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Calf_L, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SNpcHookPart>(Hook_Calf_L, value);
		}
	}

	public unsafe FName Hook_Calf_L_Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Calf_L_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hook_Calf_L_Socket), value);
		}
	}

	public unsafe FColor Skel_Face_Skin_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Face_Skin_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Face_Skin_Color), value);
		}
	}

	public unsafe FColor Skel_Face_SkinSubsurface_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Face_SkinSubsurface_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Skel_Face_SkinSubsurface_Color), value);
		}
	}

	public unsafe bool bOverrideSkin
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOverrideSkin);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOverrideSkin) = value;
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

	public unsafe FLinearColor SkinSubsurfaceColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinSubsurfaceColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkinSubsurfaceColor), value);
		}
	}

	public FMorphTargetPreviewItem MorphTarget
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FMorphTargetPreviewItem obj = _MorphTarget;
			if (obj == null)
			{
				FMorphTargetPreviewItem val = new FMorphTargetPreviewItem(((UnrealObject)this).NativePtr + __PropertyOffset_MorphTarget, (UnrealObject)(object)this);
				FMorphTargetPreviewItem val2 = val;
				_MorphTarget = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FMorphTargetPreviewItem.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MorphTarget, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/Npc/PD_NpcSetupData.PD_NpcSetupData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PD_NpcSetupData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PD_NpcSetupData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void IsSeq(ref bool bSeq)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsSeq_FunctionParams* ptr = (__IsSeq_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsSeq_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bSeq = bSeq;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsSeq_NativeFunctionPtr, (void*)ptr);
		bSeq = ptr->bSeq;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetOLReference()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetOLReference_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetOutlineReference(bool bSeq, USkeletalMesh? Skel, UMaterialInterface? mat, ref TArray<UMaterialInterface>? mat_extra, ref TArray<UMaterialInterface>? OutOLMat)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		__GetOutlineReference_FunctionParams* ptr = (__GetOutlineReference_FunctionParams*)(((long)stackalloc byte[575] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetOutlineReference_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bSeq = bSeq;
		ptr->Skel = ((Skel != null) ? ((UnrealObject)Skel).NativePtr : IntPtr.Zero);
		ptr->mat = ((mat != null) ? ((UnrealObject)mat).NativePtr : IntPtr.Zero);
		TArray<UMaterialInterface>? obj = mat_extra;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UMaterialInterface>(obj, (nint)(&ptr->mat_extra));
		}
		TArray<UMaterialInterface>? obj2 = OutOLMat;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<UMaterialInterface>(obj2, (nint)(&ptr->OutOLMat));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetOutlineReference_NativeFunctionPtr, (void*)ptr);
		TArray<UMaterialInterface>? obj3 = mat_extra;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->mat_extra));
		}
		TArray<UMaterialInterface>? obj4 = OutOLMat;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->OutOLMat));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetOutlineReference_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void FixNPCOutline()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __FixNPCOutline_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Single_Override(ref USkeletalMesh? skel_mesh, ref UMaterialInstance? mat, ref TArray<UMaterialInstance>? mat_extra)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		__Set_Single_Override_FunctionParams* ptr = (__Set_Single_Override_FunctionParams*)(((long)stackalloc byte[719] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Single_Override_NativeFunctionPtr), (void*)ptr, 1);
		USkeletalMesh? obj = skel_mesh;
		ptr->skel_mesh = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UMaterialInstance? obj2 = mat;
		ptr->mat = ((obj2 != null) ? ((UnrealObject)obj2).NativePtr : IntPtr.Zero);
		TArray<UMaterialInstance>? obj3 = mat_extra;
		if (obj3 != null)
		{
			TArrayExtensions.MoveTo<UMaterialInstance>(obj3, (nint)(&ptr->mat_extra));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Single_Override_NativeFunctionPtr, (void*)ptr);
		skel_mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMesh>(ptr->skel_mesh);
		mat = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstance>(ptr->mat);
		TArray<UMaterialInstance>? obj4 = mat_extra;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->mat_extra));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Single_Override_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Override()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Override_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAllPartMaterials(ref TArray<UMaterialInstance>? Results)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__GetAllPartMaterials_FunctionParams* ptr = (__GetAllPartMaterials_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAllPartMaterials_NativeFunctionPtr), (void*)ptr, 1);
		TArray<UMaterialInstance>? obj = Results;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UMaterialInstance>(obj, (nint)(&ptr->Results));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAllPartMaterials_NativeFunctionPtr, (void*)ptr);
		TArray<UMaterialInstance>? obj2 = Results;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->Results));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAllPartMaterials_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAllParts(ref TArray<USkeletalMesh>? OutParts)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__GetAllParts_FunctionParams* ptr = (__GetAllParts_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAllParts_NativeFunctionPtr), (void*)ptr, 1);
		TArray<USkeletalMesh>? obj = OutParts;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<USkeletalMesh>(obj, (nint)(&ptr->OutParts));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAllParts_NativeFunctionPtr, (void*)ptr);
		TArray<USkeletalMesh>? obj2 = OutParts;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->OutParts));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAllParts_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSkelBody(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSkelBody_FunctionParams* ptr = (__HasSkelBody_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSkelBody_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSkelBody_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSkelBodyDown(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSkelBodyDown_FunctionParams* ptr = (__HasSkelBodyDown_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSkelBodyDown_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSkelBodyDown_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSkelBodyUp(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSkelBodyUp_FunctionParams* ptr = (__HasSkelBodyUp_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSkelBodyUp_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSkelBodyUp_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSkelFace(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSkelFace_FunctionParams* ptr = (__HasSkelFace_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSkelFace_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSkelFace_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSkelHair(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSkelHair_FunctionParams* ptr = (__HasSkelHair_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSkelHair_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSkelHair_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSkelMain(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSkelMain_FunctionParams* ptr = (__HasSkelMain_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSkelMain_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSkelMain_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void IsEmpty(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsEmpty_FunctionParams* ptr = (__IsEmpty_FunctionParams*)(((long)stackalloc byte[28] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsEmpty_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsEmpty_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe override void OnPreSave()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnPreSave_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void OnPreSave_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnPreSave_NativeFunctionPtr, (void*)null);
	}

	protected PD_NpcSetupData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
