using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAddHookBuff.TsAnimNotifyAddHookBuff_C")]
public class TsAnimNotifyAddHookBuff : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAddHookBuff.TsAnimNotifyAddHookBuff_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return true;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		CreatureDataComponent creatureDataComponent = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null);
		CharacterBuffComponent component = val.GetComponent<CharacterBuffComponent>();
		if (component == null)
		{
			return true;
		}
		if (!component.HasBuffAuthority() && !SkillMessageController.Instance.CloseMonsterServerLogic)
		{
			return true;
		}
		if (creatureDataComponent.IsRole() && !component.HasBuffAuthority())
		{
			return true;
		}
		if (!TryGetHookBuffId(val, out var buffId))
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)80, "[TsAnimNotifyAddHookBuff] 角色获取定点钩锁BuffId失败", new ReadOnlySpan<(string, object)>(("CharacterEntityId", (object)((ObjectBase)val).Id)));
			return true;
		}
		long? preMessageId = component.CreateAnimNotifyContent(((animation != null) ? ((UnrealUObject)animation).GetName() : null) ?? "", ((UKuroAnimNotify)this).exportIndex);
		component.AddBuff(buffId, new AddBuffParam
		{
			InstigatorId = component.CreatureDataId,
			PreMessageId = preMessageId,
			Reason = "动画" + ((animation != null) ? ((UnrealUObject)animation).GetName() : null) + "的AN添加"
		});
		return true;
	}

	private static bool TryGetHookBuffId(Entity entity, out long buffId)
	{
		buffId = 0L;
		SceneInteractSessionHostComponent sceneInteractSessionHostComponent = SceneInteractSessionHostResolver.ResolveForOwner(entity);
		if (sceneInteractSessionHostComponent != null)
		{
			int valueOrDefault = (entity.GetComponent<BaseSkillComponent>()?.CurrentSkill?.SkillId).GetValueOrDefault();
			if (TryGetBuffIdFromSession(sceneInteractSessionHostComponent, entity, valueOrDefault, ESceneInteractType.MechaFixedHook, out buffId) || TryGetBuffIdFromSession(sceneInteractSessionHostComponent, entity, valueOrDefault, ESceneInteractType.MechaBurrowHook, out buffId))
			{
				return true;
			}
		}
		CharacterExploreComponent component = entity.GetComponent<CharacterExploreComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		buffId = component.GetFixHookBuffIdByTarget();
		return true;
	}

	private static bool TryGetBuffIdFromSession(SceneInteractSessionHostComponent host, Entity entity, int currentSkillId, ESceneInteractType interactType, out long buffId)
	{
		buffId = 0L;
		IFixedHookService fixedHookService = host.FindFixedHookService(((ObjectBase)entity).Id, interactType);
		if (fixedHookService == null || !fixedHookService.TryGetTargetSnapshot(out var snapshot))
		{
			return false;
		}
		if (currentSkillId == 0 || snapshot.SkillId != currentSkillId)
		{
			return false;
		}
		buffId = FixedHookBuffDefine.GetMechaHookBuffId(snapshot);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("InteractType", interactType);
		buffer[1] = ("TargetEntityId", snapshot.EntityId);
		buffer[2] = ("BuffId", buffId);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[TsAnimNotifyAddHookBuff] 从钩锁会话获取BuffId", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "添加钩锁特效BUFF";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAddHookBuff.TsAnimNotifyAddHookBuff_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyAddHookBuff()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyAddHookBuff(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyAddHookBuff(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = ((UKuroAnimNotify)this).K2_Notify(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName());
	}
}
