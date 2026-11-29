#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolPreset")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UKuroNiagaraFishSchoolPreset : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolPreset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FishSystem;

	internal static int __PropertyOffset_BoidsSettings;

	private FKuroNiagaraFishSettings? _BoidsSettings;

	internal static int __PropertyOffset_SimulationRate;

	internal static int __PropertyOffset_DistanceLOD;

	private FKuroNiagaraFishDistanceLODSettings? _DistanceLOD;

	internal static int __PropertyOffset_MaxTurnRate;

	internal static int __PropertyOffset_TransitionDuration;

	internal static int __PropertyOffset_FollowExtent;

	internal static int __PropertyOffset_OrbitSpeed;

	internal static int __PropertyOffset_OrbitCaptureStrength;

	internal static int __PropertyOffset_OrbitDirection;

	internal static int __PropertyOffset_OrbitTrackWidth;

	internal static int __PropertyOffset_OrbitTrackHeight;

	internal static int __PropertyOffset_OrbitOpenFadeDistance;

	internal static int __PropertyOffset_bIdleAvoidPlayer;

	internal static int __PropertyOffset_PlayerFleeRadius;

	internal static int __PropertyOffset_bReactToPlayerAttacks;

	internal static int __PropertyOffset_bEnableObstacleAvoidance;

	internal static int __PropertyOffset_bEnableWorldQueries;

	internal static int __PropertyOffset_WorldQueriesPerFrame;

	public unsafe UNiagaraSystem? FishSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_FishSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FishSystem), value);
		}
	}

	public FKuroNiagaraFishSettings BoidsSettings
	{
		get
		{
			FastCheckIsValid();
			return _BoidsSettings ?? (_BoidsSettings = new FKuroNiagaraFishSettings(NativePtr + __PropertyOffset_BoidsSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishSettings.StaticStruct(), NativePtr + __PropertyOffset_BoidsSettings, value.NativePtr);
		}
	}

	public unsafe float SimulationRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SimulationRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SimulationRate) = value;
		}
	}

	public FKuroNiagaraFishDistanceLODSettings DistanceLOD
	{
		get
		{
			FastCheckIsValid();
			return _DistanceLOD ?? (_DistanceLOD = new FKuroNiagaraFishDistanceLODSettings(NativePtr + __PropertyOffset_DistanceLOD, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroNiagaraFishDistanceLODSettings.StaticStruct(), NativePtr + __PropertyOffset_DistanceLOD, value.NativePtr);
		}
	}

	public unsafe float MaxTurnRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTurnRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTurnRate) = value;
		}
	}

	public unsafe float TransitionDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TransitionDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TransitionDuration) = value;
		}
	}

	public unsafe FVector FollowExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_FollowExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_FollowExtent) = value;
		}
	}

	public unsafe float OrbitSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitSpeed) = value;
		}
	}

	public unsafe float OrbitCaptureStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitCaptureStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitCaptureStrength) = value;
		}
	}

	public unsafe float OrbitDirection
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitDirection);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitDirection) = value;
		}
	}

	public unsafe float OrbitTrackWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitTrackWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitTrackWidth) = value;
		}
	}

	public unsafe float OrbitTrackHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitTrackHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitTrackHeight) = value;
		}
	}

	public unsafe float OrbitOpenFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrbitOpenFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrbitOpenFadeDistance) = value;
		}
	}

	public unsafe bool bIdleAvoidPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIdleAvoidPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIdleAvoidPlayer) = value;
		}
	}

	public unsafe float PlayerFleeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayerFleeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayerFleeRadius) = value;
		}
	}

	public unsafe bool bReactToPlayerAttacks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReactToPlayerAttacks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReactToPlayerAttacks) = value;
		}
	}

	public unsafe bool bEnableObstacleAvoidance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableObstacleAvoidance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableObstacleAvoidance) = value;
		}
	}

	public unsafe bool bEnableWorldQueries
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableWorldQueries);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableWorldQueries) = value;
		}
	}

	public unsafe int WorldQueriesPerFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WorldQueriesPerFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WorldQueriesPerFrame) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroNiagaraFishSchoolPreset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroNiagaraFishSchoolPreset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroNiagaraFishSchoolPreset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSchoolPreset");
	}

	protected UKuroNiagaraFishSchoolPreset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
