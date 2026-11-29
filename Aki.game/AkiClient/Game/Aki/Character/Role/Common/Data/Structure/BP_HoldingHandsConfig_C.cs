using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common.Data.Structure;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/Data/Structure/BP_HoldingHandsConfig.BP_HoldingHandsConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_HoldingHandsConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/Data/Structure/BP_HoldingHandsConfig.BP_HoldingHandsConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_邀请中;

	private FGameplayTagContainer? _邀请中;

	internal static int __PropertyOffset_牵手中;

	private FGameplayTagContainer? _牵手中;

	internal static int __PropertyOffset_被牵手中;

	private FGameplayTagContainer? _被牵手中;

	internal static int __PropertyOffset_牵手范围内;

	internal static int __PropertyOffset_牵手禁止;

	private FGameplayTagContainer? _牵手禁止;

	internal static int __PropertyOffset_超时终止时长;

	internal static int __PropertyOffset_进出牵手阻尼;

	internal static int __PropertyOffset_跑步速度缩放;

	internal static int __PropertyOffset_牵手点阻尼;

	internal static int __PropertyOffset_长按退出时长;

	internal static int __PropertyOffset_牵手点偏转角范围;

	internal static int __PropertyOffset_牵手点俯仰角范围;

	internal static int __PropertyOffset_肩部偏转角范围;

	internal static int __PropertyOffset_肩部俯仰角范围;

	internal static int __PropertyOffset_范围内额外角度;

	internal static int __PropertyOffset_范围外可达距离缩放;

	internal static int __PropertyOffset_范围内可达距离缩放;

	internal static int __PropertyOffset_范围外牵手点最大距离;

	internal static int __PropertyOffset_范围内牵手点最大距离;

	internal static int __PropertyOffset_跟随配置;

	internal static int __PropertyOffset_Debug;

	internal static int __PropertyOffset_跑步最大旋转速度;

	internal static int __PropertyOffset_走路最大旋转速度;

	internal static int __PropertyOffset_牵手者碰撞优先级;

	internal static int __PropertyOffset_被牵手者碰撞优先级;

	internal static int __PropertyOffset_牵手者质量;

	internal static int __PropertyOffset_被牵手者质量;

	internal static int __PropertyOffset_邀请距离;

	internal static int __PropertyOffset_邀请距离容差;

	internal static int __PropertyOffset_邀请结束距离;

	internal static int __PropertyOffset_邀请结束距离容差;

	internal static int __PropertyOffset_邀请结束移动速度;

	internal static int __PropertyOffset_邀请旋转速度;

	internal static int __PropertyOffset_邀请时牵手点阻尼;

	internal static int __PropertyOffset_手掌最小夹角;

	internal static int __PropertyOffset_牵手者牵手点位置缩放;

	internal static int __PropertyOffset_被牵手者牵手点位置缩放;

	internal static int __PropertyOffset_贴合距离;

	internal static int __PropertyOffset_范围外肩部最大高度差;

	internal static int __PropertyOffset_范围内肩部最大高度差;

	public FGameplayTagContainer 邀请中
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _邀请中;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_邀请中, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_邀请中 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_邀请中, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer 牵手中
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _牵手中;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_牵手中, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_牵手中 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_牵手中, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer 被牵手中
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _被牵手中;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手中, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_被牵手中 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_被牵手中, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe FGameplayTag 牵手范围内
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手范围内));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手范围内), value);
		}
	}

	public FGameplayTagContainer 牵手禁止
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _牵手禁止;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_牵手禁止, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_牵手禁止 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_牵手禁止, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float 超时终止时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_超时终止时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_超时终止时长) = value;
		}
	}

	public unsafe float 进出牵手阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_进出牵手阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_进出牵手阻尼) = value;
		}
	}

	public unsafe float 跑步速度缩放
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑步速度缩放);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑步速度缩放) = value;
		}
	}

	public unsafe float 牵手点阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手点阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手点阻尼) = value;
		}
	}

	public unsafe float 长按退出时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_长按退出时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_长按退出时长) = value;
		}
	}

	public unsafe FFloatRange 牵手点偏转角范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手点偏转角范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手点偏转角范围), value);
		}
	}

	public unsafe FFloatRange 牵手点俯仰角范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手点俯仰角范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手点俯仰角范围), value);
		}
	}

	public unsafe FFloatRange 肩部偏转角范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_肩部偏转角范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_肩部偏转角范围), value);
		}
	}

	public unsafe FFloatRange 肩部俯仰角范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_肩部俯仰角范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_肩部俯仰角范围), value);
		}
	}

	public unsafe float 范围内额外角度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内额外角度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内额外角度) = value;
		}
	}

	public unsafe float 范围外可达距离缩放
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围外可达距离缩放);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围外可达距离缩放) = value;
		}
	}

	public unsafe float 范围内可达距离缩放
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内可达距离缩放);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内可达距离缩放) = value;
		}
	}

	public unsafe float 范围外牵手点最大距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围外牵手点最大距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围外牵手点最大距离) = value;
		}
	}

	public unsafe float 范围内牵手点最大距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内牵手点最大距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内牵手点最大距离) = value;
		}
	}

	public TSoftObjectPtr<BP_KeepFollowingConfig_C> 跟随配置
	{
		get
		{
			return new TSoftObjectPtr<BP_KeepFollowingConfig_C>(((UnrealObject)this).NativePtr + __PropertyOffset_跟随配置, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_跟随配置, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool Debug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug) = value;
		}
	}

	public unsafe float 跑步最大旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑步最大旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跑步最大旋转速度) = value;
		}
	}

	public unsafe float 走路最大旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_走路最大旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_走路最大旋转速度) = value;
		}
	}

	public unsafe int 牵手者碰撞优先级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手者碰撞优先级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手者碰撞优先级) = value;
		}
	}

	public unsafe int 被牵手者碰撞优先级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手者碰撞优先级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手者碰撞优先级) = value;
		}
	}

	public unsafe float 牵手者质量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手者质量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手者质量) = value;
		}
	}

	public unsafe float 被牵手者质量
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手者质量);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手者质量) = value;
		}
	}

	public unsafe float 邀请距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请距离) = value;
		}
	}

	public unsafe float 邀请距离容差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请距离容差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请距离容差) = value;
		}
	}

	public unsafe float 邀请结束距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请结束距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请结束距离) = value;
		}
	}

	public unsafe float 邀请结束距离容差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请结束距离容差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请结束距离容差) = value;
		}
	}

	public unsafe float 邀请结束移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请结束移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请结束移动速度) = value;
		}
	}

	public unsafe float 邀请旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请旋转速度) = value;
		}
	}

	public unsafe float 邀请时牵手点阻尼
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请时牵手点阻尼);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_邀请时牵手点阻尼) = value;
		}
	}

	public unsafe float 手掌最小夹角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_手掌最小夹角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_手掌最小夹角) = value;
		}
	}

	public unsafe float 牵手者牵手点位置缩放
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手者牵手点位置缩放);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_牵手者牵手点位置缩放) = value;
		}
	}

	public unsafe float 被牵手者牵手点位置缩放
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手者牵手点位置缩放);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_被牵手者牵手点位置缩放) = value;
		}
	}

	public unsafe float 贴合距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_贴合距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_贴合距离) = value;
		}
	}

	public unsafe float 范围外肩部最大高度差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围外肩部最大高度差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围外肩部最大高度差) = value;
		}
	}

	public unsafe float 范围内肩部最大高度差
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内肩部最大高度差);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_范围内肩部最大高度差) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/Data/Structure/BP_HoldingHandsConfig.BP_HoldingHandsConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_HoldingHandsConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_HoldingHandsConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_HoldingHandsConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
