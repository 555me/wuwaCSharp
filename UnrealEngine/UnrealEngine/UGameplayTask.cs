using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayTasks.GameplayTask")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public abstract class UGameplayTask : UObject, IUnrealUObject, IUnrealObject, IGameplayTaskOwnerInterface, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IGameplayTaskOwnerInterface;

	public new const string __ObjectPath = "/Script/GameplayTasks.GameplayTask";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __GenericGameplayTaskDelegate__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_InstanceName;

	internal static int __PropertyOffset_ChildTask;

	public unsafe FName InstanceName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_InstanceName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_InstanceName) = value;
		}
	}

	public unsafe UGameplayTask? ChildTask
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGameplayTask>((void**)(NativePtr + __PropertyOffset_ChildTask));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChildTask), value);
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

	public void ReadyForActivation()
	{
		__ReadyForActivation_Internal(NativePtr);
	}

	public void EndTask()
	{
		__EndTask_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReadyForActivation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndTask_Internal(nint @this);

	static UGameplayTask()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/GameplayTasks.GameplayTask");
	}

	protected UGameplayTask()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UGameplayTask(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
