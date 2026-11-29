using System;
using AkiClient.Game.Aki.Data.Fight.UI;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Vehicle;

[UnrealObjectPath("/Game/Aki/Data/Level/Vehicle/BP_VehicleConfig.BP_VehicleConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_VehicleConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/Vehicle/BP_VehicleConfig.BP_VehicleConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_载具出生Tag;

	private FGameplayTagContainer? _载具出生Tag;

	internal static int __PropertyOffset_载具乘坐期间Tag;

	private FGameplayTagContainer? _载具乘坐期间Tag;

	internal static int __PropertyOffset_角色乘坐期间Tag;

	private FGameplayTagContainer? _角色乘坐期间Tag;

	internal static int __PropertyOffset_弹射时间;

	internal static int __PropertyOffset_弹射高度;

	internal static int __PropertyOffset_打开滑翔伞延迟时间;

	internal static int __PropertyOffset_弹射时间路径曲线;

	internal static int __PropertyOffset_PreEnterEffect;

	internal static int __PropertyOffset_PostEnterEffect;

	internal static int __PropertyOffset_PreEnterMatEffect;

	internal static int __PropertyOffset_PostEnterMatEffect;

	internal static int __PropertyOffset_驾驶员同步Tag;

	private TMap<FGameplayTag, SGameplayTagArray>? _驾驶员同步Tag;

	internal static int __PropertyOffset_驾驶员同步Buff;

	private TMap<FGameplayTag, SInt64Array>? _驾驶员同步Buff;

	internal static int __PropertyOffset_前后输入映射曲线;

	internal static int __PropertyOffset_载具同步驾驶员Tag;

	private TMap<FGameplayTag, SGameplayTagArray>? _载具同步驾驶员Tag;

	internal static int __PropertyOffset_撞击震屏;

	private TArray<SFloatThresholdAndCameraShake>? _撞击震屏;

	internal static int __PropertyOffset_撞击震屏Z;

	private TArray<SFloatThresholdAndCameraShake>? _撞击震屏Z;

	internal static int __PropertyOffset_震屏CD;

	internal static int __PropertyOffset_撞击震屏_第一人称;

	private TArray<SFloatThresholdAndCameraShake>? _撞击震屏_第一人称;

	internal static int __PropertyOffset_撞击震屏Z_第一人称;

	private TArray<SFloatThresholdAndCameraShake>? _撞击震屏Z_第一人称;

	public FGameplayTagContainer 载具出生Tag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _载具出生Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_载具出生Tag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_载具出生Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_载具出生Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer 载具乘坐期间Tag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _载具乘坐期间Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_载具乘坐期间Tag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_载具乘坐期间Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_载具乘坐期间Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer 角色乘坐期间Tag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _角色乘坐期间Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_角色乘坐期间Tag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_角色乘坐期间Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_角色乘坐期间Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float 弹射时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弹射时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弹射时间) = value;
		}
	}

	public unsafe float 弹射高度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弹射高度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_弹射高度) = value;
		}
	}

	public unsafe float 打开滑翔伞延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_打开滑翔伞延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_打开滑翔伞延迟时间) = value;
		}
	}

	public TSoftObjectPtr<UCurveFloat> 弹射时间路径曲线
	{
		get
		{
			return new TSoftObjectPtr<UCurveFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_弹射时间路径曲线, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_弹射时间路径曲线, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> PreEnterEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_PreEnterEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PreEnterEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> PostEnterEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_PostEnterEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PostEnterEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerData_C> PreEnterMatEffect
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_PreEnterMatEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PreEnterMatEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerDataGroup_C> PostEnterMatEffect
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerDataGroup_C>(((UnrealObject)this).NativePtr + __PropertyOffset_PostEnterMatEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PostEnterMatEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<FGameplayTag, SGameplayTagArray> 驾驶员同步Tag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _驾驶员同步Tag ?? (_驾驶员同步Tag = new TMap<FGameplayTag, SGameplayTagArray>(((UnrealObject)this).NativePtr + __PropertyOffset_驾驶员同步Tag, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SGameplayTagArray>(驾驶员同步Tag, value);
		}
	}

	public TMap<FGameplayTag, SInt64Array> 驾驶员同步Buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _驾驶员同步Buff ?? (_驾驶员同步Buff = new TMap<FGameplayTag, SInt64Array>(((UnrealObject)this).NativePtr + __PropertyOffset_驾驶员同步Buff, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SInt64Array>(驾驶员同步Buff, value);
		}
	}

	public unsafe UCurveFloat? 前后输入映射曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_前后输入映射曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_前后输入映射曲线), (IUnrealUObject)(object)value);
		}
	}

	public TMap<FGameplayTag, SGameplayTagArray> 载具同步驾驶员Tag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _载具同步驾驶员Tag ?? (_载具同步驾驶员Tag = new TMap<FGameplayTag, SGameplayTagArray>(((UnrealObject)this).NativePtr + __PropertyOffset_载具同步驾驶员Tag, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SGameplayTagArray>(载具同步驾驶员Tag, value);
		}
	}

	public TArray<SFloatThresholdAndCameraShake> 撞击震屏
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _撞击震屏 ?? (_撞击震屏 = new TArray<SFloatThresholdAndCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_撞击震屏, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndCameraShake>(撞击震屏, value);
		}
	}

	public TArray<SFloatThresholdAndCameraShake> 撞击震屏Z
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _撞击震屏Z ?? (_撞击震屏Z = new TArray<SFloatThresholdAndCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_撞击震屏Z, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndCameraShake>(撞击震屏Z, value);
		}
	}

	public unsafe float 震屏CD
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_震屏CD);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_震屏CD) = value;
		}
	}

	public TArray<SFloatThresholdAndCameraShake> 撞击震屏_第一人称
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _撞击震屏_第一人称 ?? (_撞击震屏_第一人称 = new TArray<SFloatThresholdAndCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_撞击震屏_第一人称, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndCameraShake>(撞击震屏_第一人称, value);
		}
	}

	public TArray<SFloatThresholdAndCameraShake> 撞击震屏Z_第一人称
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _撞击震屏Z_第一人称 ?? (_撞击震屏Z_第一人称 = new TArray<SFloatThresholdAndCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_撞击震屏Z_第一人称, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndCameraShake>(撞击震屏Z_第一人称, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Vehicle/BP_VehicleConfig.BP_VehicleConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_VehicleConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_VehicleConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_VehicleConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
