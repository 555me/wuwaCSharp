#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayTasks.GameplayTasksComponent")]
[UnrealStructLayout(312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 312)]
public class UGameplayTasksComponent : UActorComponent, IUnrealUObject, IUnrealObject, IGameplayTaskOwnerInterface, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IGameplayTaskOwnerInterface;

	public new const string __ObjectPath = "/Script/GameplayTasks.GameplayTasksComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bIsNetDirty;

	internal static byte __PropertyMask_bIsNetDirty;

	internal static int __PropertyOffset_SimulatedTasks;

	private TArray<UGameplayTask>? _SimulatedTasks;

	internal static int __PropertyOffset_TaskPriorityQueue;

	private TArray<UGameplayTask>? _TaskPriorityQueue;

	internal static int __PropertyOffset_TickingTasks;

	private TArray<UGameplayTask>? _TickingTasks;

	internal static int __PropertyOffset_KnownTasks;

	private TArray<UGameplayTask>? _KnownTasks;

	public unsafe bool bIsNetDirty
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsNetDirty) & __PropertyMask_bIsNetDirty) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsNetDirty) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsNetDirty) & ~__PropertyMask_bIsNetDirty) | (value ? __PropertyMask_bIsNetDirty : 0));
		}
	}

	public TArray<UGameplayTask> SimulatedTasks
	{
		get
		{
			FastCheckIsValid();
			return _SimulatedTasks ?? (_SimulatedTasks = new TArray<UGameplayTask>(NativePtr + __PropertyOffset_SimulatedTasks, this));
		}
		set
		{
			SimulatedTasks.CopyAssign(value);
		}
	}

	public TArray<UGameplayTask> TaskPriorityQueue
	{
		get
		{
			FastCheckIsValid();
			return _TaskPriorityQueue ?? (_TaskPriorityQueue = new TArray<UGameplayTask>(NativePtr + __PropertyOffset_TaskPriorityQueue, this));
		}
		set
		{
			TaskPriorityQueue.CopyAssign(value);
		}
	}

	public TArray<UGameplayTask> TickingTasks
	{
		get
		{
			FastCheckIsValid();
			return _TickingTasks ?? (_TickingTasks = new TArray<UGameplayTask>(NativePtr + __PropertyOffset_TickingTasks, this));
		}
		set
		{
			TickingTasks.CopyAssign(value);
		}
	}

	public TArray<UGameplayTask> KnownTasks
	{
		get
		{
			FastCheckIsValid();
			return _KnownTasks ?? (_KnownTasks = new TArray<UGameplayTask>(NativePtr + __PropertyOffset_KnownTasks, this));
		}
		set
		{
			KnownTasks.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IGameplayTaskOwnerInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IGameplayTaskOwnerInterface;
	}

	public UGameplayTasksComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameplayTasksComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void OnRep_SimulatedTasks()
	{
		__OnRep_SimulatedTasks_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_SimulatedTasks_Internal(nint @this);

	static UGameplayTasksComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/GameplayTasks.GameplayTasksComponent");
	}

	protected UGameplayTasksComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
