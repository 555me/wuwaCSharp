using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Module;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSceneInteract.TsAnimNotifyStateSceneInteract_C")]
public class TsAnimNotifyStateSceneInteract : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private const float MAX_ENABLE_TIME = 20000f;

	private readonly Dictionary<USkeletalMeshComponent, int> HandleMap = new Dictionary<USkeletalMeshComponent, int>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSceneInteract.TsAnimNotifyStateSceneInteract_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SocketName;

	private static int __PropertyOffset_DataAssetRef;

	private TSoftObjectPtr<BP_SceneBattleInteract_C>? _DataAssetRef;

	private static int __PropertyOffset_QualityRequire;

	private static int __PropertyOffset_IgnoreCommonWeapon;

	private static int __PropertyOffset_ShieldWaterMoveEffect;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName SocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<BP_SceneBattleInteract_C> DataAssetRef
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DataAssetRef ?? (_DataAssetRef = new TSoftObjectPtr<BP_SceneBattleInteract_C>(((UnrealObject)this).NativePtr + __PropertyOffset_DataAssetRef, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_DataAssetRef, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int QualityRequire
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_QualityRequire);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_QualityRequire) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IgnoreCommonWeapon
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreCommonWeapon);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreCommonWeapon) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ShieldWaterMoveEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShieldWaterMoveEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShieldWaterMoveEffect) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSceneInteract) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if (DataAssetRef == (TSoftObjectPtr<BP_SceneBattleInteract_C>)null)
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		bool flag = owner is TsBaseCharacter;
		bool flag2 = owner is TsBaseVehicle;
		if (flag | flag2)
		{
			if (!SceneBattleInteractModel.Instance.Open)
			{
				return false;
			}
			if (QualityRequire > 0)
			{
				int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY);
				if (!currentValue.HasValue || currentValue.Value < 3)
				{
					return false;
				}
			}
			BP_SceneBattleInteract_C bP_SceneBattleInteract_C = ResourceSystem.Instance.Load<BP_SceneBattleInteract_C>(((FSoftObjectPtr)DataAssetRef).ToAssetPathName(), "js_undefined");
			if (bP_SceneBattleInteract_C == null)
			{
				return false;
			}
			SceneBattleInteractEffect sceneBattleInteractEffect = SceneBattleInteractModel.Instance.CreateSceneBattleInteract(bP_SceneBattleInteract_C);
			if (sceneBattleInteractEffect != null)
			{
				int id = sceneBattleInteractEffect.Id;
				sceneBattleInteractEffect.SetDispatchWeaponEventEnable(enable: true);
				sceneBattleInteractEffect.SetUpdateLocationSocket((UMeshComponent)(object)meshComp, FNameUtil.IsNothing(SocketName) ? FNameUtil.EMPTY : SocketName);
				sceneBattleInteractEffect.SetEnable(enable: true, 20000f);
				sceneBattleInteractEffect.SetIgnoreCommonWeapon(IgnoreCommonWeapon);
				HandleMap[meshComp] = id;
				if (flag)
				{
					ESceneBattleInteractEntityType eSceneBattleInteractEntityType = (ESceneBattleInteractEntityType)TEnumAsByte<AkiClient.Game.Aki.Core.Fight.ESceneBattleInteractEntityType>.op_Implicit(bP_SceneBattleInteract_C.EntityType);
					if (eSceneBattleInteractEntityType == ESceneBattleInteractEntityType.Player || eSceneBattleInteractEntityType == ESceneBattleInteractEntityType.Summoned)
					{
						TsBaseCharacter obj = owner as TsBaseCharacter;
						object obj2;
						if (obj == null)
						{
							obj2 = null;
						}
						else
						{
							CharacterActorComponent? characterActorComponent = obj.CharacterActorComponent;
							obj2 = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
						}
						Entity val = (Entity)obj2;
						if (val != null && ((ObjectBase)val).Valid)
						{
							if (eSceneBattleInteractEntityType == ESceneBattleInteractEntityType.Summoned)
							{
								long? num = val.GetComponent<CreatureDataComponent>()?.GetSummonerId();
								if (num.HasValue && num.Value != 0L)
								{
									int entityId = CreatureModel.Instance.GetEntityId(num.Value);
									sceneBattleInteractEffect.BindEntityId(entityId);
								}
							}
							else
							{
								sceneBattleInteractEffect.BindEntityId(((ObjectBase)val).Id);
							}
						}
					}
				}
				if (ShieldWaterMoveEffect)
				{
					Entity val2 = (owner as TsBaseCharacter)?.GetEntityNoBlueprint() ?? (owner as TsBaseVehicle)?.GetEntityNoBlueprint();
					if (val2 != null && ((ObjectBase)val2).Valid)
					{
						BaseTagComponent component = val2.GetComponent<BaseTagComponent>();
						if (component != null)
						{
							component.TagContainer.UpdateExactTag(ETagChannel.Anim, GameplayTagDefine.EGameplayTagId["GameplayEffect.ShieldWaterMoveEffect"], 1);
							return true;
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSceneInteract) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (DataAssetRef == (TSoftObjectPtr<BP_SceneBattleInteract_C>)null)
		{
			return false;
		}
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter && HandleMap.TryGetValue(meshComp, out var value) && value != 0)
		{
			if (SceneBattleInteractModel.Instance.Open)
			{
				SceneBattleInteractModel.Instance.DestroySceneBattleInteract(value);
			}
			HandleMap.Remove(meshComp);
			if (ShieldWaterMoveEffect)
			{
				CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
				Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
				if (val != null && ((ObjectBase)val).Valid)
				{
					BaseTagComponent component = val.GetComponent<BaseTagComponent>();
					if (component != null)
					{
						component.TagContainer.UpdateExactTag(ETagChannel.Anim, GameplayTagDefine.EGameplayTagId["GameplayEffect.ShieldWaterMoveEffect"], -1);
						return true;
					}
				}
			}
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateSceneInteract) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "场景物件交互";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSceneInteract.TsAnimNotifyStateSceneInteract_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateSceneInteract()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateSceneInteract(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateSceneInteract(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
