using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiManagerProxyActor")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class AKuroCrowdAiManagerProxyActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnableParallelUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;
	}

	public new const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiManagerProxyActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootSceneComponent;

	internal static int __PropertyOffset_MaxSimulationIterations;

	internal static int __PropertyOffset_MaxSimulationTimeStep;

	private static nint __SetEnableParallelUpdate_NativeFunctionPtr;

	public unsafe USceneComponent? RootSceneComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_RootSceneComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootSceneComponent), value);
		}
	}

	public unsafe int MaxSimulationIterations
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxSimulationIterations);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxSimulationIterations) = value;
		}
	}

	public unsafe float MaxSimulationTimeStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSimulationTimeStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSimulationTimeStep) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroCrowdAiManagerProxyActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroCrowdAiManagerProxyActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetEnableParallelUpdate(bool bEnable)
	{
		__SetEnableParallelUpdate_FunctionParams* ptr = (__SetEnableParallelUpdate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnableParallelUpdate_NativeFunctionPtr, ptr);
		ptr->bEnable = bEnable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEnableParallelUpdate_NativeFunctionPtr, ptr);
	}

	static AKuroCrowdAiManagerProxyActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiManagerProxyActor");
	}

	protected AKuroCrowdAiManagerProxyActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
