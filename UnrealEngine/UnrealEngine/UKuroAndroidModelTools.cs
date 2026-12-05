using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSoHotPatch.KuroAndroidModelTools")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAndroidModelTools : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSoHotPatch.KuroAndroidModelTools";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAndroidModelTools()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAndroidModelTools(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static string GetModel()
	{
		return FString.ToStringAndDeleteNativePtr(__GetModel_Internal());
	}

	public unsafe static string GetManufacturer()
	{
		return FString.ToStringAndDeleteNativePtr(__GetManufacturer_Internal());
	}

	public unsafe static string GetBrand()
	{
		return FString.ToStringAndDeleteNativePtr(__GetBrand_Internal());
	}

	public unsafe static string GetAppParallel()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppParallel_Internal());
	}

	public unsafe static string GetAndroidVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAndroidVersion_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetModel_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetManufacturer_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetBrand_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppParallel_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAndroidVersion_Internal();

	static UKuroAndroidModelTools()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSoHotPatch.KuroAndroidModelTools");
	}

	protected UKuroAndroidModelTools(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
