using System;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using Google.Protobuf;
using UnrealEngine;

public class MonsterBehaviorComponent : EntityComponent
{
	private const string MONSTER_ENTER_WUYINQU_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Wuyinqu/DA_Fx_Wuyinqu_Ordinary_Origin.DA_Fx_Wuyinqu_Ordinary_Origin";

	private const string ELITE_MONSTER_ENTER_WUYINQU_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Wuyinqu/DA_Fx_Wuyinqu_Elite_Origin.DA_Fx_Wuyinqu_Elite_Origin";

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComponent;

	private ITagTask? FightTagListenTask;

	private ITagTask? DisableTagListenTask;

	private int DisableHandle;

	private int DisableEffectId;

	private CharacterMovementSyncComponent? MoveSyncComp;

	private bool IsNormalMonster = true;

	private bool IsFixedLocation;

	private bool ElementalDetectableEnable;

	private ITagTask? ElementalTagListenTask;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		MoveSyncComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMovementSyncComponent>();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(PositionStateChangeHandler));
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.AiTaskWanderForResetEnd, AiTaskWanderForResetEndHandler);
		FightTagListenTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], FightTagListenTaskCallback);
		DisableTagListenTask = TagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["怪物.common.关卡.无音区专用.怪物停止Tick"], DisableTagListenTaskCallback);
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		int isNormalMonster;
		if (component == null)
		{
			isNormalMonster = 0;
		}
		else
		{
			BaseInfoComponent? baseInfo = component.GetBaseInfo();
			Nullable val;
			if (baseInfo == null)
			{
				val = null;
			}
			else
			{
				IEntityCategory category = baseInfo.Category;
				val = ((category != null) ? category.MonsterMatchType : ((Nullable)null));
			}
			isNormalMonster = ((val == (Nullable)0) ? 1 : 0);
		}
		IsNormalMonster = (byte)isNormalMonster != 0;
		int? num;
		if (component == null)
		{
			num = null;
		}
		else
		{
			MonsterComponent? monsterComponent = component.GetMonsterComponent();
			num = ((monsterComponent != null) ? new int?(monsterComponent.FightConfigId) : ((int?)null));
		}
		int? num2 = num;
		if (num2.HasValue && num2.Value != 0)
		{
			Nullable config = ConfigMonsterBattleConfById.GetConfig(num2.Value, true);
			if (config.HasValue)
			{
				MonsterBattleConf valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.FixedLocation)
				{
					IsFixedLocation = true;
					ActorComp.NeedFixBornLocation = false;
				}
			}
		}
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ((EntityComponent)this).Entity.GetComponent<FollowShooterComponent>() != null;
		if (!GameModeModel.Instance.IsMulti && !flag)
		{
			MoveSyncComp?.SetEnableMovementSync(enable: false, "MonsterBehaviorComponent OnActivate");
		}
		if (IsFixedLocation)
		{
			MathUtils.Instance.CommonTempVector.DeepCopy((IVector)(object)ActorComp.CreatureData.GetInitLocation());
			ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "怪物固定位置"
			});
			ActorComp.SetActorLocation(MathUtils.Instance.CommonTempVector.ToUeVector(false), "怪物固定位置", sweep: false);
			UeMovementTickManageComponent component = ((EntityComponent)this).Entity.GetComponent<UeMovementTickManageComponent>();
			if (component != null)
			{
				((EntityComponent)component).Disable("怪物固定位置");
			}
		}
	}

	protected override void OnPostActivate()
	{
		int num = GameplayTagDefine.EGameplayTagId["关卡.Common.匣子能力.水匣.怪物凝滞识别"];
		RefreshElementalDetectable(TagComponent.HasTag(num));
		ElementalTagListenTask = TagComponent.ListenForTagAddOrRemove(num, ElementalTagListenTaskCallback);
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(PositionStateChangeHandler));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.AiTaskWanderForResetEnd, AiTaskWanderForResetEndHandler);
		if (FightTagListenTask != null)
		{
			FightTagListenTask.EndTask();
			FightTagListenTask = null;
		}
		if (DisableTagListenTask != null)
		{
			DisableTagListenTask.EndTask();
			DisableTagListenTask = null;
		}
		if (ElementalTagListenTask != null)
		{
			ElementalTagListenTask.EndTask();
			ElementalTagListenTask = null;
		}
		if (ElementalDetectableEnable)
		{
			ElementalCasketController.Instance.UnRegisterMonsterDetectable(((EntityComponent)this).Entity);
		}
		if (DisableEffectId != 0)
		{
			EffectSystem.Instance.StopEffectById(DisableEffectId, "MonsterBehaviorComponent.OnEnd", immediately: true);
			DisableEffectId = 0;
		}
		return true;
	}

	private void PositionStateChangeHandler(ECharPositionState oldState, ECharPositionState newState)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (newState == ECharPositionState.Water && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.不会淹死"]))
		{
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			MonsterDrownPush val = new MonsterDrownPush();
			val.Pos = actorLocationProxy.ToProtocolVector();
			CombatNet.Instance.Send((EPushMessageId)18852, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	private void AiTaskWanderForResetEndHandler()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			MoveSyncComp.SetEnableMovementSync(enable: false, "MonsterBehaviorComponent LeaveFight");
		}
	}

	private void FightTagListenTaskCallback(int tagId, bool bTagExists)
	{
		if (bTagExists && !GameModeModel.Instance.IsMulti)
		{
			MoveSyncComp.SetEnableMovementSync(enable: true, "MonsterBehaviorComponent InFight");
		}
	}

	private void DisableTagListenTaskCallback(int tagId, bool bTagExists)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (bTagExists)
		{
			Entity entity = ((EntityComponent)this).Entity;
			USkeletalMeshComponent val = ((entity == null) ? null : entity.GetComponent<CharacterActorComponent>()?.SkeletalMesh);
			if (val != null)
			{
				SkeletalMeshEffectContext skeletalMeshEffectContext = new SkeletalMeshEffectContext(((ObjectBase)((EntityComponent)this).Entity).Id);
				skeletalMeshEffectContext.SkeletalMeshComp = val;
				string path = (IsNormalMonster ? "/Game/Aki/Effect/DataAsset/Niagara/Common/Wuyinqu/DA_Fx_Wuyinqu_Ordinary_Origin.DA_Fx_Wuyinqu_Ordinary_Origin" : "/Game/Aki/Effect/DataAsset/Niagara/Common/Wuyinqu/DA_Fx_Wuyinqu_Elite_Origin.DA_Fx_Wuyinqu_Elite_Origin");
				DisableEffectId = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(((USceneComponent)val).D_GetSocketTransform(new FName("Root"), (ERelativeTransformSpace)0)), path, "MonsterBehaviorComponent.DisableTag exist", skeletalMeshEffectContext);
			}
			DisableHandle = ((EntityComponent)this).Entity.Disable("MonsterBehaviorComponent.DisableTag exist");
			return;
		}
		if (DisableEffectId != 0)
		{
			EffectSystem.Instance.StopEffectById(DisableEffectId, "MonsterBehaviorComponent.DisableTag do not exist", immediately: false);
			DisableEffectId = 0;
		}
		((EntityComponent)this).Entity.Enable(DisableHandle, "MonsterBehaviorComponent.DisableTag do not exist");
		if (IsNormalMonster)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			obj = ((actor != null) ? ((AActor)actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
		}
		UActorComponent val2 = (UActorComponent)obj;
		USkeletalMeshComponent meshComponent = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
		if (meshComponent != null)
		{
			((USceneComponent)meshComponent).SetVisibility(false, false);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				((USceneComponent)meshComponent).SetVisibility(true, false);
			}), 100f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void ElementalTagListenTaskCallback(int tagId, bool bTagExists)
	{
		RefreshElementalDetectable(bTagExists);
	}

	private void RefreshElementalDetectable(bool enable)
	{
		if (ElementalDetectableEnable != enable)
		{
			ElementalDetectableEnable = enable;
			if (enable)
			{
				ElementalCasketController.Instance.RegisterMonsterDetectable(((EntityComponent)this).Entity);
			}
			else
			{
				ElementalCasketController.Instance.UnRegisterMonsterDetectable(((EntityComponent)this).Entity);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterBehaviorComponent monsterBehaviorComponent = (MonsterBehaviorComponent)(object)componentTemplate;
		if (monsterBehaviorComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (monsterBehaviorComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (monsterBehaviorComponent.FightTagListenTask == null)
		{
			FightTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FightTagListenTask), "FightTagListenTask"))
		{
			return false;
		}
		if (monsterBehaviorComponent.DisableTagListenTask == null)
		{
			DisableTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableTagListenTask), "DisableTagListenTask"))
		{
			return false;
		}
		DisableHandle = monsterBehaviorComponent.DisableHandle;
		DisableEffectId = monsterBehaviorComponent.DisableEffectId;
		if (monsterBehaviorComponent.MoveSyncComp == null)
		{
			MoveSyncComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveSyncComp), "MoveSyncComp"))
		{
			return false;
		}
		IsNormalMonster = monsterBehaviorComponent.IsNormalMonster;
		IsFixedLocation = monsterBehaviorComponent.IsFixedLocation;
		ElementalDetectableEnable = monsterBehaviorComponent.ElementalDetectableEnable;
		if (monsterBehaviorComponent.ElementalTagListenTask == null)
		{
			ElementalTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ElementalTagListenTask), "ElementalTagListenTask"))
		{
			return false;
		}
		return true;
	}
}
