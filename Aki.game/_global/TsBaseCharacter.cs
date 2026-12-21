using System;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight.Manager;
using AkiClient.Game.Aki.CreatureTools;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Character/TsBaseCharacter.TsBaseCharacter_C")]
public class TsBaseCharacter : ABaseCharacter, IBPI_CreatureInterface_C, IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject, IUnrealUObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __BindGameplayEnableState_FunctionParams
	{
		[FieldOffset(0)]
		public bool gameplayEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetDitherEffect_FunctionParams
	{
		[FieldOffset(0)]
		public float dither;

		[FieldOffset(4)]
		public byte ditherType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __FightCommand_FunctionParams
	{
		[FieldOffset(0)]
		public bool isInAir;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __KuroSetMovementModeInBlueprint_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EMovementMode> newMovementMode;

		[FieldOffset(1)]
		public byte newCustomMode;

		[FieldOffset(8)]
		public FString context;
	}

	public bool OnMovementModeChanged;

	public bool? AbpGameplayEnableState;

	private CharacterDitherEffectController? DitherEffectControllerInternal;

	private int MovementModeInfoUid;

	private int Count;

	private bool Mutex;

	private Queue<SetMovementModeInfo>[]? MovementModeLayerInternal;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Character/TsBaseCharacter.TsBaseCharacter_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CharRenderingComponent;

	private static int __PropertyOffset_RenderType;

	private static int __PropertyOffset_TsCharacterDebugComponent;

	private static int __PropertyOffset_NavigationInvoker;

	private static int __PropertyOffset_InputComponentClass;

	private FSoftClassPath? _InputComponentClass;

	private static int __PropertyOffset_BasePlatform;

	private static int __PropertyOffset_EntityId;

	private static int __PropertyOffset_FightManager;

	private static int __PropertyOffset_DtHitEffect;

	private static int __PropertyOffset_DtBaseMovementSetting;

	private static int __PropertyOffset_DtNewBulletDataMain;

	private static int __PropertyOffset_DtCharacterPart;

	private static int __PropertyOffset_DtCameraConfig;

	private static int __PropertyOffset_BattleSockets;

	private TArray<FName>? _BattleSockets;

	private static int __PropertyOffset_NormalSockets;

	private TArray<FName>? _NormalSockets;

	private static int __PropertyOffset_WeaponInEffect;

	private static int __PropertyOffset_WeaponHideEffect;

	private static int __PropertyOffset_FkData;

	private static int __PropertyOffset_CharacterData;

	private static int __PropertyOffset_Camp;

	private static int __PropertyOffset_PhysicsClothSimulateEnable;

	private static int __PropertyOffset_PhysicsClothSimulateDisableOneFrame;

	private static int __PropertyOffset_CachePoseEnableOneFrame;

	private static int __PropertyOffset_CacheTime;

	private static int __PropertyOffset_DtGameplayAbpConfig;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe CharRenderingComponent? CharRenderingComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<CharRenderingComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharRenderingComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharRenderingComponent), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECharacterRenderingType RenderType
	{
		get
		{
			return *(ECharacterRenderingType*)(((UnrealObject)this).NativePtr + __PropertyOffset_RenderType);
		}
		set
		{
			*(ECharacterRenderingType*)(((UnrealObject)this).NativePtr + __PropertyOffset_RenderType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TsCharacterDebugComponent? TsCharacterDebugComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsCharacterDebugComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TsCharacterDebugComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TsCharacterDebugComponent), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UNavigationInvokerComponent? NavigationInvoker
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNavigationInvokerComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationInvoker));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationInvoker), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftClassPath InputComponentClass
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftClassPath obj = _InputComponentClass;
			if (obj == null)
			{
				FSoftClassPath val = new FSoftClassPath(((UnrealObject)this).NativePtr + __PropertyOffset_InputComponentClass, (UnrealObject)(object)this);
				FSoftClassPath val2 = val;
				_InputComponentClass = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_InputComponentClass, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe BP_BasePlatform_C? BasePlatform
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_BasePlatform_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BasePlatform));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BasePlatform), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int EntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe BP_FightManager_C? FightManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_FightManager_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightManager), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UDataTable? DtHitEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtHitEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtHitEffect), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UDataTable? DtBaseMovementSetting
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtBaseMovementSetting));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtBaseMovementSetting), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UDataTable? DtNewBulletDataMain
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtNewBulletDataMain));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtNewBulletDataMain), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UDataTable? DtCharacterPart
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtCharacterPart));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtCharacterPart), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UDataTable? DtCameraConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtCameraConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtCameraConfig), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FName> BattleSockets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BattleSockets ?? (_BattleSockets = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_BattleSockets, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FName> NormalSockets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NormalSockets ?? (_NormalSockets = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_NormalSockets, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? WeaponInEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponInEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponInEffect), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UEffectModelBase? WeaponHideEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponHideEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponHideEffect), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UPrimaryDataAsset? FkData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimaryDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FkData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FkData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UPrimaryDataAsset? CharacterData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimaryDataAsset>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECamp Camp
	{
		get
		{
			return *(ECamp*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camp);
		}
		set
		{
			*(ECamp*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camp) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool PhysicsClothSimulateEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PhysicsClothSimulateEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PhysicsClothSimulateEnable) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool PhysicsClothSimulateDisableOneFrame
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PhysicsClothSimulateDisableOneFrame);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PhysicsClothSimulateDisableOneFrame) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CachePoseEnableOneFrame
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePoseEnableOneFrame);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CachePoseEnableOneFrame) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CacheTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UDataTable? DtGameplayAbpConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtGameplayAbpConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DtGameplayAbpConfig), (IUnrealUObject)(object)value);
		}
	}

	public CharacterActorComponent? CharacterActorComponent { get; set; }

	public SimpleNpcActorComponent? SimpleNpcActorComponent { get; set; }

	public CharacterDitherEffectController DitherEffectController
	{
		get
		{
			return DitherEffectControllerInternal ?? (DitherEffectControllerInternal = new CharacterDitherEffectController((AActor)(object)this, CharRenderingComponent));
		}
		set
		{
			DitherEffectControllerInternal = value;
		}
	}

	public bool HasDitherEffectController => DitherEffectControllerInternal != null;

	private Queue<SetMovementModeInfo>[] MovementModeLayer
	{
		get
		{
			if (MovementModeLayerInternal == null)
			{
				MovementModeLayerInternal = new Queue<SetMovementModeInfo>[4]
				{
					new Queue<SetMovementModeInfo>(4),
					new Queue<SetMovementModeInfo>(4),
					new Queue<SetMovementModeInfo>(4),
					new Queue<SetMovementModeInfo>(4)
				};
			}
			return MovementModeLayerInternal;
		}
	}

	private SetMovementModeInfo? CurrentMovementParam { get; set; }

	public void SetEntityId(int entityId)
	{
		EntityId = entityId;
		((ABaseCharacter)this).EntityIdInternal = entityId;
	}

	public void TryAddTsAbilitySystemComponent()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (((ABaseCharacter)this).AbilitySystemComponent == null)
		{
			UActorComponent val = ((AActor)this).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBaseAbilitySystemComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			((ABaseCharacter)this).AbilitySystemComponent = (UBaseAbilitySystemComponent)(object)((val is UBaseAbilitySystemComponent) ? val : null);
		}
	}

	public void SetCamp(ECamp camp)
	{
		Camp = camp;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void K2_OnMovementModeChanged(EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_OnMovementModeChanged"), StaticClass(), ref num, ref num2))
		{
			K2_OnMovementModeChanged_Implementation(prevMovementMode, newMovementMode, prevCustomMode, newCustomMode);
			return;
		}
		__K2_OnMovementModeChanged_FunctionParams* ptr = (__K2_OnMovementModeChanged_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_OnMovementModeChanged_FunctionParams)ptr).PrevMovementMode = (TEnumAsByte<EMovementMode>)(byte)prevMovementMode;
		((__K2_OnMovementModeChanged_FunctionParams)ptr).NewMovementMode = (TEnumAsByte<EMovementMode>)(byte)newMovementMode;
		((__K2_OnMovementModeChanged_FunctionParams)ptr).PrevCustomMode = prevCustomMode;
		((__K2_OnMovementModeChanged_FunctionParams)ptr).NewCustomMode = newCustomMode;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void K2_OnMovementModeChanged_Implementation(EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterActorComponent != null)
		{
			OnMovementModeChanged = true;
			EventSystem.Instance.EmitWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)CharacterActorComponent).Entity, EEventName.CharMovementModeChanged, ((ObjectBase)((EntityComponent)CharacterActorComponent).Entity).Id, prevMovementMode, newMovementMode, prevCustomMode, newCustomMode);
			OnMovementModeChanged = false;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void BindGameplayEnableState(ref bool gameplayEnable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("BindGameplayEnableState"), StaticClass(), ref num, ref num2))
		{
			BindGameplayEnableState_Implementation(ref gameplayEnable);
			return;
		}
		__BindGameplayEnableState_FunctionParams* ptr = (__BindGameplayEnableState_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->gameplayEnable = gameplayEnable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		gameplayEnable = ptr->gameplayEnable;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void BindGameplayEnableState_Implementation(ref bool gameplayEnable)
	{
		AbpGameplayEnableState = gameplayEnable;
	}

	public void SetGameplayEnableState(bool enable)
	{
		if (AbpGameplayEnableState.HasValue)
		{
			AbpGameplayEnableState = enable;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceivePossessed(AController? newController)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceivePossessed"), StaticClass(), ref num, ref num2))
		{
			ReceivePossessed_Implementation(newController);
			return;
		}
		__ReceivePossessed_FunctionParams* ptr = (__ReceivePossessed_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceivePossessed_FunctionParams)ptr).NewController = ((newController != null) ? ((UnrealObject)newController).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceivePossessed_Implementation(AController? newController)
	{
		if (CharacterActorComponent != null && newController is BP_CharacterController_C)
		{
			EventSystem.Instance.EmitWithTarget<Entity, AController>(((EntityComponent)CharacterActorComponent).Entity, EEventName.CharPossessed, ((EntityComponent)CharacterActorComponent).Entity, newController);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveUnpossessed(AController? oldController)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveUnpossessed"), StaticClass(), ref num, ref num2))
		{
			ReceiveUnpossessed_Implementation(oldController);
			return;
		}
		__ReceiveUnpossessed_FunctionParams* ptr = (__ReceiveUnpossessed_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveUnpossessed_FunctionParams)ptr).OldController = ((oldController != null) ? ((UnrealObject)oldController).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveUnpossessed_Implementation(AController? oldController)
	{
		if (CharacterActorComponent != null && oldController is BP_CharacterController_C)
		{
			EventSystem.Instance.EmitWithTarget<Entity, AController>(((EntityComponent)CharacterActorComponent).Entity, EEventName.CharUnpossessed, ((EntityComponent)CharacterActorComponent).Entity, oldController);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual int GetEntityId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetEntityId"), StaticClass(), ref num, ref num2))
		{
			return GetEntityId_Implementation();
		}
		__GetEntityId_FunctionParams* ptr = (__GetEntityId_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected int GetEntityId_Implementation()
	{
		return ((IBPI_CreatureInterface_C)this).GetEntityId();
	}

	int IBPI_CreatureInterface_C.GetEntityId()
	{
		if (CharacterActorComponent != null)
		{
			return ((ObjectBase)((EntityComponent)CharacterActorComponent).Entity).Id;
		}
		if (SimpleNpcActorComponent != null)
		{
			return ((ObjectBase)((EntityComponent)SimpleNpcActorComponent).Entity).Id;
		}
		return 0;
	}

	public int GetEntityIdNoBlueprint()
	{
		if (CharacterActorComponent != null)
		{
			return ((ObjectBase)((EntityComponent)CharacterActorComponent).Entity).Id;
		}
		if (SimpleNpcActorComponent != null)
		{
			return ((ObjectBase)((EntityComponent)SimpleNpcActorComponent).Entity).Id;
		}
		return 0;
	}

	public Entity? GetEntityNoBlueprint()
	{
		Entity result = null;
		if (CharacterActorComponent != null)
		{
			result = ((EntityComponent)CharacterActorComponent).Entity;
		}
		else if (SimpleNpcActorComponent != null)
		{
			result = ((EntityComponent)SimpleNpcActorComponent).Entity;
		}
		return result;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Initialize()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Initialize"), StaticClass(), ref num, ref num2))
		{
			Initialize_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Initialize_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDitherEffect(float dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDitherEffect"), StaticClass(), ref num, ref num2))
		{
			SetDitherEffect_Implementation(dither, ditherType);
			return;
		}
		__SetDitherEffect_FunctionParams* ptr = (__SetDitherEffect_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->dither = dither;
		ptr->ditherType = (byte)ditherType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDitherEffect_Implementation(float dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		if (HasDitherEffectController)
		{
			DitherEffectController?.SetDitherEffect(dither, ditherType);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void K2_UpdateCustomMovement(float delta)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_UpdateCustomMovement"), StaticClass(), ref num, ref num2))
		{
			K2_UpdateCustomMovement_Implementation(delta);
			return;
		}
		__K2_UpdateCustomMovement_FunctionParams* ptr = (__K2_UpdateCustomMovement_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_UpdateCustomMovement_FunctionParams)ptr).DeltaTime = delta;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void K2_UpdateCustomMovement_Implementation(float delta)
	{
		switch (((ACharacter)this).CharacterMovement.CustomMovementMode)
		{
		case 0:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveClimb, delta);
			break;
		case 1:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveSwim, delta);
			break;
		case 2:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveGlide, delta);
			break;
		case 3:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMovePendulum, delta);
			break;
		case 4:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveSlide, delta);
			break;
		case 5:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveWalkOnWater, delta);
			break;
		case 6:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveCatapult, delta);
			break;
		case 7:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveSoar, delta);
			break;
		case 8:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveSki, delta);
			break;
		case 9:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveRoll, delta);
			break;
		case 10:
		{
			CharacterActorComponent? characterActorComponent = CharacterActorComponent;
			if (characterActorComponent != null)
			{
				((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterKiteComponent>()?.KiteMove(delta);
			}
			break;
		}
		case 12:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveRailSlide, delta);
			break;
		case 11:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveRide, delta);
			break;
		case 15:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveFloating, delta);
			break;
		case 13:
			EventSystem.Instance.EmitWithTarget(((EntityComponent)CharacterActorComponent).Entity, EEventName.CustomMoveSplineClimb, delta);
			break;
		case 14:
			break;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void FightCommand(bool isInAir)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("FightCommand"), StaticClass(), ref num, ref num2))
		{
			FightCommand_Implementation(isInAir);
			return;
		}
		__FightCommand_FunctionParams* ptr = (__FightCommand_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->isInAir = isInAir;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void FightCommand_Implementation(bool isInAir)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveDestroyed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseCharacter) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveDestroyed"), StaticClass(), ref num, ref num2))
		{
			ReceiveDestroyed_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveDestroyed_Implementation()
	{
		if (ObjectUtils.IsValid((UObject)(object)this))
		{
			CharRenderingComponent = null;
			NavigationInvoker = null;
			InputComponentClass = null;
			FightManager = null;
			DtHitEffect = null;
			DtBaseMovementSetting = null;
			DtNewBulletDataMain = null;
			DtCharacterPart = null;
			WeaponInEffect = null;
			WeaponHideEffect = null;
			FkData = null;
			CharacterData = null;
			CharacterActorComponent = null;
			DitherEffectControllerInternal = null;
			TsCharacterDebugComponent?.Destroy();
			TsCharacterDebugComponent = null;
		}
	}

	public void KuroSetMovementMode(SetMovementModeInfo @params)
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		if (((ACharacter)this).CharacterMovement == null)
		{
			return;
		}
		int num = 0;
		if (CharacterActorComponent != null)
		{
			num = ((ObjectBase)((EntityComponent)CharacterActorComponent).Entity).Id;
		}
		else if (SimpleNpcActorComponent != null)
		{
			num = ((ObjectBase)((EntityComponent)SimpleNpcActorComponent).Entity).Id;
		}
		if (Mutex)
		{
			if (Count > 3)
			{
				Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[SetMovementMode] 产生嵌套循环层数过高，不往后执行", new ReadOnlySpan<(string, object)>(("EntityId", (object)num)));
				return;
			}
			@params.Uid = MovementModeInfoUid++;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray9<(string, object)> buffer = default;
			buffer[0] = ("EntityId", num);
			buffer[1] = ("UID", @params.Uid);
			buffer[2] = ("Count", Count);
			buffer[3] = ("Mode", @params.Mode);
			buffer[4] = ("Context", @params.Context);
			buffer[5] = ("CustomMode", @params.CustomMode);
			buffer[6] = ("now Mode", CurrentMovementParam?.Mode);
			buffer[7] = ("now Context", CurrentMovementParam?.Context);
			buffer[8] = ("now CustomMode", CurrentMovementParam?.CustomMode);
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[SetMovementMode] 产生嵌套设置，加入队列", (ReadOnlySpan<(string, object)>)buffer);
			MovementModeLayer[Count].Push(@params);
			return;
		}
		Mutex = true;
		Count++;
		CurrentMovementParam = @params;
		TEnumAsByte<EMovementMode> movementMode = ((ACharacter)this).CharacterMovement.MovementMode;
		byte customMovementMode = ((ACharacter)this).CharacterMovement.CustomMovementMode;
		if (movementMode != TEnumAsByte<EMovementMode>.op_Implicit(@params.Mode) || customMovementMode != @params.CustomMode)
		{
			_ = @params.Mode;
			_ = 3;
		}
		((ACharacter)this).CharacterMovement.SetMovementMode(@params.Mode, @params.CustomMode);
		if (@params.Callback != null)
		{
			try
			{
				@params.Callback();
			}
			catch (Exception ex)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", num);
				buffer2[1] = ("Error", ex.Message);
				buffer2[2] = ("Context", @params.Context);
				instance2.ErrorWithStack((ELogModule)29, (ELogAuthor)43, "[SetMovementMode] 回调执行异常", ex, (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		Mutex = false;
		int count = Count;
		if (count <= 3)
		{
			while (!MovementModeLayer[count].Empty)
			{
				SetMovementModeInfo setMovementModeInfo = MovementModeLayer[count].Pop();
				KuroSetMovementMode(setMovementModeInfo);
			}
		}
		Count--;
		CurrentMovementParam = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public void KuroSetMovementModeInBlueprint(TEnumAsByte<EMovementMode> newMovementMode, byte newCustomMode, string context)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = TEnumAsByte<EMovementMode>.op_Implicit(newMovementMode),
			CustomMode = newCustomMode,
			Context = context
		});
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Character/TsBaseCharacter.TsBaseCharacter_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsBaseCharacter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsBaseCharacter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsBaseCharacter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_OnMovementModeChanged_Implementation(__K2_OnMovementModeChanged_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		EMovementMode prevMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(((__K2_OnMovementModeChanged_FunctionParams)__Params).PrevMovementMode);
		EMovementMode newMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(((__K2_OnMovementModeChanged_FunctionParams)__Params).NewMovementMode);
		K2_OnMovementModeChanged_Implementation(prevMovementMode, newMovementMode, ((__K2_OnMovementModeChanged_FunctionParams)__Params).PrevCustomMode, ((__K2_OnMovementModeChanged_FunctionParams)__Params).NewCustomMode);
	}

	protected unsafe virtual void __CPPCALL_BindGameplayEnableState_Implementation(__BindGameplayEnableState_FunctionParams* __Params)
	{
		BindGameplayEnableState_Implementation(ref __Params->gameplayEnable);
	}

	protected unsafe virtual void __CPPCALL_ReceivePossessed_Implementation(__ReceivePossessed_FunctionParams* __Params)
	{
		AController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(((__ReceivePossessed_FunctionParams)__Params).NewController);
		ReceivePossessed_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_ReceiveUnpossessed_Implementation(__ReceiveUnpossessed_FunctionParams* __Params)
	{
		AController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(((__ReceiveUnpossessed_FunctionParams)__Params).OldController);
		ReceiveUnpossessed_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_GetEntityId_Implementation(__GetEntityId_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityId_Implementation();
	}

	protected virtual void __CPPCALL_Initialize_Implementation()
	{
		Initialize_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetDitherEffect_Implementation(__SetDitherEffect_FunctionParams* __Params)
	{
		ECharacterDitherType ditherType = (ECharacterDitherType)__Params->ditherType;
		SetDitherEffect_Implementation(__Params->dither, ditherType);
	}

	protected unsafe virtual void __CPPCALL_K2_UpdateCustomMovement_Implementation(__K2_UpdateCustomMovement_FunctionParams* __Params)
	{
		K2_UpdateCustomMovement_Implementation(((__K2_UpdateCustomMovement_FunctionParams)__Params).DeltaTime);
	}

	protected unsafe virtual void __CPPCALL_FightCommand_Implementation(__FightCommand_FunctionParams* __Params)
	{
		FightCommand_Implementation(__Params->isInAir);
	}

	protected virtual void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		ReceiveDestroyed_Implementation();
	}

	protected unsafe virtual void __CPPCALL_KuroSetMovementModeInBlueprint_Implementation(__KuroSetMovementModeInBlueprint_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		KuroSetMovementModeInBlueprint(__Params->newMovementMode, __Params->newCustomMode, context);
	}
}
