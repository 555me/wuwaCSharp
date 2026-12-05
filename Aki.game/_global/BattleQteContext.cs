using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class BattleQteContext
{
	private const int TARGET_QTE_SOURCER = 0;

	private const int TARGET_PLAYER_SELF = 1;

	public int BattleQteHandleId = -1;

	public int BattleQteId;

	public int CommonQteHandleId = -1;

	public int CommonQteId;

	public EBattleQteSource? BattleQteSource;

	public long? MessageId;

	public EntityHandle? EntityHandle;

	public void QteSuccess()
	{
		HandleAction(isSuccess: true);
	}

	public void QteFail()
	{
		HandleAction(isSuccess: false);
	}

	private void HandleAction(bool isSuccess)
	{
		SBattleQte battleQteConfig = BattleQteModel.Instance.GetBattleQteConfig(BattleQteId);
		if (!((UnrealScriptStructProxy)(object)battleQteConfig == (UnrealScriptStructProxy)null))
		{
			WorldEntity inEntity = EntityHandle?.Entity;
			HandleActionTest(isSuccess ? battleQteConfig.SuccessActions : battleQteConfig.FailActions, tips: $"HandleId:{BattleQteHandleId} BattleQteId:{BattleQteId}", inEntity: (Entity?)(object)inEntity, messageId: MessageId);
		}
	}

	public static void HandleActionTest(TArray<SBattleQteAction> actions, Entity? inEntity = null, long? messageId = null, string? tips = null)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		Entity val = null;
		for (int i = 0; i < actions.Num(); i++)
		{
			SBattleQteAction sBattleQteAction = actions.Get(i);
			if (sBattleQteAction.Target != 0)
			{
				val = (Entity)(object)((sBattleQteAction.Target != 1) ? null : worldEntity);
			}
			else
			{
				val = inEntity;
			}
			if (val != null)
			{
				HandleActionInternal(val, sBattleQteAction, messageId, tips);
			}
		}
	}

	private static void HandleActionInternal(Entity entity, SBattleQteAction action, long? messageId = null, string? tips = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		if (!messageId.HasValue || messageId.Value == 0L)
		{
			return;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		bool flag = true;
		if (component != null)
		{
			TArray<FGameplayTag> tagConditions = action.TagConditions;
			int num = tagConditions.Num();
			for (int i = 0; i < num; i++)
			{
				FGameplayTag val = tagConditions.Get(i);
				if (!component.HasTag(GameplayTagExtensions.TagId(val)))
				{
					flag = false;
					break;
				}
			}
		}
		if (component == null || !flag)
		{
			return;
		}
		TArray<FGameplayTag> addTags = action.AddTags;
		int num2 = addTags.Num();
		for (int j = 0; j < num2; j++)
		{
			component.AddTag(GameplayTagExtensions.TagId(addTags.Get(j)));
		}
		TArray<FGameplayTag> removeTags = action.RemoveTags;
		int num3 = removeTags.Num();
		for (int k = 0; k < num3; k++)
		{
			component.RemoveTag(GameplayTagExtensions.TagId(removeTags.Get(k)));
		}
		CharacterBuffComponent characterBuffComponent = null;
		TArray<long> addBuffs = action.AddBuffs;
		int num4 = addBuffs.Num();
		if (num4 > 0)
		{
			if (characterBuffComponent == null)
			{
				characterBuffComponent = entity.GetComponent<CharacterBuffComponent>();
			}
			if (characterBuffComponent != null)
			{
				for (int l = 0; l < num4; l++)
				{
					long buffId = addBuffs.Get(l);
					characterBuffComponent.AddBuff(buffId, new AddBuffParam
					{
						InstigatorId = characterBuffComponent.CreatureDataId,
						Reason = "战斗Qte结束时添加buff",
						PreMessageId = messageId.Value
					});
				}
			}
		}
		TArray<long> removeBuffs = action.RemoveBuffs;
		int num5 = removeBuffs.Num();
		if (num5 > 0)
		{
			if (characterBuffComponent == null)
			{
				characterBuffComponent = entity.GetComponent<CharacterBuffComponent>();
			}
			if (characterBuffComponent != null)
			{
				for (int m = 0; m < num5; m++)
				{
					long buffId2 = removeBuffs.Get(m);
					characterBuffComponent.RemoveBuff(buffId2, -1, "战斗Qte结束时移除buff", messageId.Value);
				}
			}
		}
		TArray<long> addBullets = action.AddBullets;
		int num6 = addBullets.Num();
		for (int n = 0; n < num6; n++)
		{
			long num7 = addBullets.Get(n);
			BulletController.Instance.CreateBulletCustomTarget(entity, num7.ToString(), null, new BulletController.BulletCreateParams(), messageId.Value);
		}
		int useSkillId = action.UseSkillId;
		if (useSkillId != 0)
		{
			CharacterSkillComponent component2 = entity.GetComponent<CharacterSkillComponent>();
			if (component2 != null)
			{
				if (action.ChangeMainSkillPriority != -1)
				{
					Skill currentSkill = component2.CurrentSkill;
					if (currentSkill != null)
					{
						bool flag2 = false;
						foreach (ESkillGenre skillGenre in currentSkill.SkillGenres)
						{
							if (skillGenre == ESkillGenre.大招3)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							component2.SetSkillPriority(currentSkill.SkillId, action.ChangeMainSkillPriority);
						}
					}
				}
				component2.BeginSkill(useSkillId, new SkillParam
				{
					Reason = "BattleQteContext.HandleActionInternal"
				});
			}
		}
		switch (TEnumAsByte<EBattleQteCustomAction>.op_Implicit(action.CustomAction))
		{
		case EBattleQteCustomAction.切换角色:
			BattleQteCustomAction.battleQteChangeRole();
			break;
		case EBattleQteCustomAction.切换到指定角色:
		{
			if (int.TryParse(action.CustomActionParam, out var result) && result != 0)
			{
				BattleQteCustomAction.battleQteChangeRole(result);
			}
			break;
		}
		}
	}
}
