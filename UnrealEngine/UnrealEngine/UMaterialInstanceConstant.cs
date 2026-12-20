using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialInstanceConstant")]
[UnrealStructLayout(2032, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2032)]
public class UMaterialInstanceConstant : UMaterialInstance, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MaterialInstanceConstant";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMaterialInstanceConstant()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMaterialInstanceConstant(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public FLinearColor K2_GetVectorParameterValue(FName ParameterName)
	{
		return __K2_GetVectorParameterValue_Internal(NativePtr, ParameterName);
	}

	public UTexture? K2_GetTextureParameterValue(FName ParameterName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture>(__K2_GetTextureParameterValue_Internal(NativePtr, ParameterName));
	}

	public float K2_GetScalarParameterValue(FName ParameterName)
	{
		return __K2_GetScalarParameterValue_Internal(NativePtr, ParameterName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __K2_GetVectorParameterValue_Internal(nint @this, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetTextureParameterValue_Internal(nint @this, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetScalarParameterValue_Internal(nint @this, FName ParameterName);

	static UMaterialInstanceConstant()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MaterialInstanceConstant");
	}

	protected UMaterialInstanceConstant(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
