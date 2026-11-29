using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Tuanzi.CommonConfig;

[UnrealObjectPath("/Game/Aki/Character/NPC/Tuanzi/CommonConfig/BP_DangoGlobalConfig.BP_DangoGlobalConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DangoGlobalConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/NPC/Tuanzi/CommonConfig/BP_DangoGlobalConfig.BP_DangoGlobalConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_跳跃前摇时间;

	internal static int __PropertyOffset_跳跃移动时间;

	internal static int __PropertyOffset_跳跃后摇时间;

	internal static int __PropertyOffset_跳跃旋转速度;

	internal static int __PropertyOffset_跳跃高度偏移基准;

	internal static int __PropertyOffset_跳跃上升偏移曲线高度范围;

	internal static int __PropertyOffset_跳跃下降偏移曲线高度范围;

	internal static int __PropertyOffset_跳跃上升偏移曲线;

	internal static int __PropertyOffset_跳跃下降偏移曲线;

	internal static int __PropertyOffset_跳跃中镜头臂长;

	internal static int __PropertyOffset_跳跃中镜头追踪时间;

	internal static int __PropertyOffset_跳跃中镜头FOV;

	internal static int __PropertyOffset_跳跃中镜头曲线;

	private SBaseCurve? _跳跃中镜头曲线;

	internal static int __PropertyOffset_跳跃前镜头死区距离基准;

	internal static int __PropertyOffset_跳跃前镜头臂长;

	internal static int __PropertyOffset_跳跃前镜头近距离基准范围;

	internal static int __PropertyOffset_跳跃前镜头近距离追踪时间范围;

	internal static int __PropertyOffset_跳跃前镜头远距离基准;

	internal static int __PropertyOffset_跳跃前镜头远距离追踪时间;

	internal static int __PropertyOffset_跳跃前镜头FOV;

	internal static int __PropertyOffset_跳跃前镜头曲线;

	private SBaseCurve? _跳跃前镜头曲线;

	internal static int __PropertyOffset_动作表现;

	private TMap<TEnumAsByte<EDangoPerformType>, SDangoPerformData>? _动作表现;

	internal static int __PropertyOffset_堆叠绑定骨骼名称;

	internal static int __PropertyOffset_堆叠间隔;

	internal static int __PropertyOffset_黑洞下降偏移曲线;

	public unsafe int 跳跃前摇时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前摇时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前摇时间) = value;
		}
	}

	public unsafe int 跳跃移动时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃移动时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃移动时间) = value;
		}
	}

	public unsafe int 跳跃后摇时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃后摇时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃后摇时间) = value;
		}
	}

	public unsafe int 跳跃旋转速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃旋转速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃旋转速度) = value;
		}
	}

	public unsafe int 跳跃高度偏移基准
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃高度偏移基准);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃高度偏移基准) = value;
		}
	}

	public unsafe int 跳跃上升偏移曲线高度范围
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃上升偏移曲线高度范围);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃上升偏移曲线高度范围) = value;
		}
	}

	public unsafe int 跳跃下降偏移曲线高度范围
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃下降偏移曲线高度范围);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃下降偏移曲线高度范围) = value;
		}
	}

	public unsafe UCurveFloat? 跳跃上升偏移曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃上升偏移曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃上升偏移曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? 跳跃下降偏移曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃下降偏移曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃下降偏移曲线), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int 跳跃中镜头臂长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头臂长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头臂长) = value;
		}
	}

	public unsafe int 跳跃中镜头追踪时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头追踪时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头追踪时间) = value;
		}
	}

	public unsafe float 跳跃中镜头FOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头FOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头FOV) = value;
		}
	}

	public SBaseCurve 跳跃中镜头曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跳跃中镜头曲线 ?? (_跳跃中镜头曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_跳跃中镜头曲线, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int 跳跃前镜头死区距离基准
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头死区距离基准);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头死区距离基准) = value;
		}
	}

	public unsafe int 跳跃前镜头臂长
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头臂长);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头臂长) = value;
		}
	}

	public unsafe FInt32Range 跳跃前镜头近距离基准范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FInt32Range>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头近距离基准范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头近距离基准范围), value);
		}
	}

	public unsafe FInt32Range 跳跃前镜头近距离追踪时间范围
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FInt32Range>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头近距离追踪时间范围));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头近距离追踪时间范围), value);
		}
	}

	public unsafe int 跳跃前镜头远距离基准
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头远距离基准);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头远距离基准) = value;
		}
	}

	public unsafe int 跳跃前镜头远距离追踪时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头远距离追踪时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头远距离追踪时间) = value;
		}
	}

	public unsafe float 跳跃前镜头FOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头FOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头FOV) = value;
		}
	}

	public SBaseCurve 跳跃前镜头曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _跳跃前镜头曲线 ?? (_跳跃前镜头曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_跳跃前镜头曲线, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<TEnumAsByte<EDangoPerformType>, SDangoPerformData> 动作表现
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _动作表现 ?? (_动作表现 = new TMap<TEnumAsByte<EDangoPerformType>, SDangoPerformData>(((UnrealObject)this).NativePtr + __PropertyOffset_动作表现, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EDangoPerformType>, SDangoPerformData>(动作表现, value);
		}
	}

	public unsafe FName 堆叠绑定骨骼名称
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_堆叠绑定骨骼名称));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_堆叠绑定骨骼名称), value);
		}
	}

	public unsafe int 堆叠间隔
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_堆叠间隔);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_堆叠间隔) = value;
		}
	}

	public unsafe UCurveFloat? 黑洞下降偏移曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_黑洞下降偏移曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_黑洞下降偏移曲线), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/Tuanzi/CommonConfig/BP_DangoGlobalConfig.BP_DangoGlobalConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DangoGlobalConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DangoGlobalConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DangoGlobalConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
