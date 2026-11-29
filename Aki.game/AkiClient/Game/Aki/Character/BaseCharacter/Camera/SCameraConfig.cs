using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraConfig.SCameraConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraConfig.SCameraConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_是否重置默认配置;

	internal static int __PropertyOffset_是否重置镜头锁定;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_PC生效;

	internal static int __PropertyOffset_手机生效;

	internal static int __PropertyOffset_优先级;

	internal static int __PropertyOffset_淡入时间;

	internal static int __PropertyOffset_淡入曲线;

	private SBaseCurve? _淡入曲线;

	internal static int __PropertyOffset_淡出时间;

	internal static int __PropertyOffset_淡出曲线;

	private SBaseCurve? _淡出曲线;

	internal static int __PropertyOffset_启用自动镜头;

	internal static int __PropertyOffset_启用Modify镜头;

	internal static int __PropertyOffset_启用锁定镜头;

	internal static int __PropertyOffset_启用技能修正镜头;

	internal static int __PropertyOffset_启用移动自动镜头;

	internal static int __PropertyOffset_启用攀爬镜头;

	internal static int __PropertyOffset_启用潜水镜头;

	internal static int __PropertyOffset_锁定点名称;

	private TArray<string>? _锁定点名称;

	internal static int __PropertyOffset_基础;

	private TMap<TEnumAsByte<EFightCameraDefault>, float>? _基础;

	internal static int __PropertyOffset_技能修正;

	private TMap<TEnumAsByte<EFightCameraAdjust>, float>? _技能修正;

	internal static int __PropertyOffset_自动镜头;

	private TMap<TEnumAsByte<EFightCameraAuto>, float>? _自动镜头;

	internal static int __PropertyOffset_锁定镜头;

	private TMap<TEnumAsByte<EFightCameraFocus>, float>? _锁定镜头;

	internal static int __PropertyOffset_引导镜头;

	private TMap<TEnumAsByte<EFightCameraGuide>, float>? _引导镜头;

	internal static int __PropertyOffset_镜头输入;

	private TMap<TEnumAsByte<EFightCameraInput>, float>? _镜头输入;

	internal static int __PropertyOffset_Modify镜头;

	private TMap<TEnumAsByte<EFightCameraModify>, float>? _Modify镜头;

	internal static int __PropertyOffset_跑图镜头;

	private TMap<TEnumAsByte<EFightCameraExplore>, float>? _跑图镜头;

	internal static int __PropertyOffset_对话镜头;

	private TMap<TEnumAsByte<EFightCameraDialogue>, float>? _对话镜头;

	internal static int __PropertyOffset_攀爬镜头;

	private TMap<TEnumAsByte<EFightCameraClimb>, float>? _攀爬镜头;

	internal static int __PropertyOffset_移动自动镜头;

	private TMap<TEnumAsByte<EFightCameraSidestep>, float>? _移动自动镜头;

	internal static int __PropertyOffset_载具镜头;

	private TMap<TEnumAsByte<EFightCameraVehicle>, float>? _载具镜头;

	internal static int __PropertyOffset_潜水镜头;

	private TMap<TEnumAsByte<EFightCameraDive>, float>? _潜水镜头;

	internal static int __PropertyOffset_是否开启主镜头缓入缓出;

	internal static int __PropertyOffset_基础曲线配置;

	private TMap<TEnumAsByte<EFightCameraDefault>, SBaseCurve>? _基础曲线配置;

	internal static int __PropertyOffset_技能修正曲线配置;

	private TMap<TEnumAsByte<EFightCameraAdjust>, SBaseCurve>? _技能修正曲线配置;

	internal static int __PropertyOffset_自动镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraAuto>, SBaseCurve>? _自动镜头曲线配置;

	internal static int __PropertyOffset_锁定镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraFocus>, SBaseCurve>? _锁定镜头曲线配置;

	internal static int __PropertyOffset_镜头输入曲线配置;

	private TMap<TEnumAsByte<EFightCameraInput>, SBaseCurve>? _镜头输入曲线配置;

	internal static int __PropertyOffset_Modify镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraModify>, SBaseCurve>? _Modify镜头曲线配置;

	internal static int __PropertyOffset_引导镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraGuide>, SBaseCurve>? _引导镜头曲线配置;

	internal static int __PropertyOffset_跑图镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraExplore>, SBaseCurve>? _跑图镜头曲线配置;

	internal static int __PropertyOffset_对话镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraDialogue>, SBaseCurve>? _对话镜头曲线配置;

	internal static int __PropertyOffset_攀爬镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraClimb>, SBaseCurve>? _攀爬镜头曲线配置;

	internal static int __PropertyOffset_移动自动镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraSidestep>, SBaseCurve>? _移动自动镜头曲线配置;

	internal static int __PropertyOffset_载具镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraVehicle>, SBaseCurve>? _载具镜头曲线配置;

	internal static int __PropertyOffset_潜水镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraDive>, SBaseCurve>? _潜水镜头曲线配置;

	internal static int __PropertyOffset_是否独立过渡时间;

	internal static int __PropertyOffset_主控角色骨骼;

	internal static int __PropertyOffset_主控角色骨骼覆盖方式;

	internal static int __PropertyOffset_镜头重力;

	private TMap<TEnumAsByte<EFightCameraGravity>, float>? _镜头重力;

	public unsafe TEnumAsByte<EFightCameraType> Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFightCameraType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public unsafe bool 是否重置默认配置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否重置默认配置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否重置默认配置) = value;
		}
	}

	public unsafe bool 是否重置镜头锁定
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否重置镜头锁定);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否重置镜头锁定) = value;
		}
	}

	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	public unsafe bool PC生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PC生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PC生效) = value;
		}
	}

	public unsafe bool 手机生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_手机生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_手机生效) = value;
		}
	}

	public unsafe int 优先级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_优先级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_优先级) = value;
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

	public SBaseCurve 淡入曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _淡入曲线 ?? (_淡入曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_淡入曲线, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_淡入曲线, ((UnrealObject)value).NativePtr, 1, false);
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

	public SBaseCurve 淡出曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _淡出曲线 ?? (_淡出曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_淡出曲线, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_淡出曲线, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 启用自动镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用自动镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用自动镜头) = value;
		}
	}

	public unsafe bool 启用Modify镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用Modify镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用Modify镜头) = value;
		}
	}

	public unsafe bool 启用锁定镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用锁定镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用锁定镜头) = value;
		}
	}

	public unsafe bool 启用技能修正镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用技能修正镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用技能修正镜头) = value;
		}
	}

	public unsafe bool 启用移动自动镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用移动自动镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用移动自动镜头) = value;
		}
	}

	public unsafe bool 启用攀爬镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用攀爬镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用攀爬镜头) = value;
		}
	}

	public unsafe bool 启用潜水镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用潜水镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用潜水镜头) = value;
		}
	}

	public TArray<string> 锁定点名称
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _锁定点名称 ?? (_锁定点名称 = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_锁定点名称, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(锁定点名称, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDefault>, float> 基础
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _基础 ?? (_基础 = new TMap<TEnumAsByte<EFightCameraDefault>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_基础, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDefault>, float>(基础, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAdjust>, float> 技能修正
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _技能修正 ?? (_技能修正 = new TMap<TEnumAsByte<EFightCameraAdjust>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_技能修正, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAdjust>, float>(技能修正, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAuto>, float> 自动镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _自动镜头 ?? (_自动镜头 = new TMap<TEnumAsByte<EFightCameraAuto>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAuto>, float>(自动镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraFocus>, float> 锁定镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _锁定镜头 ?? (_锁定镜头 = new TMap<TEnumAsByte<EFightCameraFocus>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraFocus>, float>(锁定镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGuide>, float> 引导镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _引导镜头 ?? (_引导镜头 = new TMap<TEnumAsByte<EFightCameraGuide>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_引导镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGuide>, float>(引导镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraInput>, float> 镜头输入
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头输入 ?? (_镜头输入 = new TMap<TEnumAsByte<EFightCameraInput>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头输入, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraInput>, float>(镜头输入, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraModify>, float> Modify镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Modify镜头 ?? (_Modify镜头 = new TMap<TEnumAsByte<EFightCameraModify>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_Modify镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraModify>, float>(Modify镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraExplore>, float> 跑图镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跑图镜头 ?? (_跑图镜头 = new TMap<TEnumAsByte<EFightCameraExplore>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_跑图镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraExplore>, float>(跑图镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDialogue>, float> 对话镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _对话镜头 ?? (_对话镜头 = new TMap<TEnumAsByte<EFightCameraDialogue>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_对话镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDialogue>, float>(对话镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraClimb>, float> 攀爬镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _攀爬镜头 ?? (_攀爬镜头 = new TMap<TEnumAsByte<EFightCameraClimb>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_攀爬镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraClimb>, float>(攀爬镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraSidestep>, float> 移动自动镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _移动自动镜头 ?? (_移动自动镜头 = new TMap<TEnumAsByte<EFightCameraSidestep>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_移动自动镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraSidestep>, float>(移动自动镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraVehicle>, float> 载具镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _载具镜头 ?? (_载具镜头 = new TMap<TEnumAsByte<EFightCameraVehicle>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_载具镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraVehicle>, float>(载具镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDive>, float> 潜水镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _潜水镜头 ?? (_潜水镜头 = new TMap<TEnumAsByte<EFightCameraDive>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_潜水镜头, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDive>, float>(潜水镜头, value);
		}
	}

	public unsafe bool 是否开启主镜头缓入缓出
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否开启主镜头缓入缓出);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否开启主镜头缓入缓出) = value;
		}
	}

	public TMap<TEnumAsByte<EFightCameraDefault>, SBaseCurve> 基础曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _基础曲线配置 ?? (_基础曲线配置 = new TMap<TEnumAsByte<EFightCameraDefault>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_基础曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDefault>, SBaseCurve>(基础曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAdjust>, SBaseCurve> 技能修正曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _技能修正曲线配置 ?? (_技能修正曲线配置 = new TMap<TEnumAsByte<EFightCameraAdjust>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_技能修正曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAdjust>, SBaseCurve>(技能修正曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAuto>, SBaseCurve> 自动镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _自动镜头曲线配置 ?? (_自动镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraAuto>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAuto>, SBaseCurve>(自动镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraFocus>, SBaseCurve> 锁定镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _锁定镜头曲线配置 ?? (_锁定镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraFocus>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraFocus>, SBaseCurve>(锁定镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraInput>, SBaseCurve> 镜头输入曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头输入曲线配置 ?? (_镜头输入曲线配置 = new TMap<TEnumAsByte<EFightCameraInput>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头输入曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraInput>, SBaseCurve>(镜头输入曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraModify>, SBaseCurve> Modify镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Modify镜头曲线配置 ?? (_Modify镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraModify>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_Modify镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraModify>, SBaseCurve>(Modify镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGuide>, SBaseCurve> 引导镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _引导镜头曲线配置 ?? (_引导镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraGuide>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_引导镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGuide>, SBaseCurve>(引导镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraExplore>, SBaseCurve> 跑图镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跑图镜头曲线配置 ?? (_跑图镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraExplore>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_跑图镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraExplore>, SBaseCurve>(跑图镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDialogue>, SBaseCurve> 对话镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _对话镜头曲线配置 ?? (_对话镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraDialogue>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_对话镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDialogue>, SBaseCurve>(对话镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraClimb>, SBaseCurve> 攀爬镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _攀爬镜头曲线配置 ?? (_攀爬镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraClimb>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_攀爬镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraClimb>, SBaseCurve>(攀爬镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraSidestep>, SBaseCurve> 移动自动镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _移动自动镜头曲线配置 ?? (_移动自动镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraSidestep>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_移动自动镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraSidestep>, SBaseCurve>(移动自动镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraVehicle>, SBaseCurve> 载具镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _载具镜头曲线配置 ?? (_载具镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraVehicle>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_载具镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraVehicle>, SBaseCurve>(载具镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDive>, SBaseCurve> 潜水镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _潜水镜头曲线配置 ?? (_潜水镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraDive>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_潜水镜头曲线配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDive>, SBaseCurve>(潜水镜头曲线配置, value);
		}
	}

	public unsafe bool 是否独立过渡时间
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否独立过渡时间);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否独立过渡时间) = value;
		}
	}

	public unsafe FName 主控角色骨骼
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_主控角色骨骼));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_主控角色骨骼), value);
		}
	}

	public unsafe TEnumAsByte<EFightCameraSocketOverrideType> 主控角色骨骼覆盖方式
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFightCameraSocketOverrideType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_主控角色骨骼覆盖方式));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_主控角色骨骼覆盖方式), value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGravity>, float> 镜头重力
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头重力 ?? (_镜头重力 = new TMap<TEnumAsByte<EFightCameraGravity>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头重力, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGravity>, float>(镜头重力, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraConfig.SCameraConfig", ref _ScriptStructPtr));
	}

	public SCameraConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraConfig(Pointer, MemoryOwner);
	}
}
