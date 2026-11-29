using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;

[UnrealObjectPath("/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/BP_CrowdAiConfig.BP_CrowdAiConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CrowdAiConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/BP_CrowdAiConfig.BP_CrowdAiConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_启用Navmesh贴地修正;

	internal static int __PropertyOffset_分组最大距离;

	internal static int __PropertyOffset_Boid种类配置;

	private TArray<BP_Struct_CrowdAiBoidConfig>? _Boid种类配置;

	internal static int __PropertyOffset_启用传送;

	internal static int __PropertyOffset_传送最小计数时间;

	internal static int __PropertyOffset_传送最大计数时间;

	internal static int __PropertyOffset_传送目标最大半径;

	internal static int __PropertyOffset_传送目标最小半径;

	internal static int __PropertyOffset_玩家移动半径;

	internal static int __PropertyOffset_玩家待机半径;

	internal static int __PropertyOffset_玩家半径变化时间;

	internal static int __PropertyOffset_启用跟随区域限制;

	internal static int __PropertyOffset_停驻最小目标距离;

	internal static int __PropertyOffset_触发传送最小垂直距离;

	internal static int __PropertyOffset_触发传送最小水平距离;

	internal static int __PropertyOffset_暂停传送最大水平速度;

	internal static int __PropertyOffset_最大尝试寻点次数;

	internal static int __PropertyOffset_跟随扇形区域夹角;

	internal static int __PropertyOffset_跟随扇形区域两边长度;

	internal static int __PropertyOffset_跟随扇形区域底边半长;

	internal static int __PropertyOffset_跟随扇形区域底边距离;

	internal static int __PropertyOffset_停驻计时时间;

	internal static int __PropertyOffset_停驻最大速度;

	internal static int __PropertyOffset_出生最大随机延迟时间;

	internal static int __PropertyOffset_销毁最大随机延迟时间;

	internal static int __PropertyOffset_组寻路间隔;

	public unsafe bool 启用Navmesh贴地修正
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用Navmesh贴地修正);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用Navmesh贴地修正) = value;
		}
	}

	public unsafe float 分组最大距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_分组最大距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_分组最大距离) = value;
		}
	}

	public TArray<BP_Struct_CrowdAiBoidConfig> Boid种类配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Boid种类配置 ?? (_Boid种类配置 = new TArray<BP_Struct_CrowdAiBoidConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_Boid种类配置, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<BP_Struct_CrowdAiBoidConfig>(Boid种类配置, value);
		}
	}

	public unsafe bool 启用传送
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用传送);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用传送) = value;
		}
	}

	public unsafe float 传送最小计数时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送最小计数时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送最小计数时间) = value;
		}
	}

	public unsafe float 传送最大计数时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送最大计数时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送最大计数时间) = value;
		}
	}

	public unsafe float 传送目标最大半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送目标最大半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送目标最大半径) = value;
		}
	}

	public unsafe float 传送目标最小半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送目标最小半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_传送目标最小半径) = value;
		}
	}

	public unsafe float 玩家移动半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_玩家移动半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_玩家移动半径) = value;
		}
	}

	public unsafe float 玩家待机半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_玩家待机半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_玩家待机半径) = value;
		}
	}

	public unsafe float 玩家半径变化时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_玩家半径变化时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_玩家半径变化时间) = value;
		}
	}

	public unsafe bool 启用跟随区域限制
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用跟随区域限制);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用跟随区域限制) = value;
		}
	}

	public unsafe float 停驻最小目标距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停驻最小目标距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停驻最小目标距离) = value;
		}
	}

	public unsafe float 触发传送最小垂直距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_触发传送最小垂直距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_触发传送最小垂直距离) = value;
		}
	}

	public unsafe float 触发传送最小水平距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_触发传送最小水平距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_触发传送最小水平距离) = value;
		}
	}

	public unsafe float 暂停传送最大水平速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_暂停传送最大水平速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_暂停传送最大水平速度) = value;
		}
	}

	public unsafe int 最大尝试寻点次数
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大尝试寻点次数);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大尝试寻点次数) = value;
		}
	}

	public unsafe float 跟随扇形区域夹角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域夹角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域夹角) = value;
		}
	}

	public unsafe float 跟随扇形区域两边长度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域两边长度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域两边长度) = value;
		}
	}

	public unsafe float 跟随扇形区域底边半长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域底边半长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域底边半长) = value;
		}
	}

	public unsafe float 跟随扇形区域底边距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域底边距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随扇形区域底边距离) = value;
		}
	}

	public unsafe float 停驻计时时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停驻计时时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停驻计时时间) = value;
		}
	}

	public unsafe float 停驻最大速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停驻最大速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停驻最大速度) = value;
		}
	}

	public unsafe float 出生最大随机延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生最大随机延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生最大随机延迟时间) = value;
		}
	}

	public unsafe float 销毁最大随机延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_销毁最大随机延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_销毁最大随机延迟时间) = value;
		}
	}

	public unsafe float 组寻路间隔
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_组寻路间隔);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_组寻路间隔) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/BP_CrowdAiConfig.BP_CrowdAiConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CrowdAiConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CrowdAiConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_CrowdAiConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
