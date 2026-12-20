using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera;

[UnrealObjectPath("/Game/Aki/Data/Camera/BP_FightCameraConfig.BP_FightCameraConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FightCameraConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/BP_FightCameraConfig.BP_FightCameraConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_基础;

	private TMap<TEnumAsByte<EFightCameraDefault>, float>? _基础;

	internal static int __PropertyOffset_基础曲线配置;

	private TMap<TEnumAsByte<EFightCameraDefault>, SBaseCurve>? _基础曲线配置;

	internal static int __PropertyOffset_技能修正;

	private TMap<TEnumAsByte<EFightCameraAdjust>, float>? _技能修正;

	internal static int __PropertyOffset_技能修正曲线配置;

	private TMap<TEnumAsByte<EFightCameraAdjust>, SBaseCurve>? _技能修正曲线配置;

	internal static int __PropertyOffset_自动镜头;

	private TMap<TEnumAsByte<EFightCameraAuto>, float>? _自动镜头;

	internal static int __PropertyOffset_自动镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraAuto>, SBaseCurve>? _自动镜头曲线配置;

	internal static int __PropertyOffset_锁定镜头;

	private TMap<TEnumAsByte<EFightCameraFocus>, float>? _锁定镜头;

	internal static int __PropertyOffset_锁定镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraFocus>, SBaseCurve>? _锁定镜头曲线配置;

	internal static int __PropertyOffset_镜头输入;

	private TMap<TEnumAsByte<EFightCameraInput>, float>? _镜头输入;

	internal static int __PropertyOffset_镜头输入曲线配置;

	private TMap<TEnumAsByte<EFightCameraInput>, SBaseCurve>? _镜头输入曲线配置;

	internal static int __PropertyOffset_Modify镜头;

	private TMap<TEnumAsByte<EFightCameraModify>, float>? _Modify镜头;

	internal static int __PropertyOffset_Modify镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraModify>, SBaseCurve>? _Modify镜头曲线配置;

	internal static int __PropertyOffset_引导镜头;

	private TMap<TEnumAsByte<EFightCameraGuide>, float>? _引导镜头;

	internal static int __PropertyOffset_引导镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraGuide>, SBaseCurve>? _引导镜头曲线配置;

	internal static int __PropertyOffset_跑图镜头;

	private TMap<TEnumAsByte<EFightCameraExplore>, float>? _跑图镜头;

	internal static int __PropertyOffset_跑图镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraExplore>, SBaseCurve>? _跑图镜头曲线配置;

	internal static int __PropertyOffset_对话镜头;

	private TMap<TEnumAsByte<EFightCameraDialogue>, float>? _对话镜头;

	internal static int __PropertyOffset_对话镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraDialogue>, SBaseCurve>? _对话镜头曲线配置;

	internal static int __PropertyOffset_攀爬镜头;

	private TMap<TEnumAsByte<EFightCameraClimb>, float>? _攀爬镜头;

	internal static int __PropertyOffset_攀爬镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraClimb>, SBaseCurve>? _攀爬镜头曲线配置;

	internal static int __PropertyOffset_移动自动镜头;

	private TMap<TEnumAsByte<EFightCameraSidestep>, float>? _移动自动镜头;

	internal static int __PropertyOffset_移动自动镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraSidestep>, SBaseCurve>? _移动自动镜头曲线配置;

	internal static int __PropertyOffset_钩锁镜头;

	private TMap<TEnumAsByte<EFightCameraHook>, float>? _钩锁镜头;

	internal static int __PropertyOffset_钩锁镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraHook>, SBaseCurve>? _钩锁镜头曲线配置;

	internal static int __PropertyOffset_载具镜头;

	private TMap<TEnumAsByte<EFightCameraVehicle>, float>? _载具镜头;

	internal static int __PropertyOffset_载具镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraVehicle>, SBaseCurve>? _载具镜头曲线配置;

	internal static int __PropertyOffset_结算镜头;

	private SSettlementCamera? _结算镜头;

	internal static int __PropertyOffset_镜头重力;

	private TMap<TEnumAsByte<EFightCameraGravity>, float>? _镜头重力;

	internal static int __PropertyOffset_镜头重力曲线配置;

	private TMap<TEnumAsByte<EFightCameraGravity>, SBaseCurve>? _镜头重力曲线配置;

	internal static int __PropertyOffset_潜水镜头;

	private TMap<TEnumAsByte<EFightCameraDive>, float>? _潜水镜头;

	internal static int __PropertyOffset_潜水镜头曲线配置;

	private TMap<TEnumAsByte<EFightCameraDive>, SBaseCurve>? _潜水镜头曲线配置;

	public TMap<TEnumAsByte<EFightCameraDefault>, float> 基础
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _基础 ?? (_基础 = new TMap<TEnumAsByte<EFightCameraDefault>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_基础, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDefault>, float>(基础, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDefault>, SBaseCurve> 基础曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _基础曲线配置 ?? (_基础曲线配置 = new TMap<TEnumAsByte<EFightCameraDefault>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_基础曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDefault>, SBaseCurve>(基础曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAdjust>, float> 技能修正
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _技能修正 ?? (_技能修正 = new TMap<TEnumAsByte<EFightCameraAdjust>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_技能修正, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAdjust>, float>(技能修正, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAdjust>, SBaseCurve> 技能修正曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _技能修正曲线配置 ?? (_技能修正曲线配置 = new TMap<TEnumAsByte<EFightCameraAdjust>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_技能修正曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAdjust>, SBaseCurve>(技能修正曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAuto>, float> 自动镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _自动镜头 ?? (_自动镜头 = new TMap<TEnumAsByte<EFightCameraAuto>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAuto>, float>(自动镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraAuto>, SBaseCurve> 自动镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _自动镜头曲线配置 ?? (_自动镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraAuto>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_自动镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraAuto>, SBaseCurve>(自动镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraFocus>, float> 锁定镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _锁定镜头 ?? (_锁定镜头 = new TMap<TEnumAsByte<EFightCameraFocus>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraFocus>, float>(锁定镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraFocus>, SBaseCurve> 锁定镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _锁定镜头曲线配置 ?? (_锁定镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraFocus>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_锁定镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraFocus>, SBaseCurve>(锁定镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraInput>, float> 镜头输入
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头输入 ?? (_镜头输入 = new TMap<TEnumAsByte<EFightCameraInput>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头输入, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraInput>, float>(镜头输入, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraInput>, SBaseCurve> 镜头输入曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头输入曲线配置 ?? (_镜头输入曲线配置 = new TMap<TEnumAsByte<EFightCameraInput>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头输入曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraInput>, SBaseCurve>(镜头输入曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraModify>, float> Modify镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Modify镜头 ?? (_Modify镜头 = new TMap<TEnumAsByte<EFightCameraModify>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_Modify镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraModify>, float>(Modify镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraModify>, SBaseCurve> Modify镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Modify镜头曲线配置 ?? (_Modify镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraModify>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_Modify镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraModify>, SBaseCurve>(Modify镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGuide>, float> 引导镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _引导镜头 ?? (_引导镜头 = new TMap<TEnumAsByte<EFightCameraGuide>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_引导镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGuide>, float>(引导镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGuide>, SBaseCurve> 引导镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _引导镜头曲线配置 ?? (_引导镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraGuide>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_引导镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGuide>, SBaseCurve>(引导镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraExplore>, float> 跑图镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跑图镜头 ?? (_跑图镜头 = new TMap<TEnumAsByte<EFightCameraExplore>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_跑图镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraExplore>, float>(跑图镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraExplore>, SBaseCurve> 跑图镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跑图镜头曲线配置 ?? (_跑图镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraExplore>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_跑图镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraExplore>, SBaseCurve>(跑图镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDialogue>, float> 对话镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _对话镜头 ?? (_对话镜头 = new TMap<TEnumAsByte<EFightCameraDialogue>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_对话镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDialogue>, float>(对话镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDialogue>, SBaseCurve> 对话镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _对话镜头曲线配置 ?? (_对话镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraDialogue>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_对话镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDialogue>, SBaseCurve>(对话镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraClimb>, float> 攀爬镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _攀爬镜头 ?? (_攀爬镜头 = new TMap<TEnumAsByte<EFightCameraClimb>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_攀爬镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraClimb>, float>(攀爬镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraClimb>, SBaseCurve> 攀爬镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _攀爬镜头曲线配置 ?? (_攀爬镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraClimb>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_攀爬镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraClimb>, SBaseCurve>(攀爬镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraSidestep>, float> 移动自动镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _移动自动镜头 ?? (_移动自动镜头 = new TMap<TEnumAsByte<EFightCameraSidestep>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_移动自动镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraSidestep>, float>(移动自动镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraSidestep>, SBaseCurve> 移动自动镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _移动自动镜头曲线配置 ?? (_移动自动镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraSidestep>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_移动自动镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraSidestep>, SBaseCurve>(移动自动镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraHook>, float> 钩锁镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _钩锁镜头 ?? (_钩锁镜头 = new TMap<TEnumAsByte<EFightCameraHook>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_钩锁镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraHook>, float>(钩锁镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraHook>, SBaseCurve> 钩锁镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _钩锁镜头曲线配置 ?? (_钩锁镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraHook>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_钩锁镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraHook>, SBaseCurve>(钩锁镜头曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraVehicle>, float> 载具镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _载具镜头 ?? (_载具镜头 = new TMap<TEnumAsByte<EFightCameraVehicle>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_载具镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraVehicle>, float>(载具镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraVehicle>, SBaseCurve> 载具镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _载具镜头曲线配置 ?? (_载具镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraVehicle>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_载具镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraVehicle>, SBaseCurve>(载具镜头曲线配置, value);
		}
	}

	public SSettlementCamera 结算镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _结算镜头 ?? (_结算镜头 = new SSettlementCamera(((UnrealObject)this).NativePtr + __PropertyOffset_结算镜头, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSettlementCamera.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_结算镜头, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGravity>, float> 镜头重力
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头重力 ?? (_镜头重力 = new TMap<TEnumAsByte<EFightCameraGravity>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头重力, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGravity>, float>(镜头重力, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraGravity>, SBaseCurve> 镜头重力曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _镜头重力曲线配置 ?? (_镜头重力曲线配置 = new TMap<TEnumAsByte<EFightCameraGravity>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_镜头重力曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraGravity>, SBaseCurve>(镜头重力曲线配置, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDive>, float> 潜水镜头
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _潜水镜头 ?? (_潜水镜头 = new TMap<TEnumAsByte<EFightCameraDive>, float>(((UnrealObject)this).NativePtr + __PropertyOffset_潜水镜头, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDive>, float>(潜水镜头, value);
		}
	}

	public TMap<TEnumAsByte<EFightCameraDive>, SBaseCurve> 潜水镜头曲线配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _潜水镜头曲线配置 ?? (_潜水镜头曲线配置 = new TMap<TEnumAsByte<EFightCameraDive>, SBaseCurve>(((UnrealObject)this).NativePtr + __PropertyOffset_潜水镜头曲线配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EFightCameraDive>, SBaseCurve>(潜水镜头曲线配置, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/BP_FightCameraConfig.BP_FightCameraConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FightCameraConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FightCameraConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_FightCameraConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
