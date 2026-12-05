using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.DollGrab;

[UnrealObjectPath("/Game/Aki/GamePlay/DollGrab/BP_DollGrabMachineGlobalConfig.BP_DollGrabMachineGlobalConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DollGrabMachineGlobalConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/DollGrab/BP_DollGrabMachineGlobalConfig.BP_DollGrabMachineGlobalConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_钩爪移动速度;

	internal static int __PropertyOffset_钩爪X轴移动距离限制;

	internal static int __PropertyOffset_钩爪X轴起始偏移;

	internal static int __PropertyOffset_钩爪Y轴移动距离限制;

	internal static int __PropertyOffset_钩爪Y轴起始偏移;

	internal static int __PropertyOffset_钩爪下探距离限制;

	internal static int __PropertyOffset_钩爪下探速度;

	internal static int __PropertyOffset_钩爪上升速度;

	internal static int __PropertyOffset_相机位置;

	internal static int __PropertyOffset_相机旋转;

	internal static int __PropertyOffset_淡入时间;

	internal static int __PropertyOffset_淡出时间;

	internal static int __PropertyOffset_关闭镜头碰撞;

	internal static int __PropertyOffset_关闭镜头虚化;

	internal static int __PropertyOffset_Fov;

	internal static int __PropertyOffset_履带移动速度;

	internal static int __PropertyOffset_履带吸附距离;

	internal static int __PropertyOffset_履带吸附速度;

	internal static int __PropertyOffset_履带TriggerZ轴缩放值;

	internal static int __PropertyOffset_展示柜相机位置;

	internal static int __PropertyOffset_展示柜相机旋转;

	internal static int __PropertyOffset_展示柜淡入时间;

	internal static int __PropertyOffset_展示柜淡出时间;

	internal static int __PropertyOffset_展示柜关闭镜头碰撞;

	internal static int __PropertyOffset_展示柜关闭镜头虚化;

	internal static int __PropertyOffset_展示柜Fov;

	internal static int __PropertyOffset_钩爪延迟合上时间;

	internal static int __PropertyOffset_钩爪Seq;

	internal static int __PropertyOffset_钩爪锁链缩放比例;

	internal static int __PropertyOffset_钩爪复位时间;

	internal static int __PropertyOffset_溶解时长;

	internal static int __PropertyOffset_溶解半径;

	internal static int __PropertyOffset_旋转阻尼;

	internal static int __PropertyOffset_平移阻尼;

	internal static int __PropertyOffset_倒计时屏幕特效;

	internal static int __PropertyOffset_钩爪松开按钮图标;

	internal static int __PropertyOffset_钩爪常态按钮图标;

	internal static int __PropertyOffset_钩爪抓取按钮图标;

	internal static int __PropertyOffset_投币按钮图标;

	internal static int __PropertyOffset_投出口特效偏移位置;

	internal static int __PropertyOffset_危险倒计时;

	internal static int __PropertyOffset_进度条安全;

	internal static int __PropertyOffset_进度条危险;

	internal static int __PropertyOffset_常态灯光;

	internal static int __PropertyOffset_完成态灯光;

	internal static int __PropertyOffset_开启玩法灯光;

	internal static int __PropertyOffset_玩法进行中灯光;

	internal static int __PropertyOffset_钩爪松开时恢复移动时间;

	internal static int __PropertyOffset_阿布展示Seq;

	internal static int __PropertyOffset_阿布展示播放位置;

	internal static int __PropertyOffset_黑幕淡入时间;

	internal static int __PropertyOffset_黑幕淡出时间;

	internal static int __PropertyOffset_黑幕持续时间;

	internal static int __PropertyOffset_展示动画播放速率;

	public unsafe float 钩爪移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪移动速度) = value;
		}
	}

	public unsafe float 钩爪X轴移动距离限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪X轴移动距离限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪X轴移动距离限制) = value;
		}
	}

	public unsafe float 钩爪X轴起始偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪X轴起始偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪X轴起始偏移) = value;
		}
	}

	public unsafe float 钩爪Y轴移动距离限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪Y轴移动距离限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪Y轴移动距离限制) = value;
		}
	}

	public unsafe float 钩爪Y轴起始偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪Y轴起始偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪Y轴起始偏移) = value;
		}
	}

	public unsafe float 钩爪下探距离限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪下探距离限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪下探距离限制) = value;
		}
	}

	public unsafe float 钩爪下探速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪下探速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪下探速度) = value;
		}
	}

	public unsafe float 钩爪上升速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪上升速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪上升速度) = value;
		}
	}

	public unsafe FVector 相机位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机位置), value);
		}
	}

	public unsafe FRotator 相机旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相机旋转), value);
		}
	}

	public unsafe float 淡入时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡入时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡入时间) = value;
		}
	}

	public unsafe float 淡出时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡出时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡出时间) = value;
		}
	}

	public unsafe bool 关闭镜头碰撞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_关闭镜头碰撞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_关闭镜头碰撞) = value;
		}
	}

	public unsafe bool 关闭镜头虚化
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_关闭镜头虚化);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_关闭镜头虚化) = value;
		}
	}

	public unsafe float Fov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov) = value;
		}
	}

	public unsafe float 履带移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带移动速度) = value;
		}
	}

	public unsafe float 履带吸附距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带吸附距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带吸附距离) = value;
		}
	}

	public unsafe float 履带吸附速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带吸附速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带吸附速度) = value;
		}
	}

	public unsafe float 履带TriggerZ轴缩放值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带TriggerZ轴缩放值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_履带TriggerZ轴缩放值) = value;
		}
	}

	public unsafe FVector 展示柜相机位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜相机位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜相机位置), value);
		}
	}

	public unsafe FRotator 展示柜相机旋转
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜相机旋转));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜相机旋转), value);
		}
	}

	public unsafe float 展示柜淡入时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜淡入时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜淡入时间) = value;
		}
	}

	public unsafe float 展示柜淡出时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜淡出时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜淡出时间) = value;
		}
	}

	public unsafe bool 展示柜关闭镜头碰撞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜关闭镜头碰撞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜关闭镜头碰撞) = value;
		}
	}

	public unsafe bool 展示柜关闭镜头虚化
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜关闭镜头虚化);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜关闭镜头虚化) = value;
		}
	}

	public unsafe float 展示柜Fov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜Fov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示柜Fov) = value;
		}
	}

	public unsafe float 钩爪延迟合上时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪延迟合上时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪延迟合上时间) = value;
		}
	}

	public TSoftObjectPtr<ULevelSequence> 钩爪Seq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪Seq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪Seq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float 钩爪锁链缩放比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪锁链缩放比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪锁链缩放比例) = value;
		}
	}

	public unsafe float 钩爪复位时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪复位时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪复位时间) = value;
		}
	}

	public unsafe float 溶解时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_溶解时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_溶解时长) = value;
		}
	}

	public unsafe float 溶解半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_溶解半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_溶解半径) = value;
		}
	}

	public unsafe float 旋转阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转阻尼) = value;
		}
	}

	public unsafe float 平移阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平移阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平移阻尼) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> 倒计时屏幕特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_倒计时屏幕特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_倒计时屏幕特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> 钩爪松开按钮图标
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪松开按钮图标, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪松开按钮图标, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> 钩爪常态按钮图标
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪常态按钮图标, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪常态按钮图标, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> 钩爪抓取按钮图标
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪抓取按钮图标, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪抓取按钮图标, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UTexture> 投币按钮图标
	{
		get
		{
			return new TSoftObjectPtr<UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_投币按钮图标, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_投币按钮图标, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FVector 投出口特效偏移位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_投出口特效偏移位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_投出口特效偏移位置), value);
		}
	}

	public unsafe float 危险倒计时
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_危险倒计时);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_危险倒计时) = value;
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> 进度条安全
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_进度条安全, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_进度条安全, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULGUITexturePackerSpriteData> 进度条危险
	{
		get
		{
			return new TSoftObjectPtr<ULGUITexturePackerSpriteData>(((UnrealObject)this).NativePtr + __PropertyOffset_进度条危险, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_进度条危险, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> 常态灯光
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_常态灯光, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_常态灯光, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> 完成态灯光
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_完成态灯光, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_完成态灯光, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> 开启玩法灯光
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_开启玩法灯光, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_开启玩法灯光, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ULevelSequence> 玩法进行中灯光
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_玩法进行中灯光, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_玩法进行中灯光, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float 钩爪松开时恢复移动时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪松开时恢复移动时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_钩爪松开时恢复移动时间) = value;
		}
	}

	public TSoftObjectPtr<ULevelSequence> 阿布展示Seq
	{
		get
		{
			return new TSoftObjectPtr<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_阿布展示Seq, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_阿布展示Seq, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FVectorDouble 阿布展示播放位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_阿布展示播放位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_阿布展示播放位置), value);
		}
	}

	public unsafe float 黑幕淡入时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑幕淡入时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑幕淡入时间) = value;
		}
	}

	public unsafe float 黑幕淡出时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑幕淡出时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑幕淡出时间) = value;
		}
	}

	public unsafe float 黑幕持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑幕持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑幕持续时间) = value;
		}
	}

	public unsafe float 展示动画播放速率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示动画播放速率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_展示动画播放速率) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/DollGrab/BP_DollGrabMachineGlobalConfig.BP_DollGrabMachineGlobalConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DollGrabMachineGlobalConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DollGrabMachineGlobalConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DollGrabMachineGlobalConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
