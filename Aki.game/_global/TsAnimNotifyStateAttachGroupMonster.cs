using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAttachGroupMonster.TsAnimNotifyStateAttachGroupMonster_C")]
public class TsAnimNotifyStateAttachGroupMonster : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const float MAX_ANIM_TIME = 9999f;

	private string ATTACH_SOCKET_NAME = ((object)CharacterNameDefines.Instance.ROOT/*cast due to constrained. prefix*/).ToString();

	private static bool IsInit;

	private static Dictionary<AActor, AttachGroupMonsterParams>? CacheMap;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector1;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAttachGroupMonster.TsAnimNotifyStateAttachGroupMonster_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_GameplayTag;

	private static int __PropertyOffset_AttachSocketName;

	private static int __PropertyOffset_AttachSocketOffset;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag GameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayTag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName AttachSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector AttachSocketOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocketOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocketOffset), value);
		}
	}

	static TsAnimNotifyStateAttachGroupMonster()
	{
		TmpVector1 = Vector.Create();
		TmpVector2 = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsInit = false;
		CacheMap = new Dictionary<AActor, AttachGroupMonsterParams>();
	}

	public static void ResetStaticDefaultValue()
	{
		IsInit = false;
		CacheMap = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterActorComponent == null || !characterActorComponent.IsAutonomousProxy)
		{
			return false;
		}
		EntityHandle entityHandle = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseGroupAiComponent>()?.GetEcologyAttachTarget();
		WorldEntity worldEntity = entityHandle?.Entity;
		if (entityHandle == null || !entityHandle.Valid || worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return false;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		CharacterAttachComponent component2 = ((Entity)worldEntity).GetComponent<CharacterAttachComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		Entity? entityNoBlueprint = (owner as TsBaseCharacter).GetEntityNoBlueprint();
		CharacterAttachComponent characterAttachComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterAttachComponent>() : null);
		if (characterAttachComponent == null || !((EntityComponent)characterAttachComponent).Valid)
		{
			return false;
		}
		CharacterPartComponent component3 = ((Entity)worldEntity).GetComponent<CharacterPartComponent>();
		if (component3 == null || !((EntityComponent)component3).Valid)
		{
			return false;
		}
		AttachSocketName = GetAttachSocketName();
		CharacterPart partByCombineBoneName = component3.GetPartByCombineBoneName(((object)AttachSocketName/*cast due to constrained. prefix*/).ToString());
		if (partByCombineBoneName == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "部位表中不存在合体部位配置", new ReadOnlySpan<(string, object)>(("AttachSocketName", (object)AttachSocketName)));
			return false;
		}
		AttachGroupMonsterParams attachGroupMonsterParams = new AttachGroupMonsterParams();
		attachGroupMonsterParams.Initialize(characterActorComponent, GetAttachTargetLocation(component), totalDuration);
		Initialize();
		CacheMap.Add(owner, attachGroupMonsterParams);
		characterAttachComponent.StartAttachToTarget(entityHandle, AttachSocketName, AttachSocketOffset, partByCombineBoneName.Index, GameplayTag);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyTick(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float frameDeltaTime)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.IsAutonomousProxy)
		{
			return false;
		}
		CharacterAnimationComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAnimationComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		WorldEntity worldEntity = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseGroupAiComponent>()?.GetEcologyAttachTarget()?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return false;
		}
		CharacterAttachComponent component2 = ((Entity)worldEntity).GetComponent<CharacterAttachComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		CharacterActorComponent component3 = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component3 == null || !((EntityComponent)component3).Valid)
		{
			return false;
		}
		if (!CacheMap.TryGetValue(owner, out AttachGroupMonsterParams value))
		{
			return false;
		}
		value.UpdateAttachLocation(characterActorComponent, GetAttachTargetLocation(component3));
		characterActorComponent.AddActorWorldOffset(value.StepFrameLocationOffset(characterActorComponent, frameDeltaTime).ToUeVector(false), "TsAnimNotifyStateAttachGroupMonster", sweep: false);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.IsAutonomousProxy)
		{
			return false;
		}
		WorldEntity worldEntity = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseGroupAiComponent>()?.GetEcologyAttachTarget()?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return false;
		}
		CharacterAttachComponent component = ((Entity)worldEntity).GetComponent<CharacterAttachComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		CharacterActorComponent component2 = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		Entity? entityNoBlueprint = (owner as TsBaseCharacter).GetEntityNoBlueprint();
		CharacterAttachComponent characterAttachComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterAttachComponent>() : null);
		if (characterAttachComponent == null || !((EntityComponent)characterAttachComponent).Valid)
		{
			return false;
		}
		if (!CacheMap.TryGetValue(owner, out AttachGroupMonsterParams value))
		{
			return false;
		}
		long? preMessageId = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseBuffComponent>().CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotifyState)this).exportIndex);
		value.UpdateAttachLocation(characterActorComponent, GetAttachTargetLocation(component2));
		characterActorComponent.AddActorWorldOffset(value.StepFrameLocationOffset(characterActorComponent, 9999f).ToUeVector(false), "TsAnimNotifyStateAttachGroupMonster", sweep: false);
		characterAttachComponent.AttachToTarget(CharacterModel.Instance.GetHandleByEntity((Entity?)(object)worldEntity), preMessageId, isSendToServer: true);
		CacheMap?.Remove(owner);
		return true;
	}

	private FName GetAttachSocketName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (AttachSocketName == FName.op_Implicit((string)null) || StringUtils.IsNothing(((object)AttachSocketName/*cast due to constrained. prefix*/).ToString()))
		{
			return new FName(ATTACH_SOCKET_NAME);
		}
		return AttachSocketName;
	}

	private Vector GetAttachTargetLocation(CharacterActorComponent targetActorComp)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector1;
		FVector attachSocketOffset = AttachSocketOffset;
		tmpVector.FromUeVector(ref attachSocketOffset);
		Vector tmpVector2 = TmpVector2;
		FVectorDouble socketLocation = targetActorComp.GetSocketLocation(AttachSocketName);
		tmpVector2.DeepCopy(ref socketLocation);
		TmpVector2.AdditionEqual(TmpVector1);
		return TmpVector2;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "绑定到怪物组队长身上";
	}

	private static void Initialize()
	{
		if (!IsInit)
		{
			CacheMap = new Dictionary<AActor, AttachGroupMonsterParams>();
			IsInit = true;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAttachGroupMonster.TsAnimNotifyStateAttachGroupMonster_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateAttachGroupMonster()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateAttachGroupMonster(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateAttachGroupMonster(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyBegin(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyTick(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyEnd(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName());
	}
}
