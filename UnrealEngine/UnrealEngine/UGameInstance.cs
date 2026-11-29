#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.GameInstance")]
[UnrealStructLayout(448, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 448)]
public class UGameInstance : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.GameInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ReferencedObjects;

	private TArray<UObject>? _ReferencedObjects;

	internal static int __PropertyOffset_OnPawnControllerChangedDelegates;

	private FOnPawnControllerChanged? _OnPawnControllerChangedDelegates;

	public TArray<UObject> ReferencedObjects
	{
		get
		{
			FastCheckIsValid();
			return _ReferencedObjects ?? (_ReferencedObjects = new TArray<UObject>(NativePtr + __PropertyOffset_ReferencedObjects, this));
		}
		set
		{
			ReferencedObjects.CopyAssign(value);
		}
	}

	public FOnPawnControllerChanged OnPawnControllerChangedDelegates
	{
		get
		{
			FastCheckIsValid();
			return _OnPawnControllerChangedDelegates ?? (_OnPawnControllerChangedDelegates = new FOnPawnControllerChanged(NativePtr + __PropertyOffset_OnPawnControllerChangedDelegates, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPawnControllerChangedDelegates, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGameInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void ReceiveShutdown()
	{
		__ReceiveShutdown_Internal(NativePtr);
	}

	public virtual void ReceiveInit()
	{
		__ReceiveInit_Internal(NativePtr);
	}

	public void DebugRemovePlayer(int ControllerId)
	{
		__DebugRemovePlayer_Internal(NativePtr, ControllerId);
	}

	public void DebugCreatePlayer(int ControllerId)
	{
		__DebugCreatePlayer_Internal(NativePtr, ControllerId);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveShutdown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveInit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugRemovePlayer_Internal(nint @this, int ControllerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugCreatePlayer_Internal(nint @this, int ControllerId);

	static UGameInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.GameInstance");
	}

	protected UGameInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
