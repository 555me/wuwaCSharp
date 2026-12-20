#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIBatchGeometryRenderable")]
[UnrealStructLayout(2208, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2208)]
public abstract class UUIBatchGeometryRenderable : UUIBaseRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIBatchGeometryRenderable";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CustomScalarParameterTMap;

	private TMap<FName, float>? _CustomScalarParameterTMap;

	internal static int __PropertyOffset_CustomTextureParameterTMap;

	private TMap<FName, UTexture>? _CustomTextureParameterTMap;

	internal static int __PropertyOffset_CustomVectorParameterTMap;

	private TMap<FName, FLinearColor>? _CustomVectorParameterTMap;

	internal static int __PropertyOffset_CustomUIMaterial;

	internal static int __PropertyOffset_bIsSelfRender;

	internal static int __PropertyOffset_bIsGray;

	internal static int __PropertyOffset_bIsColorRevert;

	internal static int __PropertyOffset_bRaycastComplex;

	internal static int __PropertyOffset_uiMaterial;

	public TMap<FName, float> CustomScalarParameterTMap
	{
		get
		{
			FastCheckIsValid();
			return _CustomScalarParameterTMap ?? (_CustomScalarParameterTMap = new TMap<FName, float>(NativePtr + __PropertyOffset_CustomScalarParameterTMap, this));
		}
		set
		{
			CustomScalarParameterTMap.CopyAssign(value);
		}
	}

	public TMap<FName, UTexture> CustomTextureParameterTMap
	{
		get
		{
			FastCheckIsValid();
			return _CustomTextureParameterTMap ?? (_CustomTextureParameterTMap = new TMap<FName, UTexture>(NativePtr + __PropertyOffset_CustomTextureParameterTMap, this));
		}
		set
		{
			CustomTextureParameterTMap.CopyAssign(value);
		}
	}

	public TMap<FName, FLinearColor> CustomVectorParameterTMap
	{
		get
		{
			FastCheckIsValid();
			return _CustomVectorParameterTMap ?? (_CustomVectorParameterTMap = new TMap<FName, FLinearColor>(NativePtr + __PropertyOffset_CustomVectorParameterTMap, this));
		}
		set
		{
			CustomVectorParameterTMap.CopyAssign(value);
		}
	}

	public unsafe UMaterialInterface? CustomUIMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_CustomUIMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CustomUIMaterial), value);
		}
	}

	public unsafe bool bIsSelfRender
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSelfRender);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSelfRender) = value;
		}
	}

	public unsafe bool bIsGray
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsGray);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsGray) = value;
		}
	}

	public unsafe bool bIsColorRevert
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsColorRevert);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsColorRevert) = value;
		}
	}

	public unsafe bool bRaycastComplex
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRaycastComplex);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRaycastComplex) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? uiMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_uiMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_uiMaterial), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetRaycastComplex(bool newValue)
	{
		__SetRaycastComplex_Internal(NativePtr, newValue);
	}

	public void SetKuroRenderingMaterial(UMaterialInstanceDynamic? inMat)
	{
		__SetKuroRenderingMaterial_Internal(NativePtr, inMat?.NativePtr ?? IntPtr.Zero);
	}

	public void SetIsSelfRender(bool value)
	{
		__SetIsSelfRender_Internal(NativePtr, value);
	}

	public void SetIsGray(bool value)
	{
		__SetIsGray_Internal(NativePtr, value);
	}

	public void SetIsColorRevert(bool value)
	{
		__SetIsColorRevert_Internal(NativePtr, value);
	}

	public void SetCustomUIMaterial(UMaterialInterface? inMat)
	{
		__SetCustomUIMaterial_Internal(NativePtr, inMat?.NativePtr ?? IntPtr.Zero);
	}

	public void SetCustomMaterialVectorParameter(FName paramterName, FLinearColor Value)
	{
		__SetCustomMaterialVectorParameter_Internal(NativePtr, paramterName, Value);
	}

	public void SetCustomMaterialTextureParameter(FName ParameterName, UTexture? value)
	{
		__SetCustomMaterialTextureParameter_Internal(NativePtr, ParameterName, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetCustomMaterialScalarParameter(FName paramterName, float value)
	{
		__SetCustomMaterialScalarParameter_Internal(NativePtr, paramterName, value);
	}

	public bool IsGray()
	{
		return __IsGray_Internal(NativePtr);
	}

	public bool IsColorRevert()
	{
		return __IsColorRevert_Internal(NativePtr);
	}

	public bool GetRaycastComplex()
	{
		return __GetRaycastComplex_Internal(NativePtr);
	}

	public UMaterialInstanceDynamic? GetMaterialInstanceDynamic()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__GetMaterialInstanceDynamic_Internal(NativePtr));
	}

	public UMaterialInterface? GetKuroRenderingMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetKuroRenderingMaterial_Internal(NativePtr));
	}

	public bool GetIsSelfRender()
	{
		return __GetIsSelfRender_Internal(NativePtr);
	}

	public UMaterialInterface? GetCustomUIMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetCustomUIMaterial_Internal(NativePtr));
	}

	public void ClearCustomMaterialParameterInMap()
	{
		__ClearCustomMaterialParameterInMap_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRaycastComplex_Internal(nint @this, bool newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroRenderingMaterial_Internal(nint @this, nint inMat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsSelfRender_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsGray_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsColorRevert_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomUIMaterial_Internal(nint @this, nint inMat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomMaterialVectorParameter_Internal(nint @this, FName paramterName, FLinearColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomMaterialTextureParameter_Internal(nint @this, FName ParameterName, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomMaterialScalarParameter_Internal(nint @this, FName paramterName, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGray_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsColorRevert_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRaycastComplex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterialInstanceDynamic_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroRenderingMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsSelfRender_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCustomUIMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCustomMaterialParameterInMap_Internal(nint @this);

	static UUIBatchGeometryRenderable()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIBatchGeometryRenderable");
	}

	protected UUIBatchGeometryRenderable()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUIBatchGeometryRenderable(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
