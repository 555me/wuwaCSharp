using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.RhythmGame;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/RhythmGame/BP_RhythmGameConfig.BP_RhythmGameConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RhythmGameConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/RhythmGame/BP_RhythmGameConfig.BP_RhythmGameConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Config;

	private FKuroRhythmGameConfig? _Config;

	internal static int __PropertyOffset_SpeedLevelConfig;

	private TArray<RhythmGameSpeedLevelConfig>? _SpeedLevelConfig;

	internal static int __PropertyOffset_StartCameraConfig;

	internal static int __PropertyOffset_EndCameraConfig;

	internal static int __PropertyOffset_FreeFlyCameraConfig;

	private RhythmGameFreeFlyCameraConfig? _FreeFlyCameraConfig;

	public FKuroRhythmGameConfig Config
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroRhythmGameConfig obj = _Config;
			if (obj == null)
			{
				FKuroRhythmGameConfig val = new FKuroRhythmGameConfig(((UnrealObject)this).NativePtr + __PropertyOffset_Config, (UnrealObject)(object)this);
				FKuroRhythmGameConfig val2 = val;
				_Config = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Config, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<RhythmGameSpeedLevelConfig> SpeedLevelConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SpeedLevelConfig ?? (_SpeedLevelConfig = new TArray<RhythmGameSpeedLevelConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedLevelConfig, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<RhythmGameSpeedLevelConfig>(SpeedLevelConfig, value);
		}
	}

	public unsafe RhythmGamePerformanceCameraConfig StartCameraConfig
	{
		get
		{
			return Unsafe.Read<RhythmGamePerformanceCameraConfig>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartCameraConfig));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartCameraConfig), value);
		}
	}

	public unsafe RhythmGamePerformanceCameraConfig EndCameraConfig
	{
		get
		{
			return Unsafe.Read<RhythmGamePerformanceCameraConfig>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndCameraConfig));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndCameraConfig), value);
		}
	}

	public RhythmGameFreeFlyCameraConfig FreeFlyCameraConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FreeFlyCameraConfig ?? (_FreeFlyCameraConfig = new RhythmGameFreeFlyCameraConfig(((UnrealObject)this).NativePtr + __PropertyOffset_FreeFlyCameraConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(RhythmGameFreeFlyCameraConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FreeFlyCameraConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/RhythmGame/BP_RhythmGameConfig.BP_RhythmGameConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RhythmGameConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RhythmGameConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_RhythmGameConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
