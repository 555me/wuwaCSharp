using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroHttpServerRequestProxy")]
[UnrealStructLayout(256, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UKuroHttpServerRequestProxy : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroHttpServerRequestProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroHttpServerRequestProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroHttpServerRequestProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void Response(string Json, bool bSuccess = true)
	{
		FString Json2 = FString.AllocTemp(Json);
		__Response_Internal(NativePtr, in Json2, bSuccess);
		FString.NativeDestruct(&Json2);
	}

	public unsafe string GetRequest()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRequest_Internal(NativePtr));
	}

	public unsafe bool GetHeader(string Key, ref TArray<string>? OutHeader)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __GetHeader_Internal(NativePtr, in Key2, (OutHeader ?? new TArray<string>()).NativePtr);
		FString.NativeDestruct(&Key2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Response_Internal(nint @this, in FString Json, bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRequest_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHeader_Internal(nint @this, in FString Key, nint OutHeader);

	static UKuroHttpServerRequestProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroHttpServerRequestProxy");
	}

	protected UKuroHttpServerRequestProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
