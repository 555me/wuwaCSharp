#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldPartitionTriggerVolume")]
[UnrealStructLayout(1200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1200)]
public class AWorldPartitionTriggerVolume : AVolume, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.WorldPartitionTriggerVolume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DatalayerStateMap;

	private TMap<FName, bool>? _DatalayerStateMap;

	internal static int __PropertyOffset_State;

	public TMap<FName, bool> DatalayerStateMap
	{
		get
		{
			FastCheckIsValid();
			return _DatalayerStateMap ?? (_DatalayerStateMap = new TMap<FName, bool>(NativePtr + __PropertyOffset_DatalayerStateMap, this));
		}
		set
		{
			DatalayerStateMap.CopyAssign(value);
		}
	}

	public unsafe EWorldPartitionTriggerVolumeState State
	{
		get
		{
			return *(EWorldPartitionTriggerVolumeState*)(NativePtr + __PropertyOffset_State);
		}
		set
		{
			*(EWorldPartitionTriggerVolumeState*)(NativePtr + __PropertyOffset_State) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AWorldPartitionTriggerVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AWorldPartitionTriggerVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void OnStateChanged()
	{
		__OnStateChanged_Internal(NativePtr);
	}

	protected virtual void OnStateChanged_Implementation()
	{
		__OnStateChanged_Implementation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStateChanged_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStateChanged_Implementation_Internal(nint @this);

	static AWorldPartitionTriggerVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WorldPartitionTriggerVolume");
	}

	protected AWorldPartitionTriggerVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
