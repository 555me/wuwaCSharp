using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Vehicle;

[UnrealObjectPath("/Game/Aki/Data/Level/Vehicle/BP_WoodenOxenAndFlowingHorsesConfig.BP_WoodenOxenAndFlowingHorsesConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_WoodenOxenAndFlowingHorsesConfig_C : BP_VehicleConfig_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/Data/Level/Vehicle/BP_WoodenOxenAndFlowingHorsesConfig.BP_WoodenOxenAndFlowingHorsesConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ObstacleHalfLength;

	internal static int __PropertyOffset_ObstacleHalfWidth;

	internal static int __PropertyOffset_WaypointHalfLength;

	public unsafe float ObstacleHalfLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ObstacleHalfLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ObstacleHalfLength) = value;
		}
	}

	public unsafe float ObstacleHalfWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ObstacleHalfWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ObstacleHalfWidth) = value;
		}
	}

	public unsafe float WaypointHalfLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaypointHalfLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaypointHalfLength) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Vehicle/BP_WoodenOxenAndFlowingHorsesConfig.BP_WoodenOxenAndFlowingHorsesConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_WoodenOxenAndFlowingHorsesConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_WoodenOxenAndFlowingHorsesConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_WoodenOxenAndFlowingHorsesConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
