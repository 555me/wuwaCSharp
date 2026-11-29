using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Vehicle;

[UnrealObjectPath("/Game/Aki/Data/Level/Vehicle/BP_GongduolaConfig.BP_GongduolaConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_GongduolaConfig_C : BP_VehicleConfig_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/Data/Level/Vehicle/BP_GongduolaConfig.BP_GongduolaConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_前进最大移动速度;

	internal static int __PropertyOffset_常态后退最大移动速度;

	internal static int __PropertyOffset_常态前进加速度;

	internal static int __PropertyOffset_常态后退加速度;

	internal static int __PropertyOffset_常态刹车加速度;

	internal static int __PropertyOffset_常态最小加速度;

	internal static int __PropertyOffset_常态最大转向加速度;

	internal static int __PropertyOffset_常态最小转向加速度;

	internal static int __PropertyOffset_常态转向公式角度修正系数;

	internal static int __PropertyOffset_常态转向公式速度修正系数;

	internal static int __PropertyOffset_常态转向公式最终修正系数;

	internal static int __PropertyOffset_常态径向运动摩擦力;

	internal static int __PropertyOffset_常态横向运动摩擦力;

	internal static int __PropertyOffset_常态最大转向速度;

	internal static int __PropertyOffset_常态转向摩擦力系数;

	internal static int __PropertyOffset_常态转向静止摩擦力;

	internal static int __PropertyOffset_冲刺超限持续时间;

	internal static int __PropertyOffset_冲刺超限移动速度;

	internal static int __PropertyOffset_冲刺最大移动速度;

	internal static int __PropertyOffset_冲刺后退最大移动速度;

	internal static int __PropertyOffset_冲刺停止速度;

	internal static int __PropertyOffset_冲刺前进加速度;

	internal static int __PropertyOffset_冲刺刹车加速度;

	internal static int __PropertyOffset_冲刺后退加速度;

	internal static int __PropertyOffset_冲刺最小加速度;

	internal static int __PropertyOffset_冲刺最大转向加速度;

	internal static int __PropertyOffset_冲刺最小转向加速度;

	internal static int __PropertyOffset_冲刺转向公式角度修正系数;

	internal static int __PropertyOffset_冲刺转向公式速度修正系数;

	internal static int __PropertyOffset_冲刺转向公式最终修正系数;

	internal static int __PropertyOffset_冲刺径向运动摩擦力;

	internal static int __PropertyOffset_冲刺横向运动摩擦力;

	internal static int __PropertyOffset_冲刺最大转向速度;

	internal static int __PropertyOffset_冲刺转向摩擦力系数;

	internal static int __PropertyOffset_冲刺转向静止摩擦力;

	internal static int __PropertyOffset_超出最大速度时的额外摩擦力;

	internal static int __PropertyOffset_冲刺固定前向输入时间;

	internal static int __PropertyOffset_最大上浮速度;

	internal static int __PropertyOffset_浮力平衡位置;

	internal static int __PropertyOffset_搁浅位置;

	internal static int __PropertyOffset_漂浮阻力系数;

	internal static int __PropertyOffset_转动惯量;

	internal static int __PropertyOffset_速度冲击力系数;

	internal static int __PropertyOffset_旋转冲击力系数;

	internal static int __PropertyOffset_常态转向强制前向输入系数;

	internal static int __PropertyOffset_冲刺转向强制前向输入系数;

	internal static int __PropertyOffset_常态最大前后输入阈值;

	internal static int __PropertyOffset_常态最大左右输入阈值;

	internal static int __PropertyOffset_冲刺最大前后输入阈值;

	internal static int __PropertyOffset_冲刺最大左右输入阈值;

	internal static int __PropertyOffset_冲刺持续时间;

	internal static int __PropertyOffset_冲刺冷却时间;

	internal static int __PropertyOffset_冲刺最大使用次数;

	internal static int __PropertyOffset_前向转弯最小X输入;

	internal static int __PropertyOffset_后向转向最大X输入;

	public unsafe float 前进最大移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前进最大移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前进最大移动速度) = value;
		}
	}

	public unsafe float 常态后退最大移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态后退最大移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态后退最大移动速度) = value;
		}
	}

	public unsafe float 常态前进加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态前进加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态前进加速度) = value;
		}
	}

	public unsafe float 常态后退加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态后退加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态后退加速度) = value;
		}
	}

	public unsafe float 常态刹车加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态刹车加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态刹车加速度) = value;
		}
	}

	public unsafe float 常态最小加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最小加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最小加速度) = value;
		}
	}

	public unsafe float 常态最大转向加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大转向加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大转向加速度) = value;
		}
	}

	public unsafe float 常态最小转向加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最小转向加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最小转向加速度) = value;
		}
	}

	public unsafe float 常态转向公式角度修正系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向公式角度修正系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向公式角度修正系数) = value;
		}
	}

	public unsafe float 常态转向公式速度修正系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向公式速度修正系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向公式速度修正系数) = value;
		}
	}

	public unsafe float 常态转向公式最终修正系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向公式最终修正系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向公式最终修正系数) = value;
		}
	}

	public unsafe float 常态径向运动摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态径向运动摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态径向运动摩擦力) = value;
		}
	}

	public unsafe float 常态横向运动摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态横向运动摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态横向运动摩擦力) = value;
		}
	}

	public unsafe float 常态最大转向速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大转向速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大转向速度) = value;
		}
	}

	public unsafe float 常态转向摩擦力系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向摩擦力系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向摩擦力系数) = value;
		}
	}

	public unsafe float 常态转向静止摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向静止摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向静止摩擦力) = value;
		}
	}

	public unsafe float 冲刺超限持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺超限持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺超限持续时间) = value;
		}
	}

	public unsafe float 冲刺超限移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺超限移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺超限移动速度) = value;
		}
	}

	public unsafe float 冲刺最大移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大移动速度) = value;
		}
	}

	public unsafe float 冲刺后退最大移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺后退最大移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺后退最大移动速度) = value;
		}
	}

	public unsafe float 冲刺停止速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺停止速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺停止速度) = value;
		}
	}

	public unsafe float 冲刺前进加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺前进加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺前进加速度) = value;
		}
	}

	public unsafe float 冲刺刹车加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺刹车加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺刹车加速度) = value;
		}
	}

	public unsafe float 冲刺后退加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺后退加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺后退加速度) = value;
		}
	}

	public unsafe float 冲刺最小加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最小加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最小加速度) = value;
		}
	}

	public unsafe float 冲刺最大转向加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大转向加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大转向加速度) = value;
		}
	}

	public unsafe float 冲刺最小转向加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最小转向加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最小转向加速度) = value;
		}
	}

	public unsafe float 冲刺转向公式角度修正系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向公式角度修正系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向公式角度修正系数) = value;
		}
	}

	public unsafe float 冲刺转向公式速度修正系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向公式速度修正系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向公式速度修正系数) = value;
		}
	}

	public unsafe float 冲刺转向公式最终修正系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向公式最终修正系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向公式最终修正系数) = value;
		}
	}

	public unsafe float 冲刺径向运动摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺径向运动摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺径向运动摩擦力) = value;
		}
	}

	public unsafe float 冲刺横向运动摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺横向运动摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺横向运动摩擦力) = value;
		}
	}

	public unsafe float 冲刺最大转向速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大转向速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大转向速度) = value;
		}
	}

	public unsafe float 冲刺转向摩擦力系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向摩擦力系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向摩擦力系数) = value;
		}
	}

	public unsafe float 冲刺转向静止摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向静止摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向静止摩擦力) = value;
		}
	}

	public unsafe float 超出最大速度时的额外摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_超出最大速度时的额外摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_超出最大速度时的额外摩擦力) = value;
		}
	}

	public unsafe float 冲刺固定前向输入时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺固定前向输入时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺固定前向输入时间) = value;
		}
	}

	public unsafe float 最大上浮速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大上浮速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大上浮速度) = value;
		}
	}

	public unsafe float 浮力平衡位置
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_浮力平衡位置);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_浮力平衡位置) = value;
		}
	}

	public unsafe float 搁浅位置
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_搁浅位置);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_搁浅位置) = value;
		}
	}

	public unsafe float 漂浮阻力系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_漂浮阻力系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_漂浮阻力系数) = value;
		}
	}

	public unsafe float 转动惯量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_转动惯量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_转动惯量) = value;
		}
	}

	public unsafe float 速度冲击力系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度冲击力系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度冲击力系数) = value;
		}
	}

	public unsafe float 旋转冲击力系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转冲击力系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转冲击力系数) = value;
		}
	}

	public unsafe float 常态转向强制前向输入系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向强制前向输入系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态转向强制前向输入系数) = value;
		}
	}

	public unsafe float 冲刺转向强制前向输入系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向强制前向输入系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺转向强制前向输入系数) = value;
		}
	}

	public unsafe float 常态最大前后输入阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大前后输入阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大前后输入阈值) = value;
		}
	}

	public unsafe float 常态最大左右输入阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大左右输入阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_常态最大左右输入阈值) = value;
		}
	}

	public unsafe float 冲刺最大前后输入阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大前后输入阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大前后输入阈值) = value;
		}
	}

	public unsafe float 冲刺最大左右输入阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大左右输入阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大左右输入阈值) = value;
		}
	}

	public unsafe float 冲刺持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺持续时间) = value;
		}
	}

	public unsafe float 冲刺冷却时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺冷却时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺冷却时间) = value;
		}
	}

	public unsafe int 冲刺最大使用次数
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大使用次数);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺最大使用次数) = value;
		}
	}

	public unsafe float 前向转弯最小X输入
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向转弯最小X输入);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_前向转弯最小X输入) = value;
		}
	}

	public unsafe float 后向转向最大X输入
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_后向转向最大X输入);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_后向转向最大X输入) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Vehicle/BP_GongduolaConfig.BP_GongduolaConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_GongduolaConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_GongduolaConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_GongduolaConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
