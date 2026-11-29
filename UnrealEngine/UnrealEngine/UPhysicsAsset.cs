#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PhysicsAsset")]
[UnrealStructLayout(472, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 472)]
public class UPhysicsAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PhysicsAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BoundsBodies;

	private TArray<int>? _BoundsBodies;

	internal static int __PropertyOffset_bNotForDedicatedServer;

	internal static byte __PropertyMask_bNotForDedicatedServer;

	internal static int __PropertyOffset_BodySetup_DEPRECATED;

	private TArray<UBodySetup>? _BodySetup_DEPRECATED;

	public TArray<int> BoundsBodies
	{
		get
		{
			FastCheckIsValid();
			return _BoundsBodies ?? (_BoundsBodies = new TArray<int>(NativePtr + __PropertyOffset_BoundsBodies, this));
		}
		set
		{
			BoundsBodies.CopyAssign(value);
		}
	}

	public unsafe bool bNotForDedicatedServer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNotForDedicatedServer) & __PropertyMask_bNotForDedicatedServer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNotForDedicatedServer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNotForDedicatedServer) & ~__PropertyMask_bNotForDedicatedServer) | (value ? __PropertyMask_bNotForDedicatedServer : 0));
		}
	}

	public TArray<UBodySetup> BodySetup_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _BodySetup_DEPRECATED ?? (_BodySetup_DEPRECATED = new TArray<UBodySetup>(NativePtr + __PropertyOffset_BodySetup_DEPRECATED, this));
		}
		set
		{
			BodySetup_DEPRECATED.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPhysicsAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPhysicsAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UPhysicsAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PhysicsAsset");
	}

	protected UPhysicsAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
