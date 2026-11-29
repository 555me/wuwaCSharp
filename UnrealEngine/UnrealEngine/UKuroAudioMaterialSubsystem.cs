using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudioMaterial.KuroAudioMaterialSubsystem")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroAudioMaterialSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudioMaterial.KuroAudioMaterialSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioMaterialSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioMaterialSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool QueryOverlapAnyFoliageInstance(FBox InQueryBounds, ref FName OutInstancedNames, ref UPhysicalMaterial? OutPhysicalMaterial, ref UStaticMeshComponent? OutStaicMeshComponent)
	{
		nint OutPhysicalMaterial2 = OutPhysicalMaterial?.NativePtr ?? IntPtr.Zero;
		nint OutStaicMeshComponent2 = OutStaicMeshComponent?.NativePtr ?? IntPtr.Zero;
		fixed (FName* ptr = &OutInstancedNames)
		{
			void* ptr2 = ptr;
			bool result = __QueryOverlapAnyFoliageInstance_Internal(NativePtr, InQueryBounds, ref OutInstancedNames, ref OutPhysicalMaterial2, ref OutStaicMeshComponent2);
			OutPhysicalMaterial = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(OutPhysicalMaterial2);
			OutStaicMeshComponent = BuiltinUtils.GetOrCreateUObjectByNativePointer<UStaticMeshComponent>(OutStaicMeshComponent2);
			return result;
		}
	}

	public unsafe bool QueryInsideAnyFoliageInstance(FVectorDouble InQueryLocation, ref FName OutInstancedNames, ref UPhysicalMaterial? OutPhysicalMaterial, ref UStaticMeshComponent? OutStaicMeshComponent)
	{
		nint OutPhysicalMaterial2 = OutPhysicalMaterial?.NativePtr ?? IntPtr.Zero;
		nint OutStaicMeshComponent2 = OutStaicMeshComponent?.NativePtr ?? IntPtr.Zero;
		fixed (FName* ptr = &OutInstancedNames)
		{
			void* ptr2 = ptr;
			bool result = __QueryInsideAnyFoliageInstance_Internal(NativePtr, InQueryLocation, ref OutInstancedNames, ref OutPhysicalMaterial2, ref OutStaicMeshComponent2);
			OutPhysicalMaterial = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(OutPhysicalMaterial2);
			OutStaicMeshComponent = BuiltinUtils.GetOrCreateUObjectByNativePointer<UStaticMeshComponent>(OutStaicMeshComponent2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __QueryOverlapAnyFoliageInstance_Internal(nint @this, FBox InQueryBounds, ref FName OutInstancedNames, ref nint OutPhysicalMaterial, ref nint OutStaicMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __QueryInsideAnyFoliageInstance_Internal(nint @this, FVectorDouble InQueryLocation, ref FName OutInstancedNames, ref nint OutPhysicalMaterial, ref nint OutStaicMeshComponent);

	static UKuroAudioMaterialSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudioMaterial.KuroAudioMaterialSubsystem");
	}

	protected UKuroAudioMaterialSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
