using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Monster.Common;

[UnrealObjectPath("/Game/Aki/Character/Monster/Common/ABP_MonsterCommon.ABP_MonsterCommon_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_MonsterCommon_C : UKuroAnimInstanceMonster, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __PlayShakeFX_FunctionParams
	{
		[FieldOffset(0)]
		public int Section;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Monster/Common/ABP_MonsterCommon.ABP_MonsterCommon_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __NewEventDispatcher_0__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_As_Base_Character;

	internal static int __PropertyOffset_NewEventDispatcher_0;

	private NewEventDispatcher_0? _NewEventDispatcher_0;

	internal static int __PropertyOffset_Increment;

	internal static int __PropertyOffset_CameraMode;

	internal static int __PropertyOffset_Assist_Limit;

	internal static int __PropertyOffset_Sight_Bone_Name;

	internal static int __PropertyOffset_Begin_Bone_Name;

	internal static int __PropertyOffset_End_Bone_Name;

	internal static int __PropertyOffset_ShakeAlpha;

	internal static int __PropertyOffset_ShakeRange;

	internal static int __PropertyOffset_HitMaterial;

	private TArray<PD_CharacterControllerData_C>? _HitMaterial;

	internal static int __PropertyOffset_ToughDecreaseValue;

	internal static int __PropertyOffset_CachedTagContainer;

	private FGameplayTagContainer? _CachedTagContainer;

	internal static int __PropertyOffset_TestFkBoolean;

	internal static int __PropertyOffset_ShakeCurve;

	internal static int __PropertyOffset_大体型怪物;

	internal static int __PropertyOffset_仇恨当前对象;

	internal static int __PropertyOffset_Bone_Name;

	internal static int __PropertyOffset_Ts逻辑变量集;

	private static nint __初始化绑定_Tag_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __PlayShakeFX_NativeFunctionPtr;

	private static nint __OnComponentStart_NativeFunctionPtr;

	private static nint __TestFk_NativeFunctionPtr;

	public unsafe TsBaseCharacter? As_Base_Character
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_As_Base_Character));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_As_Base_Character), (IUnrealUObject)(object)value);
		}
	}

	public NewEventDispatcher_0 NewEventDispatcher_0
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NewEventDispatcher_0 ?? (_NewEventDispatcher_0 = new NewEventDispatcher_0(((UnrealObject)this).NativePtr + __PropertyOffset_NewEventDispatcher_0, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_NewEventDispatcher_0, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe int Increment
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Increment);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Increment) = value;
		}
	}

	public unsafe SightLockMode CameraMode_DEPRECATED
	{
		get
		{
			return (SightLockMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraMode) = (sbyte)(int)value;
		}
	}

	public unsafe float Assist_Limit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Assist_Limit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Assist_Limit) = value;
		}
	}

	public unsafe FName Sight_Bone_Name
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sight_Bone_Name));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sight_Bone_Name), value);
		}
	}

	public unsafe FName Begin_Bone_Name
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Begin_Bone_Name));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Begin_Bone_Name), value);
		}
	}

	public unsafe FName End_Bone_Name
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_End_Bone_Name));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_End_Bone_Name), value);
		}
	}

	public unsafe float ShakeAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShakeAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShakeAlpha) = value;
		}
	}

	public unsafe int ShakeRange
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShakeRange);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShakeRange) = value;
		}
	}

	public TArray<PD_CharacterControllerData_C> HitMaterial
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HitMaterial ?? (_HitMaterial = new TArray<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_HitMaterial, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<PD_CharacterControllerData_C>(HitMaterial, value);
		}
	}

	public unsafe float ToughDecreaseValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToughDecreaseValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToughDecreaseValue) = value;
		}
	}

	public FGameplayTagContainer CachedTagContainer
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _CachedTagContainer;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_CachedTagContainer, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_CachedTagContainer = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CachedTagContainer, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool TestFkBoolean
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TestFkBoolean);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TestFkBoolean) = value;
		}
	}

	public unsafe UCurveFloat? ShakeCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShakeCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ShakeCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 大体型怪物
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_大体型怪物);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_大体型怪物) = value;
		}
	}

	public unsafe TsBaseCharacter? 仇恨当前对象
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨当前对象));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_仇恨当前对象), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName Bone_Name
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Bone_Name));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Bone_Name), value);
		}
	}

	public unsafe BP_ABPLogicParams_C? Ts逻辑变量集
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_ABPLogicParams_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ts逻辑变量集));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ts逻辑变量集), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Monster/Common/ABP_MonsterCommon.ABP_MonsterCommon_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_MonsterCommon_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_MonsterCommon_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 初始化绑定_Tag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __初始化绑定_Tag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintInitializeAnimation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintInitializeAnimation_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayShakeFX(int Section)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__PlayShakeFX_FunctionParams* ptr = (__PlayShakeFX_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayShakeFX_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Section = Section;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayShakeFX_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnComponentStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnComponentStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TestFk()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TestFk_NativeFunctionPtr, (void*)null);
	}

	protected ABP_MonsterCommon_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
