using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;

[UnrealObjectPath("/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/BP_Struct_CrowdAiBoidConfig.BP_Struct_CrowdAiBoidConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Struct_CrowdAiBoidConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/BP_Struct_CrowdAiBoidConfig.BP_Struct_CrowdAiBoidConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_半径;

	internal static int __PropertyOffset_半高;

	internal static int __PropertyOffset_相对变换;

	internal static int __PropertyOffset_最大速度;

	internal static int __PropertyOffset_最大加速度;

	internal static int __PropertyOffset_移动半径缩放系数;

	internal static int __PropertyOffset_地面转向摩擦力;

	internal static int __PropertyOffset_转向插值速度;

	internal static int __PropertyOffset_移动表现阈值速度;

	internal static int __PropertyOffset_待机表现阈值速度;

	internal static int __PropertyOffset_斥力额外半径;

	internal static int __PropertyOffset_移动斥力额外半径缩放系数;

	internal static int __PropertyOffset_临近目标减速距离;

	internal static int __PropertyOffset_边界空气墙距离;

	internal static int __PropertyOffset_额外探测距离;

	internal static int __PropertyOffset_待机表演最小冷却时间;

	internal static int __PropertyOffset_待机表演最大冷却时间;

	internal static int __PropertyOffset_待机表演最大比例;

	internal static int __PropertyOffset_状态配置;

	private TMap<int, EKuroCrowdAiBoidAnimState>? _状态配置;

	internal static int __PropertyOffset_动画配置;

	private TArray<FKuroCrowdAiAnimSequenceConfig>? _动画配置;

	internal static int __PropertyOffset_材质贴图DA配置;

	private TMap<UKuroMaterialControllerDataAsset, int>? _材质贴图DA配置;

	internal static int __PropertyOffset_GpuNpcDa;

	public unsafe float 半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_半径) = value;
		}
	}

	public unsafe float 半高
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_半高);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_半高) = value;
		}
	}

	public unsafe FTransform 相对变换
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相对变换));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_相对变换), value);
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

	public unsafe float 最大加速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大加速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大加速度) = value;
		}
	}

	public unsafe float 移动半径缩放系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动半径缩放系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动半径缩放系数) = value;
		}
	}

	public unsafe float 地面转向摩擦力
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面转向摩擦力);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_地面转向摩擦力) = value;
		}
	}

	public unsafe float 转向插值速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向插值速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向插值速度) = value;
		}
	}

	public unsafe float 移动表现阈值速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动表现阈值速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动表现阈值速度) = value;
		}
	}

	public unsafe float 待机表现阈值速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表现阈值速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表现阈值速度) = value;
		}
	}

	public unsafe float 斥力额外半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_斥力额外半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_斥力额外半径) = value;
		}
	}

	public unsafe float 移动斥力额外半径缩放系数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动斥力额外半径缩放系数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动斥力额外半径缩放系数) = value;
		}
	}

	public unsafe float 临近目标减速距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_临近目标减速距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_临近目标减速距离) = value;
		}
	}

	public unsafe float 边界空气墙距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_边界空气墙距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_边界空气墙距离) = value;
		}
	}

	public unsafe float 额外探测距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_额外探测距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_额外探测距离) = value;
		}
	}

	public unsafe float 待机表演最小冷却时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演最小冷却时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演最小冷却时间) = value;
		}
	}

	public unsafe float 待机表演最大冷却时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演最大冷却时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演最大冷却时间) = value;
		}
	}

	public unsafe float 待机表演最大比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演最大比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演最大比例) = value;
		}
	}

	public TMap<int, EKuroCrowdAiBoidAnimState> 状态配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _状态配置 ?? (_状态配置 = new TMap<int, EKuroCrowdAiBoidAnimState>(((UnrealObject)this).NativePtr + __PropertyOffset_状态配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<int, EKuroCrowdAiBoidAnimState>(状态配置, value);
		}
	}

	public TArray<FKuroCrowdAiAnimSequenceConfig> 动画配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _动画配置 ?? (_动画配置 = new TArray<FKuroCrowdAiAnimSequenceConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_动画配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FKuroCrowdAiAnimSequenceConfig>(动画配置, value);
		}
	}

	public TMap<UKuroMaterialControllerDataAsset, int> 材质贴图DA配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _材质贴图DA配置 ?? (_材质贴图DA配置 = new TMap<UKuroMaterialControllerDataAsset, int>(((UnrealObject)this).NativePtr + __PropertyOffset_材质贴图DA配置, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<UKuroMaterialControllerDataAsset, int>(材质贴图DA配置, value);
		}
	}

	public unsafe GPUNPCData_C? GpuNpcDa
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<GPUNPCData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GpuNpcDa));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GpuNpcDa), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/BP_Struct_CrowdAiBoidConfig.BP_Struct_CrowdAiBoidConfig", ref _ScriptStructPtr));
	}

	public BP_Struct_CrowdAiBoidConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public BP_Struct_CrowdAiBoidConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public BP_Struct_CrowdAiBoidConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new BP_Struct_CrowdAiBoidConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new BP_Struct_CrowdAiBoidConfig(Pointer, MemoryOwner);
	}
}
