using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.Statistics;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/Statistics/UEffectStatisticsEntryData.UEffectStatisticsEntryData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class UEffectStatisticsEntryData_C : UObject, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/Statistics/UEffectStatisticsEntryData.UEffectStatisticsEntryData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_ExistingTime;

	internal static int __PropertyOffset_DistanceToCamera;

	internal static int __PropertyOffset_Importance;

	internal static int __PropertyOffset_Author;

	internal static int __PropertyOffset_TickCount;

	internal static int __PropertyOffset_CheckType;

	internal static int __PropertyOffset_FactoryType;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_IsPlaying;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe float ExistingTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExistingTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExistingTime) = value;
		}
	}

	public unsafe float DistanceToCamera
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceToCamera);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceToCamera) = value;
		}
	}

	public unsafe int Importance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Importance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Importance) = value;
		}
	}

	public unsafe string Author
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Author));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Author), value);
		}
	}

	public unsafe int TickCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickCount) = value;
		}
	}

	public unsafe int CheckType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckType) = value;
		}
	}

	public unsafe int FactoryType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FactoryType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FactoryType) = value;
		}
	}

	public unsafe FVector Position
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position), value);
		}
	}

	public unsafe bool IsPlaying
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPlaying);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPlaying) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Effect/Statistics/UEffectStatisticsEntryData.UEffectStatisticsEntryData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public UEffectStatisticsEntryData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public UEffectStatisticsEntryData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected UEffectStatisticsEntryData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
