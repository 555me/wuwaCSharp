using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.PilotThrow;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/PilotThrow/BP_PilotThrowGameplaySetting.BP_PilotThrowGameplaySetting_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PilotThrowGameplaySetting_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/PilotThrow/BP_PilotThrowGameplaySetting.BP_PilotThrowGameplaySetting_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DebugMode;

	internal static int __PropertyOffset_初速度仰角;

	internal static int __PropertyOffset_初速度;

	internal static int __PropertyOffset_射线检测半径;

	internal static int __PropertyOffset_重力加速度;

	internal static int __PropertyOffset_样条特效;

	internal static int __PropertyOffset_终点特效;

	internal static int __PropertyOffset_触屏移动系数;

	internal static int __PropertyOffset_PC移动系数;

	internal static int __PropertyOffset_手柄移动系数;

	internal static int __PropertyOffset_目标点高亮距离;

	internal static int __PropertyOffset_边缘超出角度;

	internal static int __PropertyOffset_Ui缩放_废弃_;

	internal static int __PropertyOffset_铁驭旋转偏移;

	internal static int __PropertyOffset_手柄震动配置;

	internal static int __PropertyOffset_抛物线起点偏移;

	internal static int __PropertyOffset_启动镜头插值;

	internal static int __PropertyOffset_自动投掷转状态延迟;

	internal static int __PropertyOffset_缩放曲线;

	public unsafe bool DebugMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMode) = value;
		}
	}

	public unsafe float 初速度仰角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度仰角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度仰角) = value;
		}
	}

	public unsafe float 初速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_初速度) = value;
		}
	}

	public unsafe float 射线检测半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_射线检测半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_射线检测半径) = value;
		}
	}

	public unsafe float 重力加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重力加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重力加速度) = value;
		}
	}

	public TSoftObjectPtr<EffectModelGroup> 样条特效
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_样条特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_样条特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> 终点特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_终点特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_终点特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FVector2D 触屏移动系数
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_触屏移动系数));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_触屏移动系数), value);
		}
	}

	public unsafe FVector2D PC移动系数
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PC移动系数));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PC移动系数), value);
		}
	}

	public unsafe FVector2D 手柄移动系数
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_手柄移动系数));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_手柄移动系数), value);
		}
	}

	public unsafe int 目标点高亮距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标点高亮距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标点高亮距离) = value;
		}
	}

	public unsafe int 边缘超出角度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_边缘超出角度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_边缘超出角度) = value;
		}
	}

	public unsafe float Ui缩放_废弃_
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Ui缩放_废弃_);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Ui缩放_废弃_) = value;
		}
	}

	public unsafe float 铁驭旋转偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_铁驭旋转偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_铁驭旋转偏移) = value;
		}
	}

	public unsafe UKuroForceFeedbackEffect? 手柄震动配置
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroForceFeedbackEffect>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_手柄震动配置));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_手柄震动配置), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVectorDouble 抛物线起点偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物线起点偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物线起点偏移), value);
		}
	}

	public unsafe float 启动镜头插值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_启动镜头插值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_启动镜头插值) = value;
		}
	}

	public unsafe float 自动投掷转状态延迟
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动投掷转状态延迟);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动投掷转状态延迟) = value;
		}
	}

	public unsafe UCurveFloat? 缩放曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放曲线), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/PilotThrow/BP_PilotThrowGameplaySetting.BP_PilotThrowGameplaySetting_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PilotThrowGameplaySetting_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PilotThrowGameplaySetting_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_PilotThrowGameplaySetting_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
