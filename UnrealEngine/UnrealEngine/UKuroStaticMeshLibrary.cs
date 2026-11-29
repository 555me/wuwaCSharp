using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroStaticMeshLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticMeshLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroStaticMeshLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticMeshLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticMeshLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void MergeSimpleCollisions(UStaticMeshComponent? TemplateComponent, in TArray<FTransform>? LocalTransforms)
	{
		__MergeSimpleCollisions_Internal(TemplateComponent?.NativePtr ?? IntPtr.Zero, (LocalTransforms ?? new TArray<FTransform>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MergeSimpleCollisions_Internal(nint TemplateComponent, nint LocalTransforms);

	static UKuroStaticMeshLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroStaticMeshLibrary");
	}

	protected UKuroStaticMeshLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
