using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialControllerActorData.ItemMaterialControllerActorData_C")]
public class ItemMaterialControllerActorData : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialControllerActorData.ItemMaterialControllerActorData_C";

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

	private static int __PropertyOffset_EnableEmissionChange;

	private static int __PropertyOffset_EmissionLightColorChangeProgress;

	private FKuroCurveFloat? _EmissionLightColorChangeProgress;

	private static int __PropertyOffset_EmissionLightColorChangeStrength;

	private FKuroCurveFloat? _EmissionLightColorChangeStrength;

	private static int __PropertyOffset_EmissionLightColorChangeColor;

	private FKuroCurveLinearColor? _EmissionLightColorChangeColor;

	private static int __PropertyOffset_EnableRimLight;

	private static int __PropertyOffset_RimLightColor;

	private FKuroCurveLinearColor? _RimLightColor;

	private static int __PropertyOffset_RimPower;

	private FKuroCurveFloat? _RimPower;

	private static int __PropertyOffset_EnableDissolve;

	private static int __PropertyOffset_DissolveProgress;

	private FKuroCurveFloat? _DissolveProgress;

	private static int __PropertyOffset_DissolveAdjustment;

	private FKuroCurveFloat? _DissolveAdjustment;

	private static int __PropertyOffset_DissolveEdageWidth;

	private FKuroCurveFloat? _DissolveEdageWidth;

	private static int __PropertyOffset_DissolveEdageColor;

	private FKuroCurveLinearColor? _DissolveEdageColor;

	private static int __PropertyOffset_DissolveEdageStrength;

	private FKuroCurveFloat? _DissolveEdageStrength;

	private static int __PropertyOffset_DissolveTexSpeed;

	private FKuroCurveLinearColor? _DissolveTexSpeed;

	private static int __PropertyOffset_DissolveUv;

	private static int __PropertyOffset_DissolveTexScaleOffset;

	private FKuroCurveLinearColor? _DissolveTexScaleOffset;

	private static int __PropertyOffset_EnableScanning;

	private static int __PropertyOffset_ScanningOutlineMixNoiseStrength;

	private FKuroCurveFloat? _ScanningOutlineMixNoiseStrength;

	private static int __PropertyOffset_ScanningOutlineStrength;

	private FKuroCurveFloat? _ScanningOutlineStrength;

	private static int __PropertyOffset_ScanningOutlineTexScaleOffset;

	private FKuroCurveLinearColor? _ScanningOutlineTexScaleOffset;

	private static int __PropertyOffset_ScanningOutlineColor;

	private FKuroCurveLinearColor? _ScanningOutlineColor;

	private static int __PropertyOffset_VertexAnimTimeDebug;

	private FKuroCurveFloat? _VertexAnimTimeDebug;

	private static int __PropertyOffset_VertexAnimFrame;

	private FKuroCurveFloat? _VertexAnimFrame;

	private static int __PropertyOffset_PivotPainterTransform;

	private FKuroCurveLinearColor? _PivotPainterTransform;

	private static int __PropertyOffset_FloatingThreshold;

	private FKuroCurveFloat? _FloatingThreshold;

	private static int __PropertyOffset_EnablePivotPainterWorldPositionOffset;

	private static int __PropertyOffset_EnableWorldPositionOffset;

	private static int __PropertyOffset_DisableFoliageEffect;

	private static int __PropertyOffset_EnableFoliageEffect;

	private static int __PropertyOffset_RimLightColorSpecil;

	private FKuroCurveLinearColor? _RimLightColorSpecil;

	private static int __PropertyOffset_UseRimlightColorSpecil;

	private static int __PropertyOffset_RimlightColorStrength;

	private FKuroCurveFloat? _RimlightColorStrength;

	private static int __PropertyOffset_UseEmissionTex;

	private static int __PropertyOffset_EmissionTexStrength;

	private FKuroCurveFloat? _EmissionTexStrength;

	private static int __PropertyOffset_WorldPositionOffsetNormal;

	private FKuroCurveFloat? _WorldPositionOffsetNormal;

	private static int __PropertyOffset_WorldPositionOffsetOffset;

	private FKuroCurveLinearColor? _WorldPositionOffsetOffset;

	private static int __PropertyOffset_SimpleUspeed;

	private FKuroCurveFloat? _SimpleUspeed;

	private static int __PropertyOffset_SimpleVspeed;

	private FKuroCurveFloat? _SimpleVspeed;

	private static int __PropertyOffset_SimpleUseFlow;

	private FKuroCurveFloat? _SimpleUseFlow;

	private static int __PropertyOffset_EnableQuanXiPinTu;

	private static int __PropertyOffset_TransparencyQuanXiPinTu;

	private FKuroCurveFloat? _TransparencyQuanXiPinTu;

	private static int __PropertyOffset_TransparentColorQuanXiPinTu;

	private FKuroCurveLinearColor? _TransparentColorQuanXiPinTu;

	private static int __PropertyOffset_OpaqueColorQuanXiPinTu;

	private FKuroCurveLinearColor? _OpaqueColorQuanXiPinTu;

	private static int __PropertyOffset_EnableQuanXiFengSuo;

	private static int __PropertyOffset_TransparencyQuanXiFengSuo;

	private FKuroCurveFloat? _TransparencyQuanXiFengSuo;

	private static int __PropertyOffset_TransparentColorQuanXiFengSuo;

	private FKuroCurveLinearColor? _TransparentColorQuanXiFengSuo;

	private static int __PropertyOffset_CustomScalarParMap;

	private TMap<FName, FKuroCurveFloat>? _CustomScalarParMap;

	private static int __PropertyOffset_CustomColorParMap;

	private TMap<FName, FKuroCurveLinearColor>? _CustomColorParMap;

	private static int __PropertyOffset_CustomTexParMap;

	private TMap<FName, UTexture>? _CustomTexParMap;

	private static int __PropertyOffset_RevertCustomTexParOnDestroy;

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
	public unsafe bool EnableEmissionChange
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableEmissionChange);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableEmissionChange) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat EmissionLightColorChangeProgress
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _EmissionLightColorChangeProgress;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionLightColorChangeProgress, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_EmissionLightColorChangeProgress = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EmissionLightColorChangeProgress, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat EmissionLightColorChangeStrength
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _EmissionLightColorChangeStrength;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionLightColorChangeStrength, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_EmissionLightColorChangeStrength = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EmissionLightColorChangeStrength, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor EmissionLightColorChangeColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _EmissionLightColorChangeColor;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionLightColorChangeColor, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_EmissionLightColorChangeColor = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EmissionLightColorChangeColor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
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
	public FKuroCurveLinearColor RimLightColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _RimLightColor;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_RimLightColor, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_RimLightColor = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimLightColor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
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
	public unsafe bool EnableDissolve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDissolve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDissolve) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat DissolveProgress
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _DissolveProgress;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveProgress, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_DissolveProgress = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveProgress, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat DissolveAdjustment
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _DissolveAdjustment;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveAdjustment, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_DissolveAdjustment = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveAdjustment, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat DissolveEdageWidth
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _DissolveEdageWidth;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveEdageWidth, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_DissolveEdageWidth = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveEdageWidth, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor DissolveEdageColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _DissolveEdageColor;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveEdageColor, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_DissolveEdageColor = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveEdageColor, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat DissolveEdageStrength
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _DissolveEdageStrength;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveEdageStrength, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_DissolveEdageStrength = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveEdageStrength, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor DissolveTexSpeed
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _DissolveTexSpeed;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveTexSpeed, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_DissolveTexSpeed = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveTexSpeed, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECharacterControllerUVSwitch DissolveUv
	{
		get
		{
			return (ECharacterControllerUVSwitch)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveUv));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveUv) = (sbyte)(int)value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor DissolveTexScaleOffset
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _DissolveTexScaleOffset;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveTexScaleOffset, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_DissolveTexScaleOffset = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DissolveTexScaleOffset, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableScanning
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableScanning);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableScanning) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat ScanningOutlineMixNoiseStrength
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _ScanningOutlineMixNoiseStrength;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineMixNoiseStrength, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_ScanningOutlineMixNoiseStrength = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineMixNoiseStrength, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat ScanningOutlineStrength
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _ScanningOutlineStrength;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineStrength, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_ScanningOutlineStrength = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ScanningOutlineStrength, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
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
	public FKuroCurveFloat VertexAnimTimeDebug
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _VertexAnimTimeDebug;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_VertexAnimTimeDebug, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_VertexAnimTimeDebug = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_VertexAnimTimeDebug, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat VertexAnimFrame
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _VertexAnimFrame;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_VertexAnimFrame, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_VertexAnimFrame = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_VertexAnimFrame, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor PivotPainterTransform
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _PivotPainterTransform;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_PivotPainterTransform, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_PivotPainterTransform = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_PivotPainterTransform, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat FloatingThreshold
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _FloatingThreshold;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_FloatingThreshold, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_FloatingThreshold = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FloatingThreshold, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnablePivotPainterWorldPositionOffset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePivotPainterWorldPositionOffset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePivotPainterWorldPositionOffset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableWorldPositionOffset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableWorldPositionOffset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableWorldPositionOffset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisableFoliageEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableFoliageEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableFoliageEffect) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableFoliageEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableFoliageEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableFoliageEffect) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor RimLightColorSpecil
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _RimLightColorSpecil;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_RimLightColorSpecil, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_RimLightColorSpecil = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimLightColorSpecil, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseRimlightColorSpecil
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseRimlightColorSpecil);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseRimlightColorSpecil) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat RimlightColorStrength
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _RimlightColorStrength;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_RimlightColorStrength, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_RimlightColorStrength = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RimlightColorStrength, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseEmissionTex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseEmissionTex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseEmissionTex) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat EmissionTexStrength
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _EmissionTexStrength;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_EmissionTexStrength, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_EmissionTexStrength = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EmissionTexStrength, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat WorldPositionOffsetNormal
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _WorldPositionOffsetNormal;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_WorldPositionOffsetNormal, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_WorldPositionOffsetNormal = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_WorldPositionOffsetNormal, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor WorldPositionOffsetOffset
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _WorldPositionOffsetOffset;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_WorldPositionOffsetOffset, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_WorldPositionOffsetOffset = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_WorldPositionOffsetOffset, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat SimpleUspeed
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _SimpleUspeed;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleUspeed, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_SimpleUspeed = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SimpleUspeed, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat SimpleVspeed
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _SimpleVspeed;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleVspeed, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_SimpleVspeed = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SimpleVspeed, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat SimpleUseFlow
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _SimpleUseFlow;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleUseFlow, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_SimpleUseFlow = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SimpleUseFlow, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableQuanXiPinTu
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableQuanXiPinTu);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableQuanXiPinTu) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat TransparencyQuanXiPinTu
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _TransparencyQuanXiPinTu;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_TransparencyQuanXiPinTu, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_TransparencyQuanXiPinTu = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TransparencyQuanXiPinTu, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor TransparentColorQuanXiPinTu
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _TransparentColorQuanXiPinTu;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_TransparentColorQuanXiPinTu, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_TransparentColorQuanXiPinTu = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TransparentColorQuanXiPinTu, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor OpaqueColorQuanXiPinTu
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _OpaqueColorQuanXiPinTu;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_OpaqueColorQuanXiPinTu, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_OpaqueColorQuanXiPinTu = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OpaqueColorQuanXiPinTu, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableQuanXiFengSuo
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableQuanXiFengSuo);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableQuanXiFengSuo) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat TransparencyQuanXiFengSuo
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _TransparencyQuanXiFengSuo;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_TransparencyQuanXiFengSuo, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_TransparencyQuanXiFengSuo = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TransparencyQuanXiFengSuo, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveLinearColor TransparentColorQuanXiFengSuo
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveLinearColor obj = _TransparentColorQuanXiFengSuo;
			if (obj == null)
			{
				FKuroCurveLinearColor val = new FKuroCurveLinearColor(((UnrealObject)this).NativePtr + __PropertyOffset_TransparentColorQuanXiFengSuo, (UnrealObject)(object)this);
				FKuroCurveLinearColor val2 = val;
				_TransparentColorQuanXiFengSuo = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveLinearColor.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TransparentColorQuanXiFengSuo, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FName, FKuroCurveFloat> CustomScalarParMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomScalarParMap ?? (_CustomScalarParMap = new TMap<FName, FKuroCurveFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomScalarParMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FName, FKuroCurveLinearColor> CustomColorParMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomColorParMap ?? (_CustomColorParMap = new TMap<FName, FKuroCurveLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomColorParMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FName, UTexture> CustomTexParMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomTexParMap ?? (_CustomTexParMap = new TMap<FName, UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomTexParMap, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RevertCustomTexParOnDestroy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RevertCustomTexParOnDestroy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RevertCustomTexParOnDestroy) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialControllerActorData.ItemMaterialControllerActorData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ItemMaterialControllerActorData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ItemMaterialControllerActorData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected ItemMaterialControllerActorData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
