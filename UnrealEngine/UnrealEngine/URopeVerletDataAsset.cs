using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeVerletDataAsset")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class URopeVerletDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.RopeVerletDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SegmentCount;

	internal static int __PropertyOffset_Gravity;

	internal static int __PropertyOffset_MaxTimeStep;

	internal static int __PropertyOffset_Damping;

	internal static int __PropertyOffset_ConstraintIterations;

	internal static int __PropertyOffset_Stiffness;

	internal static int __PropertyOffset_bPinStart;

	internal static int __PropertyOffset_bPinEnd;

	internal static int __PropertyOffset_TensionPropagation;

	internal static int __PropertyOffset_TensionStrength;

	internal static int __PropertyOffset_VelocityAmplification;

	internal static int __PropertyOffset_QuickStabilizeThreshold;

	internal static int __PropertyOffset_QuickStabilizeDampingMultiplier;

	internal static int __PropertyOffset_FallbackForwardOffset;

	public unsafe int SegmentCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SegmentCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SegmentCount) = value;
		}
	}

	public unsafe FVector Gravity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Gravity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Gravity) = value;
		}
	}

	public unsafe float MaxTimeStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTimeStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTimeStep) = value;
		}
	}

	public unsafe float Damping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Damping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Damping) = value;
		}
	}

	public unsafe int ConstraintIterations
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ConstraintIterations);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ConstraintIterations) = value;
		}
	}

	public unsafe float Stiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Stiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Stiffness) = value;
		}
	}

	public unsafe bool bPinStart
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPinStart);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPinStart) = value;
		}
	}

	public unsafe bool bPinEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPinEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPinEnd) = value;
		}
	}

	public unsafe float TensionPropagation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TensionPropagation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TensionPropagation) = value;
		}
	}

	public unsafe float TensionStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TensionStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TensionStrength) = value;
		}
	}

	public unsafe float VelocityAmplification
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VelocityAmplification);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VelocityAmplification) = value;
		}
	}

	public unsafe float QuickStabilizeThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuickStabilizeThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuickStabilizeThreshold) = value;
		}
	}

	public unsafe float QuickStabilizeDampingMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuickStabilizeDampingMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuickStabilizeDampingMultiplier) = value;
		}
	}

	public unsafe float FallbackForwardOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallbackForwardOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallbackForwardOffset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URopeVerletDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URopeVerletDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static URopeVerletDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeVerletDataAsset");
	}

	protected URopeVerletDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
