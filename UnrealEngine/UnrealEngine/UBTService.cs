using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTService")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public abstract class UBTService : UBTAuxiliaryNode, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.BTService";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Interval;

	internal static int __PropertyOffset_RandomDeviation;

	internal static int __PropertyOffset_bCallTickOnSearchStart;

	internal static byte __PropertyMask_bCallTickOnSearchStart;

	internal static int __PropertyOffset_bRestartTimerOnEachActivation;

	internal static byte __PropertyMask_bRestartTimerOnEachActivation;

	public unsafe float Interval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Interval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Interval) = value;
		}
	}

	public unsafe float RandomDeviation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomDeviation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomDeviation) = value;
		}
	}

	public unsafe bool bCallTickOnSearchStart
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCallTickOnSearchStart) & __PropertyMask_bCallTickOnSearchStart) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCallTickOnSearchStart) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCallTickOnSearchStart) & ~__PropertyMask_bCallTickOnSearchStart) | (value ? __PropertyMask_bCallTickOnSearchStart : 0));
		}
	}

	public unsafe bool bRestartTimerOnEachActivation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRestartTimerOnEachActivation) & __PropertyMask_bRestartTimerOnEachActivation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRestartTimerOnEachActivation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRestartTimerOnEachActivation) & ~__PropertyMask_bRestartTimerOnEachActivation) | (value ? __PropertyMask_bRestartTimerOnEachActivation : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UBTService()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTService");
	}

	protected UBTService()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTService(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
