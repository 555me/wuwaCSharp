using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.NiagaraPerfExceedLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UNiagaraPerfExceedLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.NiagaraPerfExceedLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraPerfExceedLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraPerfExceedLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool CaptureTotals(UWorld? World, ref int Active, ref int Scalability, ref int Particles, ref int Emitters)
	{
		fixed (int* ptr = &Active)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &Scalability)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &Particles)
				{
					void* ptr6 = ptr5;
					fixed (int* ptr7 = &Emitters)
					{
						void* ptr8 = ptr7;
						return __CaptureTotals_Internal(World?.NativePtr ?? IntPtr.Zero, ref Active, ref Scalability, ref Particles, ref Emitters);
					}
				}
			}
		}
	}

	public unsafe static string Capture(UWorld? World)
	{
		return FString.ToStringAndDeleteNativePtr(__Capture_Internal(World?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CaptureTotals_Internal(nint World, ref int Active, ref int Scalability, ref int Particles, ref int Emitters);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Capture_Internal(nint World);

	static UNiagaraPerfExceedLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.NiagaraPerfExceedLibrary");
	}

	protected UNiagaraPerfExceedLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
