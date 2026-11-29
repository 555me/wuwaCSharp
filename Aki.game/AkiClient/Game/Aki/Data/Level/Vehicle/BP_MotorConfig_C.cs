using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Vehicle;

[UnrealObjectPath("/Game/Aki/Data/Level/Vehicle/BP_MotorConfig.BP_MotorConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MotorConfig_C : BP_VehicleConfig_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/Data/Level/Vehicle/BP_MotorConfig.BP_MotorConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConfigDataTable;

	internal static int __PropertyOffset_非加速状态buff;

	private TArray<SFloatThresholdAndBuff>? _非加速状态buff;

	internal static int __PropertyOffset_加速状态buff;

	private TArray<SFloatThresholdAndBuff>? _加速状态buff;

	internal static int __PropertyOffset_翱翔加速状态buff;

	private TArray<SFloatThresholdAndBuff>? _翱翔加速状态buff;

	internal static int __PropertyOffset_常驻buff;

	internal static int __PropertyOffset_时段buff;

	private TArray<SFloatThresholdAndBuff>? _时段buff;

	internal static int __PropertyOffset_漂移buff;

	internal static int __PropertyOffset_倒车buff;

	internal static int __PropertyOffset_撞击buff;

	private TMap<EMotorPart, long>? _撞击buff;

	internal static int __PropertyOffset_叠加速度衰减时间;

	internal static int __PropertyOffset_载具速度叠加比例;

	internal static int __PropertyOffset_叠加速度衰减曲线;

	internal static int __PropertyOffset_常驻buffs;

	private TArray<long>? _常驻buffs;

	internal static int __PropertyOffset_冲刺震屏;

	internal static int __PropertyOffset_和小物件重合时的特效Buff;

	public unsafe UDataTable? ConfigDataTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigDataTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigDataTable), (IUnrealUObject)(object)value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 非加速状态buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _非加速状态buff ?? (_非加速状态buff = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_非加速状态buff, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(非加速状态buff, value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 加速状态buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _加速状态buff ?? (_加速状态buff = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_加速状态buff, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(加速状态buff, value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 翱翔加速状态buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _翱翔加速状态buff ?? (_翱翔加速状态buff = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_翱翔加速状态buff, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(翱翔加速状态buff, value);
		}
	}

	public unsafe long 常驻buff
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_常驻buff);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_常驻buff) = value;
		}
	}

	public TArray<SFloatThresholdAndBuff> 时段buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _时段buff ?? (_时段buff = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_时段buff, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(时段buff, value);
		}
	}

	public unsafe long 漂移buff
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_漂移buff);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_漂移buff) = value;
		}
	}

	public unsafe long 倒车buff
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_倒车buff);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_倒车buff) = value;
		}
	}

	public TMap<EMotorPart, long> 撞击buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _撞击buff ?? (_撞击buff = new TMap<EMotorPart, long>(((UnrealObject)this).NativePtr + __PropertyOffset_撞击buff, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<EMotorPart, long>(撞击buff, value);
		}
	}

	public unsafe float 叠加速度衰减时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_叠加速度衰减时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_叠加速度衰减时间) = value;
		}
	}

	public unsafe float 载具速度叠加比例
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_载具速度叠加比例);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_载具速度叠加比例) = value;
		}
	}

	public unsafe UCurveFloat? 叠加速度衰减曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_叠加速度衰减曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_叠加速度衰减曲线), (IUnrealUObject)(object)value);
		}
	}

	public TArray<long> 常驻buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _常驻buffs ?? (_常驻buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_常驻buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(常驻buffs, value);
		}
	}

	public unsafe TSubclassOf<BP_CameraShakeAndForceFeedback_C> 冲刺震屏
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<BP_CameraShakeAndForceFeedback_C>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺震屏));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲刺震屏), value);
		}
	}

	public unsafe long 和小物件重合时的特效Buff
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_和小物件重合时的特效Buff);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_和小物件重合时的特效Buff) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Vehicle/BP_MotorConfig.BP_MotorConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_MotorConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MotorConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_MotorConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
