using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Animal;

[UnrealObjectPath("/Game/Aki/Character/NPC/Animal/ABP_BaseAnimal.ABP_BaseAnimal_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseAnimal_C : UKuroAnimInstance, IUnrealUObject, IUnrealObject, IBPI_AnimalEcological_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCurrentActionTime_FunctionParams
	{
		[FieldOffset(0)]
		public float ActionTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnFeedStart_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag GameplayTag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __FeedStart_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag GameplayTag;
	}

	public const string __ObjectPath = "/Game/Aki/Character/NPC/Animal/ABP_BaseAnimal.ABP_BaseAnimal_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_待机表演配置;

	private TArray<UAnimSequence>? _待机表演配置;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_角色网格体;

	internal static int __PropertyOffset_生态表现状态;

	internal static int __PropertyOffset_状态机初始化;

	internal static int __PropertyOffset_IdleActionIndex;

	internal static int __PropertyOffset_IdleAnim;

	internal static int __PropertyOffset_交互表演配置;

	private TArray<UAnimSequence>? _交互表演配置;

	internal static int __PropertyOffset_InteractActionIndex;

	internal static int __PropertyOffset_InteractAnim;

	internal static int __PropertyOffset_SightDirect;

	internal static int __PropertyOffset_SightLockMode;

	internal static int __PropertyOffset_WalkRunParam;

	internal static int __PropertyOffset_左右跑参数;

	internal static int __PropertyOffset_bHaveInput;

	internal static int __PropertyOffset_bIdleAction;

	internal static int __PropertyOffset_是否警觉;

	internal static int __PropertyOffset_是否起跑转身;

	internal static int __PropertyOffset_起跑左转;

	internal static int __PropertyOffset_bInteractAction;

	internal static int __PropertyOffset_受到攻击;

	internal static int __PropertyOffset_起飞;

	internal static int __PropertyOffset_bSitDown;

	internal static int __PropertyOffset_其他动作配置;

	private TMap<FGameplayTag, UAnimSequence>? _其他动作配置;

	internal static int __PropertyOffset_ActionTime;

	internal static int __PropertyOffset_材质配置;

	private TMap<FGameplayTag, TSoftObjectPtr<PD_CharacterControllerData_C>>? _材质配置;

	internal static int __PropertyOffset_蒙太奇表演配置;

	private TMap<FGameplayTag, UAnimMontage>? _蒙太奇表演配置;

	internal static int __PropertyOffset_支持急转身;

	internal static int __PropertyOffset_系统UI;

	internal static int __PropertyOffset_bGetDown;

	private static nint __GetCurrentActionTime_NativeFunctionPtr;

	private static nint __OnSystemUIStart_NativeFunctionPtr;

	private static nint __OnFeedStart_NativeFunctionPtr;

	private static nint __更新移动信息_NativeFunctionPtr;

	private static nint __处理动作优先级_NativeFunctionPtr;

	private static nint __OnUnderAttackStart_NativeFunctionPtr;

	private static nint __OnTakeOffStart_NativeFunctionPtr;

	private static nint __OnAlertStart_NativeFunctionPtr;

	private static nint __更新视线_NativeFunctionPtr;

	private static nint __OnInteractStart_NativeFunctionPtr;

	private static nint __更新特殊交互表演_NativeFunctionPtr;

	private static nint __更新交互表演_NativeFunctionPtr;

	private static nint __OnIdleStart_NativeFunctionPtr;

	private static nint __更新待机表演_NativeFunctionPtr;

	private static nint __AlertEnd_NativeFunctionPtr;

	private static nint __TakeOffEnd_NativeFunctionPtr;

	private static nint __UnderAttackEnd_NativeFunctionPtr;

	private static nint __IdleEnd_NativeFunctionPtr;

	private static nint __InteractEnd_NativeFunctionPtr;

	private static nint __NoneStateEnd_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __StateMachineInitializationComplete_NativeFunctionPtr;

	private static nint __NoneStateStart_NativeFunctionPtr;

	private static nint __InteractStart_NativeFunctionPtr;

	private static nint __IdleStart_NativeFunctionPtr;

	private static nint __UnderAttackStart_NativeFunctionPtr;

	private static nint __AlertStart_NativeFunctionPtr;

	private static nint __TakeOffStart_NativeFunctionPtr;

	private static nint __FeedStart_NativeFunctionPtr;

	private static nint __SystemUiStart_NativeFunctionPtr;

	private static nint __SystemUiEnd_NativeFunctionPtr;

	public TArray<UAnimSequence> 待机表演配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _待机表演配置 ?? (_待机表演配置 = new TArray<UAnimSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_待机表演配置, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UAnimSequence>(待机表演配置, value);
		}
	}

	public unsafe TsBaseCharacter? 角色蓝图
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsBaseCharacter>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USkeletalMeshComponent? 角色网格体
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色网格体));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色网格体), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<EAnimalEcologicalState> 生态表现状态
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EAnimalEcologicalState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_生态表现状态));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_生态表现状态), value);
		}
	}

	public unsafe bool 状态机初始化
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态机初始化);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态机初始化) = value;
		}
	}

	public unsafe int IdleActionIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleActionIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleActionIndex) = value;
		}
	}

	public unsafe UAnimSequence? IdleAnim
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleAnim));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleAnim), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UAnimSequence> 交互表演配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _交互表演配置 ?? (_交互表演配置 = new TArray<UAnimSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_交互表演配置, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UAnimSequence>(交互表演配置, value);
		}
	}

	public unsafe int InteractActionIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractActionIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractActionIndex) = value;
		}
	}

	public unsafe UAnimSequence? InteractAnim
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractAnim));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractAnim), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector SightDirect
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirect));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirect), value);
		}
	}

	public unsafe SightLockMode SightLockMode
	{
		get
		{
			return (SightLockMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockMode) = (sbyte)(int)value;
		}
	}

	public unsafe int WalkRunParam
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkRunParam);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkRunParam) = value;
		}
	}

	public unsafe float 左右跑参数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右跑参数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_左右跑参数) = value;
		}
	}

	public unsafe bool bHaveInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bHaveInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bHaveInput) = value;
		}
	}

	public unsafe bool bIdleAction
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleAction);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleAction) = value;
		}
	}

	public unsafe bool 是否警觉
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否警觉);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否警觉) = value;
		}
	}

	public unsafe bool 是否起跑转身
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否起跑转身);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否起跑转身) = value;
		}
	}

	public unsafe bool 起跑左转
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跑左转);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_起跑左转) = value;
		}
	}

	public unsafe bool bInteractAction
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bInteractAction);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bInteractAction) = value;
		}
	}

	public unsafe bool 受到攻击
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_受到攻击);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_受到攻击) = value;
		}
	}

	public unsafe bool 起飞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_起飞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_起飞) = value;
		}
	}

	public unsafe bool bSitDown
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSitDown);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSitDown) = value;
		}
	}

	public TMap<FGameplayTag, UAnimSequence> 其他动作配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _其他动作配置 ?? (_其他动作配置 = new TMap<FGameplayTag, UAnimSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_其他动作配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, UAnimSequence>(其他动作配置, value);
		}
	}

	public unsafe float ActionTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionTime) = value;
		}
	}

	public TMap<FGameplayTag, TSoftObjectPtr<PD_CharacterControllerData_C>> 材质配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _材质配置 ?? (_材质配置 = new TMap<FGameplayTag, TSoftObjectPtr<PD_CharacterControllerData_C>>(((UnrealObject)this).NativePtr + __PropertyOffset_材质配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, TSoftObjectPtr<PD_CharacterControllerData_C>>(材质配置, value);
		}
	}

	public TMap<FGameplayTag, UAnimMontage> 蒙太奇表演配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _蒙太奇表演配置 ?? (_蒙太奇表演配置 = new TMap<FGameplayTag, UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_蒙太奇表演配置, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, UAnimMontage>(蒙太奇表演配置, value);
		}
	}

	public unsafe bool 支持急转身
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_支持急转身);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_支持急转身) = value;
		}
	}

	public unsafe bool 系统UI
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_系统UI);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_系统UI) = value;
		}
	}

	public unsafe bool bGetDown
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bGetDown);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bGetDown) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/Animal/ABP_BaseAnimal.ABP_BaseAnimal_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseAnimal_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseAnimal_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetCurrentActionTime(ref float ActionTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetCurrentActionTime_FunctionParams* ptr = (__GetCurrentActionTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCurrentActionTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ActionTime = ActionTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetCurrentActionTime_NativeFunctionPtr, (void*)ptr);
		ActionTime = ptr->ActionTime;
	}

	[SkipLocalsInit]
	public unsafe virtual void OnSystemUIStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnSystemUIStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnFeedStart(FGameplayTag GameplayTag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnFeedStart_FunctionParams* ptr = (__OnFeedStart_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnFeedStart_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->GameplayTag, GameplayTag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnFeedStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新移动信息()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新移动信息_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 处理动作优先级()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __处理动作优先级_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnUnderAttackStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnUnderAttackStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnTakeOffStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnTakeOffStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnAlertStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnAlertStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新视线()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新视线_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnInteractStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnInteractStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新特殊交互表演()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新特殊交互表演_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新交互表演()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新交互表演_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnIdleStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnIdleStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新待机表演()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新待机表演_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AlertEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AlertEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TakeOffEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TakeOffEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UnderAttackEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UnderAttackEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void IdleEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IdleEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InteractEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InteractEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void NoneStateEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __NoneStateEnd_NativeFunctionPtr, (void*)null);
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
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void StateMachineInitializationComplete()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StateMachineInitializationComplete_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void NoneStateStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __NoneStateStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InteractStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InteractStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void IdleStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IdleStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UnderAttackStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UnderAttackStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AlertStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AlertStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TakeOffStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TakeOffStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void FeedStart(FGameplayTag GameplayTag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__FeedStart_FunctionParams* ptr = (__FeedStart_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__FeedStart_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->GameplayTag, GameplayTag);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __FeedStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SystemUiStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SystemUiStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SystemUiEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SystemUiEnd_NativeFunctionPtr, (void*)null);
	}

	protected ABP_BaseAnimal_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
