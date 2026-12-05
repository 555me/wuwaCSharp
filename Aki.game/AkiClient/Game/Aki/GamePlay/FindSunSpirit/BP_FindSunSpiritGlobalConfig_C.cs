using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.FindSunSpirit;

[UnrealObjectPath("/Game/Aki/GamePlay/FindSunSpirit/BP_FindSunSpiritGlobalConfig.BP_FindSunSpiritGlobalConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FindSunSpiritGlobalConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/FindSunSpirit/BP_FindSunSpiritGlobalConfig.BP_FindSunSpiritGlobalConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_跳跃蒙太奇;

	internal static int __PropertyOffset_跳跃旋转速度;

	internal static int __PropertyOffset_跳跃高度偏移基准;

	internal static int __PropertyOffset_跳跃时间;

	internal static int __PropertyOffset_跳跃上升偏移曲线高度范围;

	internal static int __PropertyOffset_跳跃下降偏移曲线高度范围;

	internal static int __PropertyOffset_跳跃上升偏移曲线;

	internal static int __PropertyOffset_跳跃下降偏移曲线;

	internal static int __PropertyOffset_奔跑蒙太奇;

	internal static int __PropertyOffset_奔跑移动速度;

	internal static int __PropertyOffset_奔跑旋转速度;

	internal static int __PropertyOffset_奔跑结束停顿时间;

	internal static int __PropertyOffset_导航线持续时间;

	internal static int __PropertyOffset_成功导航线特效;

	internal static int __PropertyOffset_失败导航线特效;

	internal static int __PropertyOffset_扩散装置路径;

	private FSoftObjectPath? _扩散装置路径;

	internal static int __PropertyOffset_扩散触发持续时间;

	internal static int __PropertyOffset_扩散影响范围;

	private TArray<FIntPoint>? _扩散影响范围;

	internal static int __PropertyOffset_关卡地板Niagara;

	internal static int __PropertyOffset_关卡地板单位大小;

	internal static int __PropertyOffset_寻路失败蒙太奇;

	internal static int __PropertyOffset_到达终点蒙太奇;

	internal static int __PropertyOffset_终点待机蒙太奇;

	internal static int __PropertyOffset_射击轨迹特效;

	internal static int __PropertyOffset_射击终点特效;

	internal static int __PropertyOffset_射击冷却时间;

	internal static int __PropertyOffset_失败重置延迟时间;

	public unsafe UAnimMontage? 跳跃蒙太奇
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃蒙太奇));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃蒙太奇), (IUnrealUObject)(object)value);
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

	public unsafe int 跳跃时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_跳跃时间) = value;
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

	public unsafe UAnimMontage? 奔跑蒙太奇
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑蒙太奇));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑蒙太奇), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int 奔跑移动速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑移动速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑移动速度) = value;
		}
	}

	public unsafe int 奔跑旋转速度
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑旋转速度);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑旋转速度) = value;
		}
	}

	public unsafe int 奔跑结束停顿时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑结束停顿时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_奔跑结束停顿时间) = value;
		}
	}

	public unsafe int 导航线持续时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_导航线持续时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_导航线持续时间) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> 成功导航线特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_成功导航线特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_成功导航线特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> 失败导航线特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_失败导航线特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_失败导航线特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public FSoftObjectPath 扩散装置路径
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _扩散装置路径;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_扩散装置路径, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_扩散装置路径 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_扩散装置路径, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int 扩散触发持续时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_扩散触发持续时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_扩散触发持续时间) = value;
		}
	}

	public TArray<FIntPoint> 扩散影响范围
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _扩散影响范围 ?? (_扩散影响范围 = new TArray<FIntPoint>(((UnrealObject)this).NativePtr + __PropertyOffset_扩散影响范围, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FIntPoint>(扩散影响范围, value);
		}
	}

	public TSoftObjectPtr<UNiagaraSystem> 关卡地板Niagara
	{
		get
		{
			return new TSoftObjectPtr<UNiagaraSystem>(((UnrealObject)this).NativePtr + __PropertyOffset_关卡地板Niagara, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_关卡地板Niagara, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int 关卡地板单位大小
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_关卡地板单位大小);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_关卡地板单位大小) = value;
		}
	}

	public unsafe UAnimMontage? 寻路失败蒙太奇
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_寻路失败蒙太奇));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_寻路失败蒙太奇), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAnimMontage? 到达终点蒙太奇
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_到达终点蒙太奇));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_到达终点蒙太奇), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAnimMontage? 终点待机蒙太奇
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_终点待机蒙太奇));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_终点待机蒙太奇), (IUnrealUObject)(object)value);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> 射击轨迹特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_射击轨迹特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_射击轨迹特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> 射击终点特效
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_射击终点特效, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_射击终点特效, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int 射击冷却时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_射击冷却时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_射击冷却时间) = value;
		}
	}

	public unsafe int 失败重置延迟时间
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_失败重置延迟时间);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_失败重置延迟时间) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/FindSunSpirit/BP_FindSunSpiritGlobalConfig.BP_FindSunSpiritGlobalConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FindSunSpiritGlobalConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FindSunSpiritGlobalConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_FindSunSpiritGlobalConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
