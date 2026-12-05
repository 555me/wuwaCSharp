using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeEffectDataAsset")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class URopeEffectDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.RopeEffectDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NumRopes;

	internal static int __PropertyOffset_SliceStartAlpha;

	internal static int __PropertyOffset_SliceEndAlpha;

	internal static int __PropertyOffset_SliceThickness;

	internal static int __PropertyOffset_PointsPerRope;

	internal static int __PropertyOffset_RadiusPadding;

	internal static int __PropertyOffset_MinPointsPerSlice;

	internal static int __PropertyOffset_PreferredLODIndex;

	internal static int __PropertyOffset_bClosedLoop;

	internal static int __PropertyOffset_SplineVisualizationWidth;

	internal static int __PropertyOffset_SplineColor;

	internal static int __PropertyOffset_bEnableDynamicRopeTick;

	internal static int __PropertyOffset_DynamicRopeUpdateRate;

	internal static int __PropertyOffset_PositionChangeThreshold;

	public unsafe int NumRopes
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumRopes);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumRopes) = value;
		}
	}

	public unsafe float SliceStartAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SliceStartAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SliceStartAlpha) = value;
		}
	}

	public unsafe float SliceEndAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SliceEndAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SliceEndAlpha) = value;
		}
	}

	public unsafe float SliceThickness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SliceThickness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SliceThickness) = value;
		}
	}

	public unsafe int PointsPerRope
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PointsPerRope);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PointsPerRope) = value;
		}
	}

	public unsafe float RadiusPadding
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RadiusPadding);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RadiusPadding) = value;
		}
	}

	public unsafe int MinPointsPerSlice
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinPointsPerSlice);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinPointsPerSlice) = value;
		}
	}

	public unsafe int PreferredLODIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PreferredLODIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PreferredLODIndex) = value;
		}
	}

	public unsafe bool bClosedLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClosedLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClosedLoop) = value;
		}
	}

	public unsafe float SplineVisualizationWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SplineVisualizationWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SplineVisualizationWidth) = value;
		}
	}

	public unsafe FLinearColor SplineColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_SplineColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_SplineColor) = value;
		}
	}

	public unsafe bool bEnableDynamicRopeTick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableDynamicRopeTick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableDynamicRopeTick) = value;
		}
	}

	public unsafe int DynamicRopeUpdateRate
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DynamicRopeUpdateRate);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DynamicRopeUpdateRate) = value;
		}
	}

	public unsafe float PositionChangeThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PositionChangeThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PositionChangeThreshold) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URopeEffectDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URopeEffectDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static URopeEffectDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeEffectDataAsset");
	}

	protected URopeEffectDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
