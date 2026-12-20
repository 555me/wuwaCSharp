using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.DynamicCamera;

[UnrealObjectPath("/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraOffsetPrediction.BP_DynamicCameraOffsetPrediction_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DynamicCameraOffsetPrediction_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraOffsetPrediction.BP_DynamicCameraOffsetPrediction_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PredictionTimeSec;

	internal static int __PropertyOffset_PredictionResponseSec;

	internal static int __PropertyOffset_MotionWeightScale;

	internal static int __PropertyOffset_ThreatWeightScale;

	internal static int __PropertyOffset_PoiWeightScale;

	internal static int __PropertyOffset_RouteWeightScale;

	internal static int __PropertyOffset_FocusInfluence;

	internal static int __PropertyOffset_MotionConfirmSec;

	internal static int __PropertyOffset_RouteEndWeightScale;

	internal static int __PropertyOffset_VelocityWeightScale;

	internal static int __PropertyOffset_InputPredictionDistanceCm;

	internal static int __PropertyOffset_PredictionOffsetMaxForwardCm;

	internal static int __PropertyOffset_PredictionOffsetMaxRightCm;

	internal static int __PropertyOffset_PredictionOffsetMaxUpCm;

	internal static int __PropertyOffset_PredictionSearchRangeCm;

	internal static int __PropertyOffset_PoiTags;

	private FGameplayTagContainer? _PoiTags;

	public unsafe float PredictionTimeSec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionTimeSec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionTimeSec) = value;
		}
	}

	public unsafe float PredictionResponseSec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionResponseSec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionResponseSec) = value;
		}
	}

	public unsafe float MotionWeightScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionWeightScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionWeightScale) = value;
		}
	}

	public unsafe float ThreatWeightScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThreatWeightScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThreatWeightScale) = value;
		}
	}

	public unsafe float PoiWeightScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PoiWeightScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PoiWeightScale) = value;
		}
	}

	public unsafe float RouteWeightScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RouteWeightScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RouteWeightScale) = value;
		}
	}

	public unsafe float FocusInfluence
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocusInfluence);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FocusInfluence) = value;
		}
	}

	public unsafe float MotionConfirmSec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionConfirmSec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MotionConfirmSec) = value;
		}
	}

	public unsafe float RouteEndWeightScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RouteEndWeightScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RouteEndWeightScale) = value;
		}
	}

	public unsafe float VelocityWeightScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VelocityWeightScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VelocityWeightScale) = value;
		}
	}

	public unsafe float InputPredictionDistanceCm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputPredictionDistanceCm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputPredictionDistanceCm) = value;
		}
	}

	public unsafe float PredictionOffsetMaxForwardCm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionOffsetMaxForwardCm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionOffsetMaxForwardCm) = value;
		}
	}

	public unsafe float PredictionOffsetMaxRightCm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionOffsetMaxRightCm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionOffsetMaxRightCm) = value;
		}
	}

	public unsafe float PredictionOffsetMaxUpCm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionOffsetMaxUpCm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionOffsetMaxUpCm) = value;
		}
	}

	public unsafe float PredictionSearchRangeCm
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionSearchRangeCm);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PredictionSearchRangeCm) = value;
		}
	}

	public FGameplayTagContainer PoiTags
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _PoiTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_PoiTags, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_PoiTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_PoiTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraOffsetPrediction.BP_DynamicCameraOffsetPrediction_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DynamicCameraOffsetPrediction_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DynamicCameraOffsetPrediction_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DynamicCameraOffsetPrediction_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
