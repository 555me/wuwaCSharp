using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/WwiseFileHandler.WwiseExternalSourceStatics")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UWwiseExternalSourceStatics : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/WwiseFileHandler.WwiseExternalSourceStatics";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWwiseExternalSourceStatics()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWwiseExternalSourceStatics(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetExternalSourceMediaByName(string ExternalSourceName, string MediaName)
	{
		FString ExternalSourceName2 = FString.AllocTemp(ExternalSourceName);
		FString MediaName2 = FString.AllocTemp(MediaName);
		__SetExternalSourceMediaByName_Internal(in ExternalSourceName2, in MediaName2);
		FString.NativeDestruct(&ExternalSourceName2);
		FString.NativeDestruct(&MediaName2);
	}

	public unsafe static void SetExternalSourceMediaById(string ExternalSourceName, int MediaId)
	{
		FString ExternalSourceName2 = FString.AllocTemp(ExternalSourceName);
		__SetExternalSourceMediaById_Internal(in ExternalSourceName2, MediaId);
		FString.NativeDestruct(&ExternalSourceName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InitExternalSourceConfigs();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExternalSourceMediaByName_Internal(in FString ExternalSourceName, in FString MediaName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExternalSourceMediaById_Internal(in FString ExternalSourceName, int MediaId);

	static UWwiseExternalSourceStatics()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/WwiseFileHandler.WwiseExternalSourceStatics");
	}

	protected UWwiseExternalSourceStatics(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
