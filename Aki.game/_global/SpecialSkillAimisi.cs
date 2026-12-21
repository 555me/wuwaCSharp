using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class SpecialSkillAimisi : SpecialSkillMorphBase
{
	public const int AIMISI_MORPH_EXPLORE_SKILL_ID = 121001;

	private bool IsUsingAimisExploreSkill;

	protected override string MorphBuffsConfigKey => "AimisiMorphBuffs";

	protected override string MorphCueIdConfigKey => "AimisiMorphCues";

	protected override string ResetMorphSkillsConfigKey => "AimisiResetMorphSkills";

	protected override string NotResetMorphSkillsConfigKey => "AimisiNotResetMorphSkills";

	protected override string ChangeRoleResetMorphTagsConfigKey => "AimisiChangeRoleResetMorphTags";

	protected override string GetSubMeshConfigKey(EMorphType morphType)
	{
		return morphType switch
		{
			EMorphType.默认形态 => "AimisiMorph0SubMeshList", 
			EMorphType.变身形态 => "AimisiMorph1SubMeshList", 
			_ => "", 
		};
	}

	public SpecialSkillAimisi(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		AnimComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterAnimationComponent>();
		BuffComp?.SetDeferredCueCreationEnable(enable: true);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeUpdateCurrentItem, OnBeforeUpdateCurrentItem);
	}

	public override void OnEnd()
	{
		base.OnEnd();
		BuffComp?.SetDeferredCueCreationEnable(enable: false);
		if (IsUsingAimisExploreSkill)
		{
			ResetMorphExploreSkill("Aimisi实体销毁", skipCurrentEntityCheck: true);
		}
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeUpdateCurrentItem, OnBeforeUpdateCurrentItem);
	}

	private void SetMorphExploreSkill(string reason, bool skipCurrentEntityCheck = false)
	{
		CharacterExploreModel instance = CharacterExploreModel.Instance;
		if (instance == null || (!skipCurrentEntityCheck && ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id != ((ObjectBase)(SceneTeamModel.Instance?.GetCurrentEntity?.Entity?)).Id))
		{
			return;
		}
		EMorphType? eMorphType = MorphComp?.GetMorphType();
		if (eMorphType.HasValue && eMorphType != EMorphType.默认形态)
		{
			if (instance.CheckNeedChangeSkill(121001, EExploreSkillLayer.SpecialSkill))
			{
				RouletteController.Instance.ExploreSkillSetRequest(121001, null, autoChange: true);
			}
			instance.SetExploreSkillId(121001, EExploreSkillLayer.SpecialSkill, reason);
			IsUsingAimisExploreSkill = true;
		}
	}

	private void ResetMorphExploreSkill(string reason, bool skipCurrentEntityCheck = false)
	{
		if (IsUsingAimisExploreSkill)
		{
			CharacterExploreModel instance = CharacterExploreModel.Instance;
			if (instance != null && (skipCurrentEntityCheck || ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id == ((ObjectBase)(SceneTeamModel.Instance?.GetCurrentEntity?.Entity?)).Id))
			{
				instance.ResetExplodeSkillId(EExploreSkillLayer.SpecialSkill, reason);
				int topLayerExplodeSkillId = instance.GetTopLayerExplodeSkillId();
				RouletteController.Instance.ExploreSkillSetRequest(topLayerExplodeSkillId, null, autoChange: true);
				IsUsingAimisExploreSkill = false;
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		bool flag = ((ObjectBase)(newEntity.Entity?)).Id == ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id;
		if (((ObjectBase)(oldEntity?.Entity?)).Id == ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id)
		{
			ResetMorphExploreSkill("Aimisi下场", skipCurrentEntityCheck: true);
		}
		else if (flag)
		{
			SetMorphExploreSkill("Aimisi上场", skipCurrentEntityCheck: true);
		}
	}

	protected override void OnCharacterMorphTypeChanged(Entity entity, EMorphType newMorphType, EMorphType oldMorphType)
	{
		RefreshNoUpdateMeshes(newMorphType);
		if (newMorphType != EMorphType.默认形态)
		{
			SetMorphExploreSkill("Aimisi切换到形态二");
		}
		else
		{
			ResetMorphExploreSkill("Aimisi恢复到形态一");
		}
	}

	protected void OnBeforeUpdateCurrentItem(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (((ObjectBase)(oldEntity?.Entity?)).Id == ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id)
		{
			WorldEntity? entity = newEntity.Entity;
			if (entity != null && ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha() == true)
			{
				ResetMorphExploreSkill("Aimis上4.0机甲", skipCurrentEntityCheck: true);
			}
		}
	}
}
