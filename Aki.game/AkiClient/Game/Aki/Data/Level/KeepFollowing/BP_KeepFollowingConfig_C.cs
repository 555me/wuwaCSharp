using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.KeepFollowing;

[UnrealObjectPath("/Game/Aki/Data/Level/KeepFollowing/BP_KeepFollowingConfig.BP_KeepFollowingConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KeepFollowingConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/KeepFollowing/BP_KeepFollowingConfig.BP_KeepFollowingConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_步行跟随方位向量;

	internal static int __PropertyOffset_跑步跟随方位向量;

	internal static int __PropertyOffset_跟随变速范围;

	internal static int __PropertyOffset_是否启用位移修正;

	internal static int __PropertyOffset_位移修正距离;

	internal static int __PropertyOffset_保持站立距离;

	internal static int __PropertyOffset_走跑状态分界速度;

	internal static int __PropertyOffset_走跑分界速度浮动;

	internal static int __PropertyOffset_跑冲刺分界速度;

	internal static int __PropertyOffset_跑冲刺分界速度浮动;

	internal static int __PropertyOffset_跟随距离容差;

	internal static int __PropertyOffset_转向角度容差;

	internal static int __PropertyOffset_最大转向持续时间;

	internal static int __PropertyOffset_变速加速度;

	internal static int __PropertyOffset_转向速度;

	internal static int __PropertyOffset_高低差允许范围;

	internal static int __PropertyOffset_DebugDraw;

	internal static int __PropertyOffset_位移修正速度;

	internal static int __PropertyOffset_是否启用超时传送;

	internal static int __PropertyOffset_异常距离;

	internal static int __PropertyOffset_超时时间;

	internal static int __PropertyOffset_传送特效buffID;

	private TArray<int>? _传送特效buffID;

	internal static int __PropertyOffset_被阻挡触发传送时间;

	internal static int __PropertyOffset_StandardWalkSpeed;

	internal static int __PropertyOffset_StandardRunSpeed;

	internal static int __PropertyOffset_StandardSprintSpeed;

	internal static int __PropertyOffset_只使用标准速度;

	internal static int __PropertyOffset_保持站立角色距离;

	internal static int __PropertyOffset_加速延迟时间;

	internal static int __PropertyOffset_移动延迟时间;

	internal static int __PropertyOffset_自动转向目标;

	internal static int __PropertyOffset_非近距离同步跟随;

	internal static int __PropertyOffset_跑步跟随方位备选;

	private TArray<FVector2D>? _跑步跟随方位备选;

	internal static int __PropertyOffset_步行跟随方位备选;

	private TArray<FVector2D>? _步行跟随方位备选;

	internal static int __PropertyOffset_自动跟随信息;

	private SFreeFollowingConfig? _自动跟随信息;

	internal static int __PropertyOffset_跟随坐下信息;

	public unsafe FVector2D 步行跟随方位向量
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_步行跟随方位向量));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_步行跟随方位向量), value);
		}
	}

	public unsafe FVector2D 跑步跟随方位向量
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑步跟随方位向量));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑步跟随方位向量), value);
		}
	}

	public unsafe FVector2D 跟随变速范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随变速范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随变速范围), value);
		}
	}

	public unsafe bool 是否启用位移修正
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用位移修正);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用位移修正) = value;
		}
	}

	public unsafe int 位移修正距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_位移修正距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_位移修正距离) = value;
		}
	}

	public unsafe int 保持站立距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_保持站立距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_保持站立距离) = value;
		}
	}

	public unsafe int 走跑状态分界速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_走跑状态分界速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_走跑状态分界速度) = value;
		}
	}

	public unsafe int 走跑分界速度浮动
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_走跑分界速度浮动);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_走跑分界速度浮动) = value;
		}
	}

	public unsafe int 跑冲刺分界速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑冲刺分界速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑冲刺分界速度) = value;
		}
	}

	public unsafe int 跑冲刺分界速度浮动
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑冲刺分界速度浮动);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑冲刺分界速度浮动) = value;
		}
	}

	public unsafe int 跟随距离容差
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随距离容差);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随距离容差) = value;
		}
	}

	public unsafe int 转向角度容差
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向角度容差);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向角度容差) = value;
		}
	}

	public unsafe int 最大转向持续时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大转向持续时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大转向持续时间) = value;
		}
	}

	public unsafe int 变速加速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_变速加速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_变速加速度) = value;
		}
	}

	public unsafe int 转向速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_转向速度) = value;
		}
	}

	public unsafe int 高低差允许范围
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_高低差允许范围);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_高低差允许范围) = value;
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

	public unsafe int 位移修正速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_位移修正速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_位移修正速度) = value;
		}
	}

	public unsafe bool 是否启用超时传送
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用超时传送);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否启用超时传送) = value;
		}
	}

	public unsafe int 异常距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_异常距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_异常距离) = value;
		}
	}

	public unsafe int 超时时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_超时时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_超时时间) = value;
		}
	}

	public TArray<int> 传送特效buffID
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _传送特效buffID ?? (_传送特效buffID = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_传送特效buffID, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(传送特效buffID, value);
		}
	}

	public unsafe int 被阻挡触发传送时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_被阻挡触发传送时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_被阻挡触发传送时间) = value;
		}
	}

	public unsafe int StandardWalkSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandardWalkSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandardWalkSpeed) = value;
		}
	}

	public unsafe int StandardRunSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandardRunSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandardRunSpeed) = value;
		}
	}

	public unsafe int StandardSprintSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandardSprintSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandardSprintSpeed) = value;
		}
	}

	public unsafe bool 只使用标准速度
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_只使用标准速度);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_只使用标准速度) = value;
		}
	}

	public unsafe int 保持站立角色距离
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_保持站立角色距离);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_保持站立角色距离) = value;
		}
	}

	public unsafe int 加速延迟时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_加速延迟时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_加速延迟时间) = value;
		}
	}

	public unsafe int 移动延迟时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动延迟时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动延迟时间) = value;
		}
	}

	public unsafe bool 自动转向目标
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动转向目标);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动转向目标) = value;
		}
	}

	public unsafe bool 非近距离同步跟随
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_非近距离同步跟随);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_非近距离同步跟随) = value;
		}
	}

	public TArray<FVector2D> 跑步跟随方位备选
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跑步跟随方位备选 ?? (_跑步跟随方位备选 = new TArray<FVector2D>(((UnrealObject)this).NativePtr + __PropertyOffset_跑步跟随方位备选, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector2D>(跑步跟随方位备选, value);
		}
	}

	public TArray<FVector2D> 步行跟随方位备选
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _步行跟随方位备选 ?? (_步行跟随方位备选 = new TArray<FVector2D>(((UnrealObject)this).NativePtr + __PropertyOffset_步行跟随方位备选, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector2D>(步行跟随方位备选, value);
		}
	}

	public SFreeFollowingConfig 自动跟随信息
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _自动跟随信息 ?? (_自动跟随信息 = new SFreeFollowingConfig(((UnrealObject)this).NativePtr + __PropertyOffset_自动跟随信息, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFreeFollowingConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_自动跟随信息, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe SFollowSitConfig 跟随坐下信息
	{
		get
		{
			return *(SFollowSitConfig*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随坐下信息);
		}
		set
		{
			*(SFollowSitConfig*)(((UnrealObject)this).NativePtr + __PropertyOffset_跟随坐下信息) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/KeepFollowing/BP_KeepFollowingConfig.BP_KeepFollowingConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KeepFollowingConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KeepFollowingConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_KeepFollowingConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
