using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Input.Blueprints;

[UnrealObjectPath("/Game/Aki/Character/Input/Blueprints/BP_CameraDrivenAutoFlightData.BP_CameraDrivenAutoFlightData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CameraDrivenAutoFlightData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Input/Blueprints/BP_CameraDrivenAutoFlightData.BP_CameraDrivenAutoFlightData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_自动驾驶开始时间;

	internal static int __PropertyOffset_自动驾驶启动输入;

	internal static int __PropertyOffset_自动驾驶完成角度;

	internal static int __PropertyOffset_自动驾驶归正角度Min;

	internal static int __PropertyOffset_自动驾驶归正角度Max;

	internal static int __PropertyOffset_自动驾驶归正角度模拟输入Min;

	internal static int __PropertyOffset_自动驾驶归正角度模拟输入Max;

	public unsafe float 自动驾驶开始时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶开始时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶开始时间) = value;
		}
	}

	public unsafe float 自动驾驶启动输入
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶启动输入);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶启动输入) = value;
		}
	}

	public unsafe float 自动驾驶完成角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶完成角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶完成角度) = value;
		}
	}

	public unsafe float 自动驾驶归正角度Min
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度Min);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度Min) = value;
		}
	}

	public unsafe float 自动驾驶归正角度Max
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度Max);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度Max) = value;
		}
	}

	public unsafe float 自动驾驶归正角度模拟输入Min
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度模拟输入Min);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度模拟输入Min) = value;
		}
	}

	public unsafe float 自动驾驶归正角度模拟输入Max
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度模拟输入Max);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动驾驶归正角度模拟输入Max) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Input/Blueprints/BP_CameraDrivenAutoFlightData.BP_CameraDrivenAutoFlightData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CameraDrivenAutoFlightData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CameraDrivenAutoFlightData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_CameraDrivenAutoFlightData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
