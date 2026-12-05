using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/NavigationSystem.NavigationInvokerComponent")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UNavigationInvokerComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/NavigationSystem.NavigationInvokerComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TileGenerationRadius;

	internal static int __PropertyOffset_TileRemovalRadius;

	public unsafe float TileGenerationRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TileGenerationRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TileGenerationRadius) = value;
		}
	}

	public unsafe float TileRemovalRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TileRemovalRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TileRemovalRadius) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNavigationInvokerComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNavigationInvokerComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UNavigationInvokerComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/NavigationSystem.NavigationInvokerComponent");
	}

	protected UNavigationInvokerComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
