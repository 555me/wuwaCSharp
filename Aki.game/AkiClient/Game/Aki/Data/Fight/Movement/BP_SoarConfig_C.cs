using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.Movement;

[UnrealObjectPath("/Game/Aki/Data/Fight/Movement/BP_SoarConfig.BP_SoarConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SoarConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Movement/BP_SoarConfig.BP_SoarConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_阻挡面角度极限最小值;

	internal static int __PropertyOffset_阻挡面角度极限最大值;

	internal static int __PropertyOffset_空气阻力面系数最小值;

	internal static int __PropertyOffset_空气阻力面系数最大值;

	internal static int __PropertyOffset_阻挡面最小值对应速度值;

	internal static int __PropertyOffset_满抬升输入时平衡速度向量;

	internal static int __PropertyOffset_满抬升输入判定阈值;

	internal static int __PropertyOffset_平衡用最小加速度;

	internal static int __PropertyOffset_平衡用最大加速度;

	internal static int __PropertyOffset_平衡使用最大值对应速度差;

	internal static int __PropertyOffset_满抬升输入平衡开启速度阈值;

	internal static int __PropertyOffset_非满抬升输入平衡速度值;

	internal static int __PropertyOffset_非满抬升输入平衡开启速度阈值;

	internal static int __PropertyOffset_阻挡面转速第一段线性;

	internal static int __PropertyOffset_阻挡面转速第二段比例;

	internal static int __PropertyOffset_面向转速第一段线性;

	internal static int __PropertyOffset_面向转速第二段比例;

	internal static int __PropertyOffset_阻挡面最大值对应速度值;

	internal static int __PropertyOffset_阻挡面最小角度;

	internal static int __PropertyOffset_阻挡面最大角度;

	internal static int __PropertyOffset_无输入时阻挡面转速;

	internal static int __PropertyOffset_空气阻力;

	internal static int __PropertyOffset_最大速度;

	internal static int __PropertyOffset_Boost阻挡面转速第一段线性;

	internal static int __PropertyOffset_Boost阻挡面转速第二段比例;

	internal static int __PropertyOffset_Boost加速度;

	internal static int __PropertyOffset_重力加速度;

	internal static int __PropertyOffset_撞墙结束时间;

	internal static int __PropertyOffset_风道最小速度;

	internal static int __PropertyOffset_风道最大加速度;

	internal static int __PropertyOffset_风道输入对应偏转;

	internal static int __PropertyOffset_风道中线拉回最小速对应距离;

	internal static int __PropertyOffset_风道中线拉回最大速对应距离;

	internal static int __PropertyOffset_风道中线拉回最小速度;

	internal static int __PropertyOffset_风道中线拉回最大速度;

	internal static int __PropertyOffset_风道无输入面向修正速度;

	internal static int __PropertyOffset_风道有输入面向修正速度;

	internal static int __PropertyOffset_风道转向第二段比例;

	internal static int __PropertyOffset_DebugDraw;

	public unsafe float 阻挡面角度极限最小值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面角度极限最小值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面角度极限最小值) = value;
		}
	}

	public unsafe float 阻挡面角度极限最大值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面角度极限最大值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面角度极限最大值) = value;
		}
	}

	public unsafe float 空气阻力面系数最小值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空气阻力面系数最小值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空气阻力面系数最小值) = value;
		}
	}

	public unsafe float 空气阻力面系数最大值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空气阻力面系数最大值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空气阻力面系数最大值) = value;
		}
	}

	public unsafe float 阻挡面最小值对应速度值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最小值对应速度值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最小值对应速度值) = value;
		}
	}

	public unsafe FVector 满抬升输入时平衡速度向量
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_满抬升输入时平衡速度向量));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_满抬升输入时平衡速度向量), value);
		}
	}

	public unsafe float 满抬升输入判定阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_满抬升输入判定阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_满抬升输入判定阈值) = value;
		}
	}

	public unsafe float 平衡用最小加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平衡用最小加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平衡用最小加速度) = value;
		}
	}

	public unsafe float 平衡用最大加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平衡用最大加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平衡用最大加速度) = value;
		}
	}

	public unsafe float 平衡使用最大值对应速度差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平衡使用最大值对应速度差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平衡使用最大值对应速度差) = value;
		}
	}

	public unsafe float 满抬升输入平衡开启速度阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_满抬升输入平衡开启速度阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_满抬升输入平衡开启速度阈值) = value;
		}
	}

	public unsafe float 非满抬升输入平衡速度值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_非满抬升输入平衡速度值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_非满抬升输入平衡速度值) = value;
		}
	}

	public unsafe float 非满抬升输入平衡开启速度阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_非满抬升输入平衡开启速度阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_非满抬升输入平衡开启速度阈值) = value;
		}
	}

	public unsafe float 阻挡面转速第一段线性
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面转速第一段线性);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面转速第一段线性) = value;
		}
	}

	public unsafe float 阻挡面转速第二段比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面转速第二段比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面转速第二段比例) = value;
		}
	}

	public unsafe float 面向转速第一段线性
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_面向转速第一段线性);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_面向转速第一段线性) = value;
		}
	}

	public unsafe float 面向转速第二段比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_面向转速第二段比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_面向转速第二段比例) = value;
		}
	}

	public unsafe float 阻挡面最大值对应速度值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最大值对应速度值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最大值对应速度值) = value;
		}
	}

	public unsafe float 阻挡面最小角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最小角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最小角度) = value;
		}
	}

	public unsafe float 阻挡面最大角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最大角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡面最大角度) = value;
		}
	}

	public unsafe float 无输入时阻挡面转速
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_无输入时阻挡面转速);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_无输入时阻挡面转速) = value;
		}
	}

	public unsafe float 空气阻力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空气阻力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_空气阻力) = value;
		}
	}

	public unsafe float 最大速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大速度) = value;
		}
	}

	public unsafe float Boost阻挡面转速第一段线性
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Boost阻挡面转速第一段线性);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Boost阻挡面转速第一段线性) = value;
		}
	}

	public unsafe float Boost阻挡面转速第二段比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Boost阻挡面转速第二段比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Boost阻挡面转速第二段比例) = value;
		}
	}

	public unsafe float Boost加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Boost加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Boost加速度) = value;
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

	public unsafe float 撞墙结束时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_撞墙结束时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_撞墙结束时间) = value;
		}
	}

	public unsafe float 风道最小速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道最小速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道最小速度) = value;
		}
	}

	public unsafe float 风道最大加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道最大加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道最大加速度) = value;
		}
	}

	public unsafe float 风道输入对应偏转
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道输入对应偏转);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道输入对应偏转) = value;
		}
	}

	public unsafe float 风道中线拉回最小速对应距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最小速对应距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最小速对应距离) = value;
		}
	}

	public unsafe float 风道中线拉回最大速对应距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最大速对应距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最大速对应距离) = value;
		}
	}

	public unsafe float 风道中线拉回最小速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最小速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最小速度) = value;
		}
	}

	public unsafe float 风道中线拉回最大速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最大速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道中线拉回最大速度) = value;
		}
	}

	public unsafe float 风道无输入面向修正速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道无输入面向修正速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道无输入面向修正速度) = value;
		}
	}

	public unsafe float 风道有输入面向修正速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道有输入面向修正速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道有输入面向修正速度) = value;
		}
	}

	public unsafe float 风道转向第二段比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道转向第二段比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_风道转向第二段比例) = value;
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

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Fight/Movement/BP_SoarConfig.BP_SoarConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SoarConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SoarConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SoarConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
