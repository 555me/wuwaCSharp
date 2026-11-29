using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.NPC.Animal;
using AkiClient.Game.Aki.Character.NPC.Animal.CommonPet;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AnimalPerformComponent : BasePerformComponent
{
	private const int DEFAULT_SIGHT_RANGE = 300;

	private const int SIGHT_OPEN_DEGREE = 80;

	private static readonly int GAMEPLAY_TAG_DISAPPEAR = GameplayTagDefine.EGameplayTagId["动物.Common.特殊表现.消失"];

	private static readonly int GAMEPLAY_TAG_BLUR = GameplayTagDefine.EGameplayTagId["动物.Common.特殊表现.虚化"];

	private const int DESTROY_DISAPPEAR_TIME = 2000;

	private static readonly int GAMEPLAY_TAG_INVISIBILITY = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不被子弹命中"];

	private static readonly int GAMEPLAY_TAG_ON_HIT = GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.受到攻击"];

	private const int ALERT_RANGE = 500;

	private static readonly int GAMEPLAY_TAG_ALERT = GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.警觉"];

	private CharacterActorComponent? ActorComp;

	private PawnPerceptionComponent? PerceptionComp;

	private BaseTagComponent? GameplayTagComp;

	private bool CanLookAtPlayer;

	private readonly Vector TempDirect = Vector.Create();

	private int MaterialHandle = -1;

	private bool EventsInited;

	private Dictionary<int, string>? MaterialMap;

	private Dictionary<int, string>? PartToBoneMap;

	private Dictionary<int, bool>? PartEnableMap;

	private bool HaveBlurEvent;

	public bool PendingDestroy = true;

	public bool PlayDeathAnimOnDestroy;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public void HandlePendingDestroy()
	{
		if (!PendingDestroy && !PlayDeathAnimOnDestroy)
		{
			CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
			return;
		}
		((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.特殊表现.销毁消失"]);
		if (PlayDeathAnimOnDestroy)
		{
			((EntityComponent)this).Entity.GetComponent<AnimalDeathSyncComponent>()?.PlayDieAnimation();
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected I4, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected I4, but got Unknown
		//IL_0105: Expected I4, but got Unknown
		object param = args.GetP1<CreateEntityData>().GetParam<AnimalPerformComponent>();
		AnimalComponent val = (AnimalComponent)((param != null) ? ((param is AnimalComponent) ? param : null) : null);
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CanLookAtPlayer = val != null && val.IsStare;
		MaterialMap = new Dictionary<int, string>();
		if (val != null)
		{
			ICollectAnimalConfig specialAnimalConfig = val.SpecialAnimalConfig;
			if (((specialAnimalConfig != null) ? new Nullable(((ISpecialAnimalTypeConfig)specialAnimalConfig).Type) : ((Nullable)null)) == (Nullable)0)
			{
				PartToBoneMap = new Dictionary<int, string>();
				PartEnableMap = new Dictionary<int, bool>();
				foreach (ICollectAnimalPartsConfig item in val.SpecialAnimalConfig.PartsMap)
				{
					PartToBoneMap[(int)item.Slot] = item.Skeleton;
					PartEnableMap[(int)item.Slot] = component.PbAnimalInitialPartIds != null && Array.IndexOf(component.PbAnimalInitialPartIds, (int)item.Slot) >= 0;
				}
			}
		}
		PlayDeathAnimOnDestroy = ((val != null) ? val.PlayDeathAnimOnDestroy : ((bool?)null)) == true;
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)176, (ELogAuthor)30, "[AnimalPerformComponent] 初始化失败 Actor Component Undefined", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (AnimComp == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance.Error((ELogModule)176, (ELogAuthor)30, "[AnimalPerformComponent] 初始化失败 Animation Component Undefined", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		AnimComp.EnableSightDirect = CanLookAtPlayer;
		if (AnimComp.MainAnimInstance is ABP_BaseAnimal_C aBP_BaseAnimal_C)
		{
			Enumerator<FGameplayTag, TSoftObjectPtr<PD_CharacterControllerData_C>> enumerator = aBP_BaseAnimal_C.材质配置.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					var (val3, val4) = enumerator.Current;
					if (!((object)val3.TagName/*cast due to constrained. prefix*/).ToString().Contains("动物."))
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
						buffer2[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
						buffer2[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
						instance2.Error((ELogModule)176, (ELogAuthor)30, "[AnimalPerformComponent] 材质GameplayTag不符合规范", (ReadOnlySpan<(string, object)>)buffer2);
					}
					else
					{
						MaterialMap[GameplayTagExtensions.TagId(val3)] = ((FSoftObjectPtr)val4).ToAssetPathName();
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		PerceptionComp = ((EntityComponent)this).Entity.GetComponent<PawnPerceptionComponent>();
		if (PerceptionComp == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer3[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer3[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance3.Error((ELogModule)176, (ELogAuthor)30, "[AnimalPerformComponent] 初始化失败 Perception Component Undefined", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		PerceptionComp.SetSightRange(300f);
		GameplayTagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (GameplayTagComp == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer4[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer4[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance4.Error((ELogModule)176, (ELogAuthor)30, "[AnimalPerformComponent] 初始化失败 GameplayTag Component Undefined", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		foreach (KeyValuePair<int, string> item in MaterialMap)
		{
			GameplayTagComp.AddTagAddOrRemoveListener(item.Key, OnGameplayTagChange);
		}
		GameplayTagComp.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["动物.Common.特殊表现.销毁消失"], OnDestroyDisappearTagAdd);
		GameplayTagComp.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"], OnDyingTagAdd);
		AddEvents();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetEntityType() != 2)
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ActorComp.SetAutonomous(logicAutonomous: true);
				AddBlurCollision();
			}
			UpdateAllPartsHideState();
		}
	}

	protected override void OnTick(float delta)
	{
		if (CanLookAtPlayer)
		{
			if (PerceptionComp.IsInSightRange && IsInSightDirection())
			{
				SightTarget(Global.BaseCharacter.CharacterActorComponent);
			}
			else
			{
				SightTarget(null);
			}
		}
	}

	private bool IsInSightDirection()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		TempDirect.FromUeVector(characterActorComponent.ActorLocationProxy);
		TempDirect.SubtractionEqual(ActorComp.ActorLocationProxy);
		TempDirect.Z = 0.0;
		TempDirect.Normalize(9.99999993922529E-09);
		return MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(TempDirect), Vector.op_Implicit(ActorComp.ActorForwardProxy)) <= 80.0;
	}

	private void SightTarget(BaseActorComponent? target)
	{
		if (CanLookAtPlayer)
		{
			AnimComp.SetSightTargetItem(target);
		}
	}

	protected override bool OnEnd()
	{
		RemoveBlurCollision();
		RemoveEvents();
		foreach (KeyValuePair<int, string> item in MaterialMap)
		{
			GameplayTagComp.RemoveTagAddOrRemoveListener(item.Key, OnGameplayTagChange);
		}
		GameplayTagComp.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"], OnDyingTagAdd);
		return true;
	}

	private void AddMaterialControllerData(string materialPath)
	{
		if (MaterialHandle > -1)
		{
			RemoveMaterialControllerData();
		}
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(materialPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? data, string _) =>
		{
			if (data != null && ((UnrealObject)data).IsValid() && ActorComp != null)
			{
				TsBaseCharacter actor = ActorComp.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					MaterialHandle = ActorComp.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)data);
				}
			}
		}), 100, "js_undefined");
	}

	private void RemoveMaterialControllerData()
	{
		if (MaterialHandle > -1)
		{
			ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(MaterialHandle);
		}
		MaterialHandle = -1;
	}

	private void OnDyingTagAdd(int tagId, bool gameplayTagExist)
	{
		if (gameplayTagExist)
		{
			EventSystem.Instance.Emit<Entity>(EEventName.OnAnimalDying, ((EntityComponent)this).Entity);
		}
	}

	private void OnDestroyDisappearTagAdd(int tagId, bool gameplayTagExist)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		if (!gameplayTagExist)
		{
			return;
		}
		if (PendingDestroy)
		{
			GameplayTagComp.AddTag(GAMEPLAY_TAG_INVISIBILITY);
			((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionProfileName(CharacterNameDefines.Instance.VANISH_PAWN, true);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				Entity entity = ((EntityComponent)this).Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
				}
			}), 2000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
		}
	}

	private void OnGameplayTagChange(int tagId, bool gameplayTagExist)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!MaterialMap.TryGetValue(tagId, out string value))
		{
			return;
		}
		if (gameplayTagExist)
		{
			AddMaterialControllerData(value);
			if (tagId == GAMEPLAY_TAG_DISAPPEAR)
			{
				GameplayTagComp.AddTag(GAMEPLAY_TAG_INVISIBILITY);
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionProfileName(CharacterNameDefines.Instance.VANISH_PAWN, true);
			}
		}
		else
		{
			RemoveMaterialControllerData();
			if (tagId == GAMEPLAY_TAG_DISAPPEAR)
			{
				GameplayTagComp.RemoveTag(GAMEPLAY_TAG_INVISIBILITY);
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionProfileName(CharacterNameDefines.Instance.PAWN, true);
			}
		}
	}

	private void OnChangeModeFinish()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetEntityType() != 2)
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ActorComp.SetAutonomous(logicAutonomous: true);
				AddBlurCollision();
			}
			else
			{
				RemoveBlurCollision();
			}
		}
	}

	private void OnFriendHit(BulletInfo bulletInfo)
	{
		if (bulletInfo.CollisionInfo.DamageId == 0L)
		{
			return;
		}
		bool flag = false;
		CreatureDataComponent component = bulletInfo.Attacker.GetComponent<CreatureDataComponent>();
		if ((component != null && component.IsRole()) || (component != null && component.IsVision()))
		{
			flag = true;
		}
		else if (component != null)
		{
			WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(component.GetSummonerId())?.Entity;
			if (worldEntity != null && ((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.IsRole() == true)
			{
				flag = true;
			}
		}
		if (flag)
		{
			GameplayTagComp.AddTag(GAMEPLAY_TAG_ON_HIT);
		}
	}

	private void OnAnimalDying(Entity entity)
	{
		if (entity != null && ((ObjectBase)entity).Valid && ((ObjectBase)entity).Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			Vector actorLocationProxy = entity.GetComponent<CharacterActorComponent>().ActorLocationProxy;
			ActorComp.ActorLocationProxy.Subtraction(actorLocationProxy, TempDirect);
			if (!(TempDirect.Size() > 500.0))
			{
				GameplayTagComp.AddTag(GAMEPLAY_TAG_ALERT);
			}
		}
	}

	private void AddBlurCollision()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (HaveBlurEvent)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			TsBaseCharacter actor = ActorComp.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid() && UKuroStaticLibrary.IsObjectClassByName((UObject)(object)ActorComp.Actor, CharacterNameDefines.Instance.BP_COMMONPET))
			{
				UBoxComponent? blurCollision = (ActorComp.Actor as BP_CommonPet_C).BlurCollision;
				((UPrimitiveComponent)blurCollision).OnComponentBeginOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnBlurBegin);
				((UPrimitiveComponent)blurCollision).OnComponentEndOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnBlurEnd);
				HaveBlurEvent = true;
			}
		}
	}

	private void RemoveBlurCollision()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!HaveBlurEvent)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			TsBaseCharacter actor = ActorComp.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid() && UKuroStaticLibrary.IsObjectClassByName((UObject)(object)ActorComp.Actor, CharacterNameDefines.Instance.BP_COMMONPET))
			{
				UBoxComponent? blurCollision = (ActorComp.Actor as BP_CommonPet_C).BlurCollision;
				((UPrimitiveComponent)blurCollision).OnComponentBeginOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnBlurBegin);
				((UPrimitiveComponent)blurCollision).OnComponentEndOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnBlurEnd);
				HaveBlurEvent = false;
			}
		}
	}

	private void OnBlurBegin(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex, bool bFromSweep, FHitResult sweepResult)
	{
		if (IsAnotherClientPlayer(otherActor) && !GameplayTagComp.HasTag(GAMEPLAY_TAG_BLUR))
		{
			GameplayTagComp.AddTag(GAMEPLAY_TAG_BLUR);
		}
	}

	private void OnBlurEnd(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex)
	{
		if (IsAnotherClientPlayer(otherActor) && GameplayTagComp.HasTag(GAMEPLAY_TAG_BLUR))
		{
			GameplayTagComp.RemoveTag(GAMEPLAY_TAG_BLUR);
		}
	}

	public void SetUiOpenPerformance(EUiViewName uiViewName, int boardId)
	{
		AnimalStateMachineComponent component = ((EntityComponent)this).Entity.GetComponent<AnimalStateMachineComponent>();
		if (component.CurrentState() == EAnimalEcologicalState.系统UI)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ConfigID", ActorComp.CreatureData.GetPbDataId());
			buffer[1] = ("已开启系统UI", uiViewName);
			instance.Error((ELogModule)176, (ELogAuthor)30, "开启系统UI失败，系统UI已开启", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			(component.GetState(EAnimalPerformState.SystemUi) as AnimalPerformSystemUiState).SystemUiViewName = uiViewName;
			component.SwitchState(EAnimalPerformState.SystemUi);
		}
	}

	public void InitFeedingAnimalConfig(int[] itemIds, string[] gameplayTags)
	{
		(((EntityComponent)this).Entity.GetComponent<AnimalStateMachineComponent>().GetState(EAnimalPerformState.SystemUi) as AnimalPerformSystemUiState).InitFeedingAnimalConfig(itemIds, gameplayTags);
	}

	private bool IsAnotherClientPlayer(AActor? otherActor)
	{
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(otherActor, showLog: false);
		if (entityByActor == null || !entityByActor.Valid)
		{
			return false;
		}
		if (!((Entity)entityByActor.Entity).GetComponent<CreatureDataComponent>().IsRole())
		{
			return false;
		}
		CharacterActorComponent component = ((Entity)entityByActor.Entity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		return !component.IsAutonomousProxy;
	}

	private void AddEvents()
	{
		if (!EventsInited)
		{
			EventSystem.Instance.AddWithTarget<BulletInfo>(((EntityComponent)this).Entity, EEventName.BulletHitSpecialCharacter, OnFriendHit);
			EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
			EventSystem.Instance.Add<Entity>(EEventName.OnAnimalDying, OnAnimalDying);
			EventsInited = true;
		}
	}

	private void RemoveEvents()
	{
		if (EventsInited)
		{
			EventSystem.Instance.RemoveWithTarget<BulletInfo>(((EntityComponent)this).Entity, EEventName.BulletHitSpecialCharacter, OnFriendHit);
			EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
			EventSystem.Instance.Remove<Entity>(EEventName.OnAnimalDying, OnAnimalDying);
			EventsInited = false;
		}
	}

	public bool GetIsPartShow(int partId)
	{
		Dictionary<int, bool>? partEnableMap = PartEnableMap;
		if (partEnableMap == null || !partEnableMap.TryGetValue(partId, out var value))
		{
			return false;
		}
		return value;
	}

	private void UpdateAllPartsHideState()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (PartEnableMap == null || PartToBoneMap == null)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> item in PartEnableMap)
		{
			int key = item.Key;
			bool value = item.Value;
			if (PartToBoneMap.TryGetValue(key, out string value2))
			{
				Nullable dynamicFName = FNameUtil.GetDynamicFName(value2);
				if (dynamicFName.HasValue)
				{
					SetHideBone(dynamicFName.Value, !value);
				}
			}
		}
	}

	public void ShowPart(int partId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string>? partToBoneMap = PartToBoneMap;
		if (partToBoneMap == null || !partToBoneMap.TryGetValue(partId, out string value))
		{
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(value);
		if (dynamicFName.HasValue)
		{
			SetHideBone(dynamicFName.Value, hide: false);
			if (PartEnableMap != null)
			{
				PartEnableMap[partId] = true;
			}
		}
	}

	public void HidePart(int partId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string>? partToBoneMap = PartToBoneMap;
		if (partToBoneMap == null || !partToBoneMap.TryGetValue(partId, out string value))
		{
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(value);
		if (dynamicFName.HasValue)
		{
			SetHideBone(dynamicFName.Value, hide: true);
			if (PartEnableMap != null)
			{
				PartEnableMap[partId] = false;
			}
		}
	}

	private void SetHideBone(FName boneName, bool hide)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		TsBaseCharacter actor = actorComp.Actor;
		bool? flag;
		if (actor == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
			flag = ((mesh != null) ? new bool?(((UnrealObject)mesh).IsValid()) : ((bool?)null));
		}
		bool? flag2 = flag;
		if (flag2 == true && !(boneName == FName.op_Implicit((string)null)) && ((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).IsBoneHiddenByName(boneName) != hide)
		{
			if (hide)
			{
				((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).HideBoneByName(boneName, (EPhysBodyOp)0);
			}
			else
			{
				((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).UnHideBoneByName(boneName);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		AnimalPerformComponent animalPerformComponent = (AnimalPerformComponent)(object)componentTemplate;
		if (animalPerformComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (animalPerformComponent.PerceptionComp == null)
		{
			PerceptionComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerceptionComp), "PerceptionComp"))
		{
			return false;
		}
		if (animalPerformComponent.GameplayTagComp == null)
		{
			GameplayTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameplayTagComp), "GameplayTagComp"))
		{
			return false;
		}
		CanLookAtPlayer = animalPerformComponent.CanLookAtPlayer;
		if (animalPerformComponent.TempDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempDirect), "TempDirect"))
		{
			return false;
		}
		MaterialHandle = animalPerformComponent.MaterialHandle;
		EventsInited = animalPerformComponent.EventsInited;
		if (animalPerformComponent.MaterialMap == null)
		{
			MaterialMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MaterialMap), "MaterialMap"))
		{
			return false;
		}
		if (animalPerformComponent.PartToBoneMap == null)
		{
			PartToBoneMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartToBoneMap), "PartToBoneMap"))
		{
			return false;
		}
		if (animalPerformComponent.PartEnableMap == null)
		{
			PartEnableMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartEnableMap), "PartEnableMap"))
		{
			return false;
		}
		HaveBlurEvent = animalPerformComponent.HaveBlurEvent;
		PendingDestroy = animalPerformComponent.PendingDestroy;
		PlayDeathAnimOnDestroy = animalPerformComponent.PlayDeathAnimOnDestroy;
		return true;
	}
}
