using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.TpSafeProxyLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UTpSafeProxyLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.TpSafeProxyLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTpSafeProxyLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTpSafeProxyLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetUserInfo(int AccountType, int WorldId, string OpenId, int PlayerId)
	{
		FString OpenId2 = FString.AllocTemp(OpenId);
		__SetUserInfo_Internal(AccountType, WorldId, in OpenId2, PlayerId);
		FString.NativeDestruct(&OpenId2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RecvAntiData(in FArrayBuffer Data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Logout();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FArrayBuffer GetAntiData2();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FArrayBuffer GetAntiData();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUserInfo_Internal(int AccountType, int WorldId, in FString OpenId, int PlayerId);

	static UTpSafeProxyLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.TpSafeProxyLibrary");
	}

	protected UTpSafeProxyLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
