using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.RailSlide;

[UnrealObjectPath("/Game/Aki/Data/Level/RailSlide/BP_RailSlideConfig.BP_RailSlideConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RailSlideConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/RailSlide/BP_RailSlideConfig.BP_RailSlideConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_初始速度;

	internal static int __PropertyOffset_基础目标速度;

	internal static int __PropertyOffset_基础加速度;

	internal static int __PropertyOffset_上坡目标速度;

	internal static int __PropertyOffset_上坡加速度;

	internal static int __PropertyOffset_下坡目标速度;

	internal static int __PropertyOffset_下坡加速度;

	internal static int __PropertyOffset_基础跳跃高度;

	internal static int __PropertyOffset_基础跳远倍率;

	internal static int __PropertyOffset_最大跳跃距离;

	internal static int __PropertyOffset_最大跳跃高度;

	internal static int __PropertyOffset_起跳加速度;

	internal static int __PropertyOffset_起跳加速度_卡提西亚;

	internal static int __PropertyOffset_倾斜输入插值;

	internal static int __PropertyOffset_最大倾斜角度;

	internal static int __PropertyOffset_初始进入轨道速度;

	internal static int __PropertyOffset_切换轨道CD;

	internal static int __PropertyOffset_切换轨道水平距离;

	internal static int __PropertyOffset_切换轨道垂直距离;

	internal static int __PropertyOffset_最大加速度角度;

	internal static int __PropertyOffset_起跳目标速度;

	internal static int __PropertyOffset_切换轨道基速度;

	internal static int __PropertyOffset_位移曲线;

	private SFloatCurve? _位移曲线;

	internal static int __PropertyOffset_位移曲线_卡提西亚;

	private SFloatCurve? _位移曲线_卡提西亚;

	internal static int __PropertyOffset_限制输入角度;

	internal static int __PropertyOffset_期间Tag;

	private FGameplayTagContainer? _期间Tag;

	internal static int __PropertyOffset_落地最大速度;

	internal static int __PropertyOffset_落地最小速度;

	internal static int __PropertyOffset_打断技能列表;

	private TArray<int>? _打断技能列表;

	internal static int __PropertyOffset_起跳时长;

	internal static int __PropertyOffset_起跳时长_卡提西亚;

	internal static int __PropertyOffset_落地时长;

	internal static int __PropertyOffset_落地时长_卡提西亚;

	internal static int __PropertyOffset_跳跃空中总时长;

	internal static int __PropertyOffset_DebugDraw;

	internal static int __PropertyOffset_前向基础跳跃高度;

	internal static int __PropertyOffset_前向基础跳远倍率;

	internal static int __PropertyOffset_前向最大跳跃距离;

	internal static int __PropertyOffset_前向最大跳跃高度;

	internal static int __PropertyOffset_前向起跳加速度;

	internal static int __PropertyOffset_前向起跳目标速度;

	internal static int __PropertyOffset_前向跳跃空中总时长;

	internal static int __PropertyOffset_前向起跳时长;

	internal static int __PropertyOffset_前向落地时长;

	internal static int __PropertyOffset_是否有落地动画;

	internal static int __PropertyOffset_是否启用定制动作;

	internal static int __PropertyOffset_DebugDraw_Control;

	internal static int __PropertyOffset_横向控制参数;

	internal static int __PropertyOffset_滑轨动画类型;

	internal static int __PropertyOffset_禁止重力方向倾斜;

	internal static int __PropertyOffset_禁止前后俯仰倾斜;

	public unsafe int 初始速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始速度) = value;
		}
	}

	public unsafe int 基础目标速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础目标速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础目标速度) = value;
		}
	}

	public unsafe int 基础加速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础加速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础加速度) = value;
		}
	}

	public unsafe int 上坡目标速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡目标速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡目标速度) = value;
		}
	}

	public unsafe int 上坡加速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡加速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_上坡加速度) = value;
		}
	}

	public unsafe int 下坡目标速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_下坡目标速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_下坡目标速度) = value;
		}
	}

	public unsafe int 下坡加速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_下坡加速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_下坡加速度) = value;
		}
	}

	public unsafe int 基础跳跃高度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础跳跃高度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础跳跃高度) = value;
		}
	}

	public unsafe float 基础跳远倍率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础跳远倍率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础跳远倍率) = value;
		}
	}

	public unsafe int 最大跳跃距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大跳跃距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大跳跃距离) = value;
		}
	}

	public unsafe int 最大跳跃高度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大跳跃高度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大跳跃高度) = value;
		}
	}

	public unsafe int 起跳加速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳加速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳加速度) = value;
		}
	}

	public unsafe int 起跳加速度_卡提西亚
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳加速度_卡提西亚);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳加速度_卡提西亚) = value;
		}
	}

	public unsafe float 倾斜输入插值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_倾斜输入插值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_倾斜输入插值) = value;
		}
	}

	public unsafe int 最大倾斜角度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大倾斜角度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大倾斜角度) = value;
		}
	}

	public unsafe int 初始进入轨道速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始进入轨道速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始进入轨道速度) = value;
		}
	}

	public unsafe int 切换轨道CD
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道CD);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道CD) = value;
		}
	}

	public unsafe int 切换轨道水平距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道水平距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道水平距离) = value;
		}
	}

	public unsafe int 切换轨道垂直距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道垂直距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道垂直距离) = value;
		}
	}

	public unsafe int 最大加速度角度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大加速度角度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大加速度角度) = value;
		}
	}

	public unsafe int 起跳目标速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳目标速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳目标速度) = value;
		}
	}

	public unsafe int 切换轨道基速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道基速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_切换轨道基速度) = value;
		}
	}

	public SFloatCurve 位移曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _位移曲线 ?? (_位移曲线 = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_位移曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_位移曲线, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SFloatCurve 位移曲线_卡提西亚
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _位移曲线_卡提西亚 ?? (_位移曲线_卡提西亚 = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_位移曲线_卡提西亚, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_位移曲线_卡提西亚, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int 限制输入角度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_限制输入角度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_限制输入角度) = value;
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

	public unsafe int 落地最大速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地最大速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地最大速度) = value;
		}
	}

	public unsafe int 落地最小速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地最小速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地最小速度) = value;
		}
	}

	public TArray<int> 打断技能列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _打断技能列表 ?? (_打断技能列表 = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_打断技能列表, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(打断技能列表, value);
		}
	}

	public unsafe int 起跳时长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳时长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳时长) = value;
		}
	}

	public unsafe int 起跳时长_卡提西亚
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳时长_卡提西亚);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跳时长_卡提西亚) = value;
		}
	}

	public unsafe int 落地时长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地时长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地时长) = value;
		}
	}

	public unsafe int 落地时长_卡提西亚
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地时长_卡提西亚);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_落地时长_卡提西亚) = value;
		}
	}

	public unsafe int 跳跃空中总时长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃空中总时长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃空中总时长) = value;
		}
	}

	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	public unsafe int 前向基础跳跃高度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向基础跳跃高度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向基础跳跃高度) = value;
		}
	}

	public unsafe float 前向基础跳远倍率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向基础跳远倍率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向基础跳远倍率) = value;
		}
	}

	public unsafe int 前向最大跳跃距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向最大跳跃距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向最大跳跃距离) = value;
		}
	}

	public unsafe int 前向最大跳跃高度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向最大跳跃高度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向最大跳跃高度) = value;
		}
	}

	public unsafe int 前向起跳加速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向起跳加速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向起跳加速度) = value;
		}
	}

	public unsafe int 前向起跳目标速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向起跳目标速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向起跳目标速度) = value;
		}
	}

	public unsafe int 前向跳跃空中总时长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向跳跃空中总时长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向跳跃空中总时长) = value;
		}
	}

	public unsafe int 前向起跳时长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向起跳时长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向起跳时长) = value;
		}
	}

	public unsafe int 前向落地时长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向落地时长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向落地时长) = value;
		}
	}

	public unsafe bool 是否有落地动画
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否有落地动画);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否有落地动画) = value;
		}
	}

	public unsafe bool 是否启用定制动作
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用定制动作);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用定制动作) = value;
		}
	}

	public unsafe bool DebugDraw_Control
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw_Control);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw_Control) = value;
		}
	}

	public unsafe SRailSlideControlConfig 横向控制参数
	{
		get
		{
			return *(SRailSlideControlConfig*)(((UnrealObject)this).NativePtr + __PropertyOffset_横向控制参数);
		}
		set
		{
			*(SRailSlideControlConfig*)(((UnrealObject)this).NativePtr + __PropertyOffset_横向控制参数) = value;
		}
	}

	public unsafe ERailSlideAnimType 滑轨动画类型
	{
		get
		{
			return (ERailSlideAnimType)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动画类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_滑轨动画类型) = (sbyte)(int)value;
		}
	}

	public unsafe bool 禁止重力方向倾斜
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁止重力方向倾斜);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁止重力方向倾斜) = value;
		}
	}

	public unsafe bool 禁止前后俯仰倾斜
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁止前后俯仰倾斜);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_禁止前后俯仰倾斜) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/RailSlide/BP_RailSlideConfig.BP_RailSlideConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RailSlideConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RailSlideConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_RailSlideConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
