using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PlayerStart")]
[UnrealStructLayout(1104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public class APlayerStart : ANavigationObjectBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PlayerStart";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PlayerStartTag;

	public unsafe FName PlayerStartTag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_PlayerStartTag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_PlayerStartTag) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public APlayerStart()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public APlayerStart(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static APlayerStart()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PlayerStart");
	}

	protected APlayerStart(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
