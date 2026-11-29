using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BlueprintAsyncActionBase")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UBlueprintAsyncActionBase : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BlueprintAsyncActionBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBlueprintAsyncActionBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBlueprintAsyncActionBase(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Activate()
	{
		__Activate_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Activate_Internal(nint @this);

	static UBlueprintAsyncActionBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BlueprintAsyncActionBase");
	}

	protected UBlueprintAsyncActionBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
