using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.TeleControl;

[UnrealObjectPath("/Game/Aki/Data/TeleControl/BP_TeleControlConfig.BP_TeleControlConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_TeleControlConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/TeleControl/BP_TeleControlConfig.BP_TeleControlConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_读条时间;

	internal static int __PropertyOffset_未锁定目标时不可投掷;

	internal static int __PropertyOffset_摆动频率;

	internal static int __PropertyOffset_吸取延迟;

	internal static int __PropertyOffset_线性阻尼;

	internal static int __PropertyOffset_角刚度;

	internal static int __PropertyOffset_线性刚度;

	internal static int __PropertyOffset_角度阻尼;

	internal static int __PropertyOffset_吸取时间;

	internal static int __PropertyOffset_对齐时间;

	internal static int __PropertyOffset_牵引高度;

	internal static int __PropertyOffset_角速度;

	internal static int __PropertyOffset_摆动范围;

	internal static int __PropertyOffset_旋转;

	internal static int __PropertyOffset_一级偏移;

	internal static int __PropertyOffset_二级偏移;

	internal static int __PropertyOffset_控物保持镜头;

	internal static int __PropertyOffset_读条镜头;

	internal static int __PropertyOffset_读条震屏;

	internal static int __PropertyOffset_被控制CD;

	internal static int __PropertyOffset_控物保持震屏;

	internal static int __PropertyOffset_吸取飞行镜头;

	internal static int __PropertyOffset_吸取飞行震屏;

	internal static int __PropertyOffset_打开速度Log;

	internal static int __PropertyOffset_可再被控速度最小值;

	internal static int __PropertyOffset_被感知范围;

	internal static int __PropertyOffset_被感知角度权重;

	private TMap<float, float>? _被感知角度权重;

	internal static int __PropertyOffset_投掷震屏;

	internal static int __PropertyOffset_随速度调整朝向;

	internal static int __PropertyOffset_控物保持使用物理;

	internal static int __PropertyOffset_无锁状态附加仰角;

	internal static int __PropertyOffset_控物保持标签;

	private TArray<FGameplayTag>? _控物保持标签;

	internal static int __PropertyOffset_被感知坐标偏移;

	internal static int __PropertyOffset_物体质量;

	internal static int __PropertyOffset_物体线性阻尼;

	internal static int __PropertyOffset_物体角速度阻尼;

	internal static int __PropertyOffset_控物准星资源ID;

	internal static int __PropertyOffset_角色是否随相机旋转;

	internal static int __PropertyOffset_待机状态碰撞预设;

	internal static int __PropertyOffset_吸取状态碰撞预设;

	internal static int __PropertyOffset_保持状态碰撞预设;

	internal static int __PropertyOffset_投掷状态碰撞预设;

	internal static int __PropertyOffset_投掷运动轨迹曲线;

	internal static int __PropertyOffset_抛物瞄准射线Debug;

	internal static int __PropertyOffset_抛物瞄准模式开关;

	internal static int __PropertyOffset_抛物瞄准模式仰角;

	internal static int __PropertyOffset_抛物瞄准模式初速度;

	internal static int __PropertyOffset_抛物瞄准射线检测半径;

	internal static int __PropertyOffset_抛物瞄准模式镜头;

	internal static int __PropertyOffset_抛物瞄准模式样条特效;

	private FSoftObjectPath? _抛物瞄准模式样条特效;

	internal static int __PropertyOffset_抛物瞄准模式终点特效;

	private FSoftObjectPath? _抛物瞄准模式终点特效;

	internal static int __PropertyOffset_抛物瞄准模式重力加速度;

	internal static int __PropertyOffset_投掷锁定范围;

	internal static int __PropertyOffset_归位消失特效;

	private FSoftObjectPath? _归位消失特效;

	internal static int __PropertyOffset_投掷状态CueId;

	private TMap<int, float>? _投掷状态CueId;

	internal static int __PropertyOffset_物体物理材质;

	internal static int __PropertyOffset_吸取飞行手柄震动;

	internal static int __PropertyOffset_投掷手柄震动;

	public unsafe float 读条时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_读条时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_读条时间) = value;
		}
	}

	public unsafe bool 未锁定目标时不可投掷
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_未锁定目标时不可投掷);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_未锁定目标时不可投掷) = value;
		}
	}

	public unsafe float 摆动频率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_摆动频率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_摆动频率) = value;
		}
	}

	public unsafe float 吸取延迟
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取延迟);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取延迟) = value;
		}
	}

	public unsafe float 线性阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_线性阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_线性阻尼) = value;
		}
	}

	public unsafe float 角刚度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角刚度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角刚度) = value;
		}
	}

	public unsafe float 线性刚度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_线性刚度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_线性刚度) = value;
		}
	}

	public unsafe float 角度阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角度阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角度阻尼) = value;
		}
	}

	public unsafe float 吸取时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取时间) = value;
		}
	}

	public unsafe float 对齐时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_对齐时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_对齐时间) = value;
		}
	}

	public unsafe float 牵引高度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵引高度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵引高度) = value;
		}
	}

	public unsafe float 角速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_角速度) = value;
		}
	}

	public unsafe float 摆动范围
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_摆动范围);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_摆动范围) = value;
		}
	}

	public unsafe FVector 旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转), value);
		}
	}

	public unsafe FVector 一级偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_一级偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_一级偏移), value);
		}
	}

	public unsafe FVector 二级偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_二级偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_二级偏移), value);
		}
	}

	public unsafe FGameplayTag 控物保持镜头
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持镜头));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持镜头), value);
		}
	}

	public unsafe FGameplayTag 读条镜头
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_读条镜头));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_读条镜头), value);
		}
	}

	public unsafe TSubclassOf<UMatineeCameraShake> 读条震屏
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UMatineeCameraShake>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_读条震屏));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_读条震屏), value);
		}
	}

	public unsafe float 被控制CD
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被控制CD);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被控制CD) = value;
		}
	}

	public unsafe TSubclassOf<UMatineeCameraShake> 控物保持震屏
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UMatineeCameraShake>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持震屏));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持震屏), value);
		}
	}

	public unsafe FGameplayTag 吸取飞行镜头
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取飞行镜头));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取飞行镜头), value);
		}
	}

	public unsafe TSubclassOf<UMatineeCameraShake> 吸取飞行震屏
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UMatineeCameraShake>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取飞行震屏));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取飞行震屏), value);
		}
	}

	public unsafe bool 打开速度Log
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_打开速度Log);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_打开速度Log) = value;
		}
	}

	public unsafe float 可再被控速度最小值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_可再被控速度最小值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_可再被控速度最小值) = value;
		}
	}

	public unsafe float 被感知范围
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被感知范围);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被感知范围) = value;
		}
	}

	public TMap<float, float> 被感知角度权重
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _被感知角度权重 ?? (_被感知角度权重 = new TMap<float, float>(((UnrealObject)this).NativePtr + __PropertyOffset_被感知角度权重, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<float, float>(被感知角度权重, value);
		}
	}

	public unsafe TSubclassOf<UMatineeCameraShake> 投掷震屏
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UMatineeCameraShake>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷震屏));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷震屏), value);
		}
	}

	public unsafe bool 随速度调整朝向
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_随速度调整朝向);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_随速度调整朝向) = value;
		}
	}

	public unsafe bool 控物保持使用物理
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持使用物理);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持使用物理) = value;
		}
	}

	public unsafe float 无锁状态附加仰角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_无锁状态附加仰角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_无锁状态附加仰角) = value;
		}
	}

	public TArray<FGameplayTag> 控物保持标签
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _控物保持标签 ?? (_控物保持标签 = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_控物保持标签, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(控物保持标签, value);
		}
	}

	public unsafe FVector 被感知坐标偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_被感知坐标偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_被感知坐标偏移), value);
		}
	}

	public unsafe float 物体质量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物体质量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物体质量) = value;
		}
	}

	public unsafe float 物体线性阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物体线性阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物体线性阻尼) = value;
		}
	}

	public unsafe float 物体角速度阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物体角速度阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_物体角速度阻尼) = value;
		}
	}

	public unsafe string 控物准星资源ID
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物准星资源ID));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_控物准星资源ID), value);
		}
	}

	public unsafe bool 角色是否随相机旋转
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色是否随相机旋转);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色是否随相机旋转) = value;
		}
	}

	public unsafe FName 待机状态碰撞预设
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机状态碰撞预设));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机状态碰撞预设), value);
		}
	}

	public unsafe FName 吸取状态碰撞预设
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取状态碰撞预设));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_吸取状态碰撞预设), value);
		}
	}

	public unsafe FName 保持状态碰撞预设
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_保持状态碰撞预设));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_保持状态碰撞预设), value);
		}
	}

	public unsafe FName 投掷状态碰撞预设
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷状态碰撞预设));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷状态碰撞预设), value);
		}
	}

	public unsafe UCurveVector? 投掷运动轨迹曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷运动轨迹曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷运动轨迹曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 抛物瞄准射线Debug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准射线Debug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准射线Debug) = value;
		}
	}

	public unsafe bool 抛物瞄准模式开关
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式开关);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式开关) = value;
		}
	}

	public unsafe float 抛物瞄准模式仰角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式仰角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式仰角) = value;
		}
	}

	public unsafe float 抛物瞄准模式初速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式初速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式初速度) = value;
		}
	}

	public unsafe float 抛物瞄准射线检测半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准射线检测半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准射线检测半径) = value;
		}
	}

	public unsafe FGameplayTag 抛物瞄准模式镜头
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式镜头));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式镜头), value);
		}
	}

	public FSoftObjectPath 抛物瞄准模式样条特效
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _抛物瞄准模式样条特效;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式样条特效, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_抛物瞄准模式样条特效 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式样条特效, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSoftObjectPath 抛物瞄准模式终点特效
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _抛物瞄准模式终点特效;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式终点特效, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_抛物瞄准模式终点特效 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式终点特效, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float 抛物瞄准模式重力加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式重力加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_抛物瞄准模式重力加速度) = value;
		}
	}

	public unsafe float 投掷锁定范围
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷锁定范围);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_投掷锁定范围) = value;
		}
	}

	public FSoftObjectPath 归位消失特效
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _归位消失特效;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_归位消失特效, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_归位消失特效 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_归位消失特效, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<int, float> 投掷状态CueId
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _投掷状态CueId ?? (_投掷状态CueId = new TMap<int, float>(((UnrealObject)this).NativePtr + __PropertyOffset_投掷状态CueId, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, float>(投掷状态CueId, value);
		}
	}

	public unsafe UPhysicalMaterial? 物体物理材质
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_物体物理材质));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_物体物理材质), (IUnrealUObject)(object)value);
		}
	}

	public TSoftObjectPtr<UKuroForceFeedbackEffect> 吸取飞行手柄震动
	{
		get
		{
			return new TSoftObjectPtr<UKuroForceFeedbackEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_吸取飞行手柄震动, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_吸取飞行手柄震动, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UKuroForceFeedbackEffect> 投掷手柄震动
	{
		get
		{
			return new TSoftObjectPtr<UKuroForceFeedbackEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_投掷手柄震动, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_投掷手柄震动, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/TeleControl/BP_TeleControlConfig.BP_TeleControlConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_TeleControlConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_TeleControlConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_TeleControlConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
