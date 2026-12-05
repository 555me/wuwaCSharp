using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSoHotPatch.KuroSPTools")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroSPTools : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSoHotPatch.KuroSPTools";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSPTools()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSPTools(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetSoVersionUpdateTime(int UpdateTime);

	public unsafe static void SetChannelId(string ChannelID)
	{
		FString ChannelID2 = FString.AllocTemp(ChannelID);
		__SetChannelId_Internal(in ChannelID2);
		FString.NativeDestruct(&ChannelID2);
	}

	public unsafe static void SetCDNConfig(string CDNPrefix, string CDNPath)
	{
		FString CDNPrefix2 = FString.AllocTemp(CDNPrefix);
		FString CDNPath2 = FString.AllocTemp(CDNPath);
		__SetCDNConfig_Internal(in CDNPrefix2, in CDNPath2);
		FString.NativeDestruct(&CDNPrefix2);
		FString.NativeDestruct(&CDNPath2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetSoVersionUpdateTime();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetChannelId_Internal(in FString ChannelID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCDNConfig_Internal(in FString CDNPrefix, in FString CDNPath);

	static UKuroSPTools()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSoHotPatch.KuroSPTools");
	}

	protected UKuroSPTools(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
