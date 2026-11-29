using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Fight.UI;
using CSharpScript.Game;
using UnrealEngine;

public class PanelQteResultHandler
{
	private const int RUSH_SKILL_ID = 100001;

	private const int HOOK_SKILL_ID = 100020;

	public void Handle(PanelQteContext context)
	{
		TArray<SPanelQteAction> val = (context.Success ? context.Config.SuccessActions : context.Config.FailActions);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			SPanelQteAction action = val.Get(i);
			HandleAction(action, context);
		}
	}

	private void HandleAction(SPanelQteAction action, PanelQteContext context)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		Entity val = ((action.Target != 0) ? GetSelfEntity() : context.GetSourceEntity());
		if (val == null)
		{
			return;
		}
		BaseTagComponent baseTagComponent = null;
		CharacterBuffComponent characterBuffComponent = null;
		TArray<FGameplayTag> addTags = action.AddTags;
		int num = addTags.Num();
		for (int i = 0; i < num; i++)
		{
			FGameplayTag val2 = addTags.Get(i);
			baseTagComponent = baseTagComponent ?? val.GetComponent<BaseTagComponent>();
			baseTagComponent.AddTag(GameplayTagExtensions.TagId(val2));
		}
		TArray<FGameplayTag> removeTags = action.RemoveTags;
		int num2 = removeTags.Num();
		for (int j = 0; j < num2; j++)
		{
			FGameplayTag val3 = removeTags.Get(j);
			baseTagComponent = baseTagComponent ?? val.GetComponent<BaseTagComponent>();
			baseTagComponent.RemoveTag(GameplayTagExtensions.TagId(val3));
		}
		TArray<long> addBuffs = action.AddBuffs;
		int num3 = addBuffs.Num();
		if (num3 > 0)
		{
			Entity? sourceEntity = context.GetSourceEntity();
			long? num4 = ((sourceEntity != null) ? sourceEntity.GetComponent<CreatureDataComponent>() : null)?.GetCreatureDataId();
			long? preMessageId = context.PreMessageId;
			if (num4.HasValue && num4.Value != 0L)
			{
				if (context.BuffIndex >= 0)
				{
					long buffId = addBuffs.Get(context.BuffIndex);
					characterBuffComponent = characterBuffComponent ?? val.GetComponent<CharacterBuffComponent>();
					characterBuffComponent.AddBuff(buffId, new AddBuffParam
					{
						InstigatorId = num4.Value,
						Reason = "界面QTE结算时添加",
						PreMessageId = preMessageId
					});
				}
				else
				{
					for (int k = 0; k < num3; k++)
					{
						long buffId2 = addBuffs.Get(k);
						characterBuffComponent = characterBuffComponent ?? val.GetComponent<CharacterBuffComponent>();
						characterBuffComponent.AddBuff(buffId2, new AddBuffParam
						{
							InstigatorId = num4.Value,
							Reason = "界面QTE结算时添加",
							PreMessageId = preMessageId
						});
					}
				}
			}
		}
		TArray<TEnumAsByte<AkiClient.Game.Aki.Data.Fight.UI.EPanelQteCustomAction>> customActions = action.CustomActions;
		int num5 = customActions.Num();
		for (int l = 0; l < num5; l++)
		{
			TEnumAsByte<AkiClient.Game.Aki.Data.Fight.UI.EPanelQteCustomAction> val4 = customActions.Get(l);
			HandleCustomAction(TEnumAsByte<AkiClient.Game.Aki.Data.Fight.UI.EPanelQteCustomAction>.op_Implicit(val4), context, val);
		}
	}

	private void HandleCustomAction(int customAction, PanelQteContext context, Entity entity)
	{
		switch ((EPanelQteCustomAction)customAction)
		{
		case EPanelQteCustomAction.RemoveFrozenBuff:
			entity.GetComponent<CharacterBuffComponent>()?.RemoveBuffByEffectType(EExtraEffectId.Frozen, "界面QTE解除冰冻buff");
			break;
		case EPanelQteCustomAction.ChangeRole:
			TryChangeRole();
			break;
		case EPanelQteCustomAction.FreeRunningRush:
		{
			Entity selfEntity2 = GetSelfEntity();
			CharacterUnifiedStateComponent obj = ((selfEntity2 != null) ? selfEntity2.GetComponent<CharacterUnifiedStateComponent>() : null);
			if (obj != null && obj.PositionState == ECharPositionState.Climb)
			{
				CharacterAnimationComponent characterAnimationComponent = ((selfEntity2 != null) ? selfEntity2.GetComponent<CharacterAnimationComponent>() : null);
				if (characterAnimationComponent != null && ((EntityComponent)characterAnimationComponent).Valid)
				{
					characterAnimationComponent.ClimbDash();
				}
			}
			else if (selfEntity2 != null)
			{
				selfEntity2.GetComponent<CharacterSkillComponent>()?.BeginSkill(100001, new SkillParam
				{
					Reason = "PanelQteResultHandler.HandleCustomAction.Rush"
				});
			}
			break;
		}
		case EPanelQteCustomAction.FreeRunningHook:
		{
			Entity? selfEntity3 = GetSelfEntity();
			if (selfEntity3 != null)
			{
				selfEntity3.GetComponent<CharacterSkillComponent>()?.BeginSkill(100020, new SkillParam
				{
					Reason = "PanelQteResultHandler.HandleCustomAction.Hook"
				});
			}
			break;
		}
		case EPanelQteCustomAction.FreeRunningJump:
		{
			Entity? selfEntity = GetSelfEntity();
			if (selfEntity != null)
			{
				selfEntity.GetComponent<CharacterMoveComponent>()?.TryJumpInFreeRunning();
			}
			break;
		}
		}
	}

	private void TryChangeRole()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		object obj;
		if (getCurrentTeamItem == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entityHandle = getCurrentTeamItem.EntityHandle;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]))
		{
			return;
		}
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		int count = teamItems.Count;
		int num = teamItems.IndexOf(getCurrentTeamItem);
		for (int i = 1; i < count; i++)
		{
			int num2 = num + i;
			if (num2 >= count)
			{
				num2 -= count;
			}
			SceneTeamItem sceneTeamItem = teamItems[num2];
			if (sceneTeamItem != null && sceneTeamItem.CanGoBattle() == EGoBattleResultType.Success)
			{
				CooperationController.Instance.TryCooperate(sceneTeamItem.GetCreatureDataId());
				break;
			}
		}
	}

	private Entity? GetSelfEntity()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return null;
		}
		return ((EntityComponent)characterActorComponent).Entity;
	}
}
