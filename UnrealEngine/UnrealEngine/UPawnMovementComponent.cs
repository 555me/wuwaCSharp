using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PawnMovementComponent")]
[UnrealStructLayout(352, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 352)]
public abstract class UPawnMovementComponent : UNavMovementComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PawnMovementComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PawnOwner;

	public unsafe APawn? PawnOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APawn>((void**)(NativePtr + __PropertyOffset_PawnOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PawnOwner), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public FVector K2_GetInputVector()
	{
		return __K2_GetInputVector_Internal(NativePtr);
	}

	public bool IsMoveInputIgnored()
	{
		return __IsMoveInputIgnored_Internal(NativePtr);
	}

	public FVector GetPendingInputVector()
	{
		return __GetPendingInputVector_Internal(NativePtr);
	}

	public APawn? GetPawnOwner()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__GetPawnOwner_Internal(NativePtr));
	}

	public FVector GetLastInputVector()
	{
		return __GetLastInputVector_Internal(NativePtr);
	}

	public FVector ConsumeInputVector()
	{
		return __ConsumeInputVector_Internal(NativePtr);
	}

	public void AddInputVector(FVector WorldVector, bool bForce = false)
	{
		__AddInputVector_Internal(NativePtr, WorldVector, bForce);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __K2_GetInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMoveInputIgnored_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPendingInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPawnOwner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLastInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ConsumeInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInputVector_Internal(nint @this, FVector WorldVector, bool bForce);

	static UPawnMovementComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PawnMovementComponent");
	}

	protected UPawnMovementComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UPawnMovementComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
