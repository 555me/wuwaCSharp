using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Class")]
[UnrealStructLayout(632, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 632)]
public class UClass : UStruct, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/CoreUObject.Class";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public UClassStackOnlyPtr ClassStackOnlyPtr => new UClassStackOnlyPtr(NativePtr);

	public static implicit operator UClassStackOnlyPtr(UClass @class)
	{
		return new UClassStackOnlyPtr(@class.NativePtr);
	}

	public bool IsChildOf(UClass? Class)
	{
		return IsChildOf(ClassStackOnlyPtr, Class?.ClassStackOnlyPtr ?? default(UClassStackOnlyPtr));
	}

	public bool IsChildOf(UClassStackOnlyPtr Class)
	{
		return IsChildOf(ClassStackOnlyPtr, Class);
	}

	public bool IsA(UClass? Class)
	{
		return IsA(ClassStackOnlyPtr, Class?.ClassStackOnlyPtr ?? default(UClassStackOnlyPtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool IsValid(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool IsChildOf(UClassStackOnlyPtr A, UClassStackOnlyPtr B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool IsA(UClassStackOnlyPtr A, UClassStackOnlyPtr B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern FName GetFName(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string GetName(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string GetPathName(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern UClassStackOnlyPtr GetClass(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int GetObjectIndex(UClassStackOnlyPtr Class);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int GetObjectSerialNumber(UClassStackOnlyPtr Class);

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UClass()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UClass(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UClass()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Class");
	}

	protected UClass(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
