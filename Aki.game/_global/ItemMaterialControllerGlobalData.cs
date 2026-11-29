using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialControllerGlobalData.ItemMaterialControllerGlobalData_C")]
public class ItemMaterialControllerGlobalData : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialControllerGlobalData.ItemMaterialControllerGlobalData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_StartTime;

	private static int __PropertyOffset_LoopTime;

	private static int __PropertyOffset_EndTime;

	private static int __PropertyOffset_EnableBaseColorScale;

	private static int __PropertyOffset_BaseColorScale;

	private FKuroCurveFloat? _BaseColorScale;

	private static int __PropertyOffset_EnableAddEmissionColor;

	private static int __PropertyOffset_AddEmissionColor;

	private FKuroCurveLinearColor? _AddEmissionColor;

	private static int __PropertyOffset_EnableRimLight;

	private static int __PropertyOffset_AddRimLightColor;

	private FKuroCurveLinearColor? _AddRimLightColor;

	private static int __PropertyOffset_RimWidth;

	private FKuroCurveFloat? _RimWidth;

	private static int __PropertyOffset_RimPower;

	private FKuroCurveFloat? _RimPower;

	private static int __PropertyOffset_RimMix;

	private FKuroCurveFloat? _RimMix;

	private static int __PropertyOffset_EnableScanningOutline;

	private static int __PropertyOffset_ScanningOutlineColor;

	private FKuroCurveLinearColor? _ScanningOutlineColor;

	private static int __PropertyOffset_ScanningOutlineWidth;

	private FKuroCurveFloat? _ScanningOutlineWidth;

	private static int __PropertyOffset_ScanningOutlineTexScaleOffset;

	private FKuroCurveLinearColor? _ScanningOutlineTexScaleOffset;

	private static int __PropertyOffset_ScanningBrokenTexScaleOffset;

	private FKuroCurveLinearColor? _ScanningBrokenTexScaleOffset;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float StartTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LoopTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EndTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableBaseColorScale
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBaseColorScale);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBaseColorScale) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat BaseColorScale
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _BaseColorScale;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_BaseColorScale, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_BaseColorScale = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BaseColorScale, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableAddEmissionColor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableAddEmissionColor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableAddEmissionColor) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor AddEmissionColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _AddEmissionColor;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_AddEmissionColor, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_AddEmissionColor = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AddEmissionColor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableRimLight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableRimLight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableRimLight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor AddRimLightColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _AddRimLightColor;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_AddRimLightColor, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_AddRimLightColor = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AddRimLightColor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat RimWidth
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _RimWidth;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_RimWidth, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_RimWidth = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimWidth, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat RimPower
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _RimPower;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_RimPower, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_RimPower = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimPower, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat RimMix
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _RimMix;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_RimMix, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_RimMix = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimMix, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableScanningOutline
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableScanningOutline);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableScanningOutline) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor ScanningOutlineColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _ScanningOutlineColor;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineColor, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_ScanningOutlineColor = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineColor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat ScanningOutlineWidth
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _ScanningOutlineWidth;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineWidth, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_ScanningOutlineWidth = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineWidth, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor ScanningOutlineTexScaleOffset
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _ScanningOutlineTexScaleOffset;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineTexScaleOffset, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_ScanningOutlineTexScaleOffset = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineTexScaleOffset, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor ScanningBrokenTexScaleOffset
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _ScanningBrokenTexScaleOffset;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_ScanningBrokenTexScaleOffset, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_ScanningBrokenTexScaleOffset = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScanningBrokenTexScaleOffset, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialControllerGlobalData.ItemMaterialControllerGlobalData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ItemMaterialControllerGlobalData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ItemMaterialControllerGlobalData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected ItemMaterialControllerGlobalData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
