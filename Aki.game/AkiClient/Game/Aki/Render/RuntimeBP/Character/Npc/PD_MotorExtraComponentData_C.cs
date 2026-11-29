using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Npc/PD_MotorExtraComponentData.PD_MotorExtraComponentData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PD_MotorExtraComponentData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/Npc/PD_MotorExtraComponentData.PD_MotorExtraComponentData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MotorMesh;

	internal static int __PropertyOffset_AO贴花插槽名;

	internal static int __PropertyOffset_AO贴花位置;

	internal static int __PropertyOffset_AO_Decal_Mat;

	internal static int __PropertyOffset_FX_DA;

	private TArray<PD_CharacterControllerData_C>? _FX_DA;

	internal static int __PropertyOffset_车灯插槽名;

	internal static int __PropertyOffset_车灯位置;

	internal static int __PropertyOffset_炫光插槽名;

	internal static int __PropertyOffset_炫光位置;

	public unsafe USkeletalMesh? MotorMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MotorMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MotorMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName AO贴花插槽名
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AO贴花插槽名));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AO贴花插槽名), value);
		}
	}

	public unsafe FTransform AO贴花位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AO贴花位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AO贴花位置), value);
		}
	}

	public unsafe UMaterialInstance? AO_Decal_Mat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AO_Decal_Mat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AO_Decal_Mat), (IUnrealUObject)(object)value);
		}
	}

	public TArray<PD_CharacterControllerData_C> FX_DA
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FX_DA ?? (_FX_DA = new TArray<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_FX_DA, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<PD_CharacterControllerData_C>(FX_DA, value);
		}
	}

	public unsafe FName 车灯插槽名
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_车灯插槽名));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_车灯插槽名), value);
		}
	}

	public unsafe FTransform 车灯位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_车灯位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_车灯位置), value);
		}
	}

	public unsafe FName 炫光插槽名
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_炫光插槽名));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_炫光插槽名), value);
		}
	}

	public unsafe FTransform 炫光位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_炫光位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_炫光位置), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/Npc/PD_MotorExtraComponentData.PD_MotorExtraComponentData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PD_MotorExtraComponentData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PD_MotorExtraComponentData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PD_MotorExtraComponentData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
