using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Camera;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.MobilityKit.Mech.Common;

[UnrealObjectPath("/Game/Aki/Character/MobilityKit/Mech/Common/BP_Mech_CommonBuff.BP_Mech_CommonBuff_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Mech_CommonBuff_C : UKuroBpDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/MobilityKit/Mech/Common/BP_Mech_CommonBuff.BP_Mech_CommonBuff_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_悬浮入水Buffs;

	private TArray<long>? _悬浮入水Buffs;

	internal static int __PropertyOffset_悬浮出水Buffs;

	private TArray<long>? _悬浮出水Buffs;

	internal static int __PropertyOffset_飞行入水Buffs;

	private TArray<long>? _飞行入水Buffs;

	internal static int __PropertyOffset_飞行出水Buffs;

	private TArray<long>? _飞行出水Buffs;

	internal static int __PropertyOffset_入水震动;

	internal static int __PropertyOffset_空中_低空期间Buffs;

	private TArray<long>? _空中_低空期间Buffs;

	internal static int __PropertyOffset_空中_高空抬升期间Buffs;

	private TArray<long>? _空中_高空抬升期间Buffs;

	internal static int __PropertyOffset_空中_高空非抬升移动Buffs;

	private TArray<long>? _空中_高空非抬升移动Buffs;

	internal static int __PropertyOffset_空中_飞行Pitch角度对应Buffs;

	private TArray<SFloatThresholdAndBuff>? _空中_飞行Pitch角度对应Buffs;

	internal static int __PropertyOffset_空中_冲刺飞行Pitch角度对应Buffs;

	private TArray<SFloatThresholdAndBuff>? _空中_冲刺飞行Pitch角度对应Buffs;

	internal static int __PropertyOffset_水中_常驻Buffs;

	private TArray<long>? _水中_常驻Buffs;

	internal static int __PropertyOffset_水中_抬升期间Buffs;

	private TArray<long>? _水中_抬升期间Buffs;

	internal static int __PropertyOffset_水中_非抬升移动Buffs;

	private TArray<long>? _水中_非抬升移动Buffs;

	internal static int __PropertyOffset_水中_飞行Pitch角度对应Buffs;

	private TArray<SFloatThresholdAndBuff>? _水中_飞行Pitch角度对应Buffs;

	internal static int __PropertyOffset_水中_冲刺飞行Pitch角度对应Buffs;

	private TArray<SFloatThresholdAndBuff>? _水中_冲刺飞行Pitch角度对应Buffs;

	internal static int __PropertyOffset_出水震动;

	public TArray<long> 悬浮入水Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _悬浮入水Buffs ?? (_悬浮入水Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮入水Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(悬浮入水Buffs, value);
		}
	}

	public TArray<long> 悬浮出水Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _悬浮出水Buffs ?? (_悬浮出水Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_悬浮出水Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(悬浮出水Buffs, value);
		}
	}

	public TArray<long> 飞行入水Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _飞行入水Buffs ?? (_飞行入水Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_飞行入水Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(飞行入水Buffs, value);
		}
	}

	public TArray<long> 飞行出水Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _飞行出水Buffs ?? (_飞行出水Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_飞行出水Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(飞行出水Buffs, value);
		}
	}

	public unsafe TSubclassOf<BP_CameraShakeAndForceFeedback_C> 入水震动
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<BP_CameraShakeAndForceFeedback_C>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_入水震动));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_入水震动), value);
		}
	}

	public TArray<long> 空中_低空期间Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _空中_低空期间Buffs ?? (_空中_低空期间Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_空中_低空期间Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(空中_低空期间Buffs, value);
		}
	}

	public TArray<long> 空中_高空抬升期间Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _空中_高空抬升期间Buffs ?? (_空中_高空抬升期间Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_空中_高空抬升期间Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(空中_高空抬升期间Buffs, value);
		}
	}

	public TArray<long> 空中_高空非抬升移动Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _空中_高空非抬升移动Buffs ?? (_空中_高空非抬升移动Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_空中_高空非抬升移动Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(空中_高空非抬升移动Buffs, value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 空中_飞行Pitch角度对应Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _空中_飞行Pitch角度对应Buffs ?? (_空中_飞行Pitch角度对应Buffs = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_空中_飞行Pitch角度对应Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(空中_飞行Pitch角度对应Buffs, value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 空中_冲刺飞行Pitch角度对应Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _空中_冲刺飞行Pitch角度对应Buffs ?? (_空中_冲刺飞行Pitch角度对应Buffs = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_空中_冲刺飞行Pitch角度对应Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(空中_冲刺飞行Pitch角度对应Buffs, value);
		}
	}

	public TArray<long> 水中_常驻Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _水中_常驻Buffs ?? (_水中_常驻Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_水中_常驻Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(水中_常驻Buffs, value);
		}
	}

	public TArray<long> 水中_抬升期间Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _水中_抬升期间Buffs ?? (_水中_抬升期间Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_水中_抬升期间Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(水中_抬升期间Buffs, value);
		}
	}

	public TArray<long> 水中_非抬升移动Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _水中_非抬升移动Buffs ?? (_水中_非抬升移动Buffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_水中_非抬升移动Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(水中_非抬升移动Buffs, value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 水中_飞行Pitch角度对应Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _水中_飞行Pitch角度对应Buffs ?? (_水中_飞行Pitch角度对应Buffs = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_水中_飞行Pitch角度对应Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(水中_飞行Pitch角度对应Buffs, value);
		}
	}

	public TArray<SFloatThresholdAndBuff> 水中_冲刺飞行Pitch角度对应Buffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _水中_冲刺飞行Pitch角度对应Buffs ?? (_水中_冲刺飞行Pitch角度对应Buffs = new TArray<SFloatThresholdAndBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_水中_冲刺飞行Pitch角度对应Buffs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SFloatThresholdAndBuff>(水中_冲刺飞行Pitch角度对应Buffs, value);
		}
	}

	public unsafe TSubclassOf<BP_CameraShakeAndForceFeedback_C> 出水震动
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<BP_CameraShakeAndForceFeedback_C>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出水震动));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出水震动), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/MobilityKit/Mech/Common/BP_Mech_CommonBuff.BP_Mech_CommonBuff_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Mech_CommonBuff_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Mech_CommonBuff_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_Mech_CommonBuff_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
