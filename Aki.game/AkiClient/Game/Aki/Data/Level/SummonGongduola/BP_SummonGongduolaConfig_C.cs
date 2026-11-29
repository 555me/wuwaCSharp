using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.SummonGongduola;

[UnrealObjectPath("/Game/Aki/Data/Level/SummonGongduola/BP_SummonGongduolaConfig.BP_SummonGongduolaConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SummonGongduolaConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/SummonGongduola/BP_SummonGongduolaConfig.BP_SummonGongduolaConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FadeInTime;

	internal static int __PropertyOffset_StayTime;

	internal static int __PropertyOffset_FadeOutTime;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_OffsetZ;

	internal static int __PropertyOffset_BanInput;

	internal static int __PropertyOffset_ResummonDistance;

	internal static int __PropertyOffset_LockCamera;

	public unsafe float FadeInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInTime) = value;
		}
	}

	public unsafe float StayTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StayTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StayTime) = value;
		}
	}

	public unsafe float FadeOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutTime) = value;
		}
	}

	public unsafe int Priority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe float OffsetZ
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetZ);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetZ) = value;
		}
	}

	public unsafe bool BanInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BanInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BanInput) = value;
		}
	}

	public unsafe int ResummonDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResummonDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResummonDistance) = value;
		}
	}

	public unsafe bool LockCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockCamera) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/SummonGongduola/BP_SummonGongduolaConfig.BP_SummonGongduolaConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SummonGongduolaConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SummonGongduolaConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SummonGongduolaConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
