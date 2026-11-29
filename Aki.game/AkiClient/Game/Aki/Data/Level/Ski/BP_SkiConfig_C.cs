using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Ski;

[UnrealObjectPath("/Game/Aki/Data/Level/Ski/BP_SkiConfig.BP_SkiConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SkiConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/Ski/BP_SkiConfig.BP_SkiConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_初始速度;

	internal static int __PropertyOffset_转向速度;

	internal static int __PropertyOffset_基础加速度;

	internal static int __PropertyOffset_基础减速度;

	internal static int __PropertyOffset_基础目标速度;

	internal static int __PropertyOffset_斜坡额外加速度;

	internal static int __PropertyOffset_斜坡额外目标速度;

	internal static int __PropertyOffset_忽视阶梯高度;

	internal static int __PropertyOffset_跳跃转向速度系数;

	internal static int __PropertyOffset_跳跃滞空缩放系数;

	internal static int __PropertyOffset_跳跃高度缩放系数;

	internal static int __PropertyOffset_跳跃下落最大平面速度;

	internal static int __PropertyOffset_期间Tag;

	private FGameplayTagContainer? _期间Tag;

	public unsafe float 初始速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始速度) = value;
		}
	}

	public unsafe float 转向速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向速度) = value;
		}
	}

	public unsafe float 基础加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础加速度) = value;
		}
	}

	public unsafe float 基础减速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础减速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础减速度) = value;
		}
	}

	public unsafe float 基础目标速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础目标速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础目标速度) = value;
		}
	}

	public unsafe float 斜坡额外加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_斜坡额外加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_斜坡额外加速度) = value;
		}
	}

	public unsafe float 斜坡额外目标速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_斜坡额外目标速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_斜坡额外目标速度) = value;
		}
	}

	public unsafe float 忽视阶梯高度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽视阶梯高度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽视阶梯高度) = value;
		}
	}

	public unsafe float 跳跃转向速度系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃转向速度系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃转向速度系数) = value;
		}
	}

	public unsafe float 跳跃滞空缩放系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃滞空缩放系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃滞空缩放系数) = value;
		}
	}

	public unsafe float 跳跃高度缩放系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃高度缩放系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃高度缩放系数) = value;
		}
	}

	public unsafe float 跳跃下落最大平面速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃下落最大平面速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃下落最大平面速度) = value;
		}
	}

	public FGameplayTagContainer 期间Tag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _期间Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_期间Tag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_期间Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_期间Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Ski/BP_SkiConfig.BP_SkiConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SkiConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SkiConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SkiConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
