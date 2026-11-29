using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.UKuroCustomCookActor")]
[UnrealStructLayout(1424, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1424)]
public class AUKuroCustomCookActor : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.UKuroCustomCookActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AUKuroCustomCookActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AUKuroCustomCookActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void BeforeSave()
	{
		__BeforeSave_Internal(NativePtr);
	}

	public virtual void BeforeCookForPC()
	{
		__BeforeCookForPC_Internal(NativePtr);
	}

	protected virtual void BeforeCookForPC_Implementation()
	{
		__BeforeCookForPC_Implementation_Internal(NativePtr);
	}

	public virtual void BeforeCookForMobile()
	{
		__BeforeCookForMobile_Internal(NativePtr);
	}

	protected virtual void BeforeCookForMobile_Implementation()
	{
		__BeforeCookForMobile_Implementation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeforeSave_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeforeCookForPC_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeforeCookForPC_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeforeCookForMobile_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeforeCookForMobile_Implementation_Internal(nint @this);

	static AUKuroCustomCookActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.UKuroCustomCookActor");
	}

	protected AUKuroCustomCookActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
