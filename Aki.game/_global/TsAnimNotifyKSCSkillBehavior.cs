using System;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyKSCSkillBehavior.TsAnimNotifyKSCSkillBehavior_C")]
public class TsAnimNotifyKSCSkillBehavior : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyKSCSkillBehavior.TsAnimNotifyKSCSkillBehavior_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Action;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe KscBpDataBase? Action
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<KscBpDataBase>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Action));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Action), (IUnrealUObject)(object)value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyKSCSkillBehavior) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		KscBpDataBase action = Action;
		if (action == null)
		{
			Warn((UObject?)(object)((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null), "KSC技能行为执行失败: 未配置Action");
			return false;
		}
		if (action is KscSkillData action2)
		{
			return ExecuteSkillAction(meshComp, action2);
		}
		if (action is KscBulletData action3)
		{
			return ExecuteBulletAction(meshComp, action3);
		}
		Warn((UObject?)(object)((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null), "KSC技能行为执行失败: 未支持的Action类型", ("action", action));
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
		if (((object)this).GetType() == typeof(TsAnimNotifyKSCSkillBehavior) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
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
		return "KSC技能行为";
	}

	private bool ExecuteSkillAction(USkeletalMeshComponent meshComp, KscSkillData action)
	{
		KscNotifyCharacterContext characterContext = GetCharacterContext(meshComp, "技能");
		if (characterContext == null)
		{
			return false;
		}
		TowerDefensePlayerController.DoSkill(characterContext.Entity, action.SkillIndex);
		return true;
	}

	private bool ExecuteBulletAction(USkeletalMeshComponent meshComp, KscBulletData action)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		if (action.BulletConfigId <= 0)
		{
			Warn((UObject?)(object)((UActorComponent)meshComp).GetOwner(), "KSC子弹行为执行失败: BulletConfigId非法", ("BulletConfigId", action.BulletConfigId));
			return false;
		}
		KscNotifyCharacterContext characterContext = GetCharacterContext(meshComp, "子弹");
		if (characterContext == null)
		{
			return false;
		}
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		if (kuroBulletWorld == null)
		{
			Warn((UObject?)(object)characterContext.Owner, "KSC子弹行为执行失败: BulletWorld不存在");
			return false;
		}
		long? num = characterContext.Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		if (!num.HasValue || num == 0)
		{
			Warn((UObject?)(object)characterContext.Owner, "KSC子弹行为执行失败: 无法获取CreatureDataId", ("entityId", ((ObjectBase)characterContext.Entity).Id));
			return false;
		}
		AKSC_Entity kscEntityHandle = KuroSimpleCombatController.Instance.GetKscEntityHandle(num.Value);
		if (kscEntityHandle == null)
		{
			Warn((UObject?)(object)characterContext.Owner, "KSC子弹行为执行失败: 无已绑定的KSC实体", ("creatureId", num.Value), ("hasSubModel", KuroSimpleCombatController.Instance.CurSubModel != null));
			return false;
		}
		UObject val = kuroBulletWorld.PoolGet(UKSC_Bullet_Context.StaticClass());
		UKSC_Bullet_Context val2 = (UKSC_Bullet_Context)(object)((val is UKSC_Bullet_Context) ? val : null);
		if (val2 == null)
		{
			Warn((UObject?)(object)characterContext.Owner, "KSC子弹行为执行失败: 无法从BulletWorld对象池获取BulletContext");
			return false;
		}
		val2.Owner = new TWeakObjectPtr<AKSC_Entity>(kscEntityHandle);
		val2.SkillTargetEntityId = 0;
		FBulletSpawnParams val3 = new FBulletSpawnParams();
		val3.InitialTransform = ResolveBulletSpawnTransform(meshComp, characterContext.Owner, action);
		kuroBulletWorld.CreateBullet((IBulletContext)(object)val2, (long)action.BulletConfigId, ref val3);
		return true;
	}

	private FTransformDouble ResolveBulletSpawnTransform(USkeletalMeshComponent meshComp, TsBaseCharacter owner, KscBulletData action)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble result = ((AActor)owner).D_GetTransform();
		string meshComponentName = action.LaunchMeshComponentName.Trim();
		string text = action.LaunchBoneOrSocketName.Trim();
		if (text.Length == 0)
		{
			return result;
		}
		USkeletalMeshComponent val = FindLaunchMeshComponent(owner, meshComp, meshComponentName);
		if (val == null)
		{
			Warn((UObject?)(object)owner, "KSC子弹行为执行警告: 发射骨骼网格体不存在，回退RootTransform", ("LaunchMeshComponentName", action.LaunchMeshComponentName), ("LaunchBoneOrSocketName", action.LaunchBoneOrSocketName));
			return result;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(text);
		if (!dynamicFName.HasValue)
		{
			Warn((UObject?)(object)owner, "KSC子弹行为执行警告: 发射骨骼/Socket名字非法，回退RootTransform", ("LaunchMeshComponentName", action.LaunchMeshComponentName), ("LaunchBoneOrSocketName", action.LaunchBoneOrSocketName));
			return result;
		}
		if (((USceneComponent)val).DoesSocketExist(dynamicFName.Value) || ((USkinnedMeshComponent)val).GetBoneIndex(dynamicFName.Value) >= 0)
		{
			return ((USceneComponent)val).D_GetSocketTransform(dynamicFName.Value, (ERelativeTransformSpace)0);
		}
		Warn((UObject?)(object)owner, "KSC子弹行为执行警告: 发射骨骼/Socket不存在，回退RootTransform", ("LaunchMeshComponentName", action.LaunchMeshComponentName), ("LaunchBoneOrSocketName", action.LaunchBoneOrSocketName), ("ResolvedMeshComponent", val));
		return result;
	}

	private USkeletalMeshComponent? FindLaunchMeshComponent(TsBaseCharacter owner, USkeletalMeshComponent currentMeshComp, string meshComponentName)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (meshComponentName.Length == 0 || meshComponentName == "None")
		{
			return owner.CharacterActorComponent?.SkeletalMesh;
		}
		if (((UnrealUObject)currentMeshComp).GetName() == meshComponentName)
		{
			return currentMeshComp;
		}
		TArray<UActorComponent> val = ((AActor)owner).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 != null && ((UnrealUObject)val3).GetName() == meshComponentName)
			{
				return val3;
			}
		}
		return owner.CharacterActorComponent?.SkeletalMesh;
	}

	private KscNotifyCharacterContext? GetCharacterContext(USkeletalMeshComponent meshComp, string actionType)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter))
		{
			Warn((UObject?)(object)owner, "KSC" + actionType + "行为执行失败: Owner不是TsBaseCharacter");
			return null;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null)
		{
			Warn((UObject?)(object)owner, "KSC" + actionType + "行为执行失败: 缺少角色实体");
			return null;
		}
		return new KscNotifyCharacterContext
		{
			Owner = tsBaseCharacter,
			Entity = val
		};
	}

	private void Warn(UObject? obj, string log, params (string, object?)[] pairs)
	{
		KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, obj, log, pairs);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyKSCSkillBehavior.TsAnimNotifyKSCSkillBehavior_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyKSCSkillBehavior()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyKSCSkillBehavior(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyKSCSkillBehavior(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
