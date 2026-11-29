using System;

public class FishingBoatDeathComponent : BaseDeathComponent
{
	private CreatureDataComponent? CreatureDataComponent;

	private BaseTagComponent? TagComponent;

	private BaseSkillComponent? SkillComponent;

	private CharacterBuffComponent? BuffComponent;

	private BaseAttributeComponent? AttributeComponent;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	protected override bool OnInit()
	{
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		SkillComponent = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (!base.OnStart())
		{
			return false;
		}
		if ((int)CreatureDataComponent.GetLivingStatus().GetValueOrDefault() == 1)
		{
			ExecuteDeath(null);
		}
		return true;
	}

	public override bool ExecuteDeath(long? preMessageId)
	{
		if (!base.ExecuteDeath(preMessageId))
		{
			return false;
		}
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]);
		SkillComponent?.StopAllSkills("RoleDeathComponent.ExecuteDeath");
		BuffComponent?.RemoveAllDurationBuffs("实体死亡清理持续型buff");
		AttributeComponent?.ClearSpecialEnergy();
		PlayDeathMontageWithType(ECharacterDeathMontageType.Die, null, preMessageId);
		return true;
	}

	public void ExecuteRevive()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)49, "执行捕鱼船复活", default(ReadOnlySpan<(string, object)>));
		IsDeadInternal = false;
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		FishingBoatDeathComponent fishingBoatDeathComponent = (FishingBoatDeathComponent)(object)componentTemplate;
		if (fishingBoatDeathComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (fishingBoatDeathComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (fishingBoatDeathComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (fishingBoatDeathComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (fishingBoatDeathComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		return true;
	}
}
