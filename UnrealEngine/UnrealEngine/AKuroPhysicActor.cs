using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroPhysicActor")]
[UnrealStructLayout(1432, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1432)]
public class AKuroPhysicActor : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroPhysicActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroPhysicActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroPhysicActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void OpenPhysicsVisibility()
	{
		__OpenPhysicsVisibility_Internal(NativePtr);
	}

	protected virtual void OpenPhysicsVisibility_Implementation()
	{
		__OpenPhysicsVisibility_Implementation_Internal(NativePtr);
	}

	public virtual void ClosePhysicsVisibility()
	{
		__ClosePhysicsVisibility_Internal(NativePtr);
	}

	protected virtual void ClosePhysicsVisibility_Implementation()
	{
		__ClosePhysicsVisibility_Implementation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenPhysicsVisibility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenPhysicsVisibility_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClosePhysicsVisibility_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClosePhysicsVisibility_Implementation_Internal(nint @this);

	static AKuroPhysicActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroPhysicActor");
	}

	protected AKuroPhysicActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
