using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen.SplitScreenData;

[UnrealObjectPath("/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/SplitScreenData/BP_SplitScreenCharacterData.BP_SplitScreenCharacterData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SplitScreenCharacterData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/SplitScreenData/BP_SplitScreenCharacterData.BP_SplitScreenCharacterData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CharacterActorClass;

	internal static int __PropertyOffset_Cos_Pose_AnimSequence;

	internal static int __PropertyOffset_PointLight_Location;

	internal static int __PropertyOffset_PointLight_Color;

	internal static int __PropertyOffset_EyeLightSimulation_Color;

	internal static int __PropertyOffset_LightYaw;

	internal static int __PropertyOffset_FaceLightYaw;

	public unsafe TSubclassOf<AActor> CharacterActorClass
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<AActor>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActorClass));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterActorClass), value);
		}
	}

	public unsafe UAnimSequence? Cos_Pose_AnimSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cos_Pose_AnimSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cos_Pose_AnimSequence), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector PointLight_Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight_Location), value);
		}
	}

	public unsafe FLinearColor PointLight_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight_Color), value);
		}
	}

	public unsafe FLinearColor EyeLightSimulation_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EyeLightSimulation_Color), value);
		}
	}

	public unsafe float LightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LightYaw) = value;
		}
	}

	public unsafe float FaceLightYaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FaceLightYaw) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/SplitScreenData/BP_SplitScreenCharacterData.BP_SplitScreenCharacterData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SplitScreenCharacterData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SplitScreenCharacterData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SplitScreenCharacterData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
