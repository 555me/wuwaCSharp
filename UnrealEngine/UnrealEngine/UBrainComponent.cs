using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BrainComponent")]
[UnrealStructLayout(288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class UBrainComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BrainComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AIOwner;

	public unsafe AAIController? AIOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AAIController>((void**)(NativePtr + __PropertyOffset_AIOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AIOwner), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBrainComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBrainComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void StopLogic(string Reason)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		__StopLogic_Internal(NativePtr, in Reason2);
		FString.NativeDestruct(&Reason2);
	}

	public void StartLogic()
	{
		__StartLogic_Internal(NativePtr);
	}

	public void RestartLogic()
	{
		__RestartLogic_Internal(NativePtr);
	}

	public bool IsRunning()
	{
		return __IsRunning_Internal(NativePtr);
	}

	public bool IsPaused()
	{
		return __IsPaused_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopLogic_Internal(nint @this, in FString Reason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartLogic_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartLogic_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRunning_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPaused_Internal(nint @this);

	static UBrainComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BrainComponent");
	}

	protected UBrainComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
