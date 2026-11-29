using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestSimpleClass")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class USharpherealTestSimpleClass : UObject, IUnrealUObject, IUnrealObject, ISharpherealTestInterface, IUnrealNativeInterface, IUnrealInterface, ISharpherealTestInterface2
{
	internal static int __InterfaceOffset_ISharpherealTestInterface;

	internal static int __InterfaceOffset_ISharpherealTestInterface2;

	public new const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestSimpleClass";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Vector;

	internal static int __PropertyOffset_String;

	public unsafe FVector Vector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Vector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Vector) = value;
		}
	}

	public unsafe string String
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_String));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_String), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int ISharpherealTestInterface.InterfaceOffset()
	{
		return __InterfaceOffset_ISharpherealTestInterface;
	}

	int ISharpherealTestInterface2.InterfaceOffset()
	{
		return __InterfaceOffset_ISharpherealTestInterface2;
	}

	public USharpherealTestSimpleClass()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USharpherealTestSimpleClass(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USharpherealTestSimpleClass()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.SharpherealTestSimpleClass");
	}

	protected USharpherealTestSimpleClass(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
