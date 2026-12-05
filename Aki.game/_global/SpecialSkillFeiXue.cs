using System.Collections.Generic;
using Aki.Protocol;

public class SpecialSkillFeiXue(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private Entity? Entity;

	private BaseAttributeComponent? AttributeComponent;

	private RoleTagComponent? TagComponent;

	private CharacterActorComponent? ActorComponent;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private bool HasMorphTag;

	private bool HasEnableMorphTag;

	public override void OnStart()
	{
		Entity = ((EntityComponent)SpecialSkillComponent).Entity;
		AttributeComponent = Entity.GetComponent<BaseAttributeComponent>();
		TagComponent = Entity.GetComponent<RoleTagComponent>();
		ActorComponent = Entity.CheckGetComponent<CharacterActorComponent>();
		Entity.GetComponent<RoleEnergyComponent>()?.SetEnableRefreshStarScarByEnergy(enable: false);
		HasMorphTag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.状态标识.神刀解放"]) ?? false;
		HasEnableMorphTag = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.状态标识.拔刀解禁"]) ?? false;
		RefreshStarScarMaterial();
		AttributeComponent?.AddListener((EAttributeType)60, RefreshStarScarMaterialProperty);
		AttributeComponent?.AddListener((EAttributeType)59, RefreshStarScarMaterialProperty);
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.状态标识.神刀解放"], OnMorphTagChange);
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.状态标识.拔刀解禁"], OnEnableMorphTagChange);
	}

	public override void OnEnd()
	{
		AttributeComponent?.RemoveListener((EAttributeType)60, RefreshStarScarMaterialProperty);
		AttributeComponent?.RemoveListener((EAttributeType)59, RefreshStarScarMaterialProperty);
		ClearAllTagTask();
	}

	protected void ListenForTagAddOrRemove(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		RoleTagComponent tagComponent = TagComponent;
		if (tagComponent != null)
		{
			ITagTask item = tagComponent.ListenForTagAddOrRemove(tagId, onTagChange);
			TagTaskList.Add(item);
		}
	}

	protected void ClearAllTagTask()
	{
		if (TagTaskList == null)
		{
			return;
		}
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}

	private void RefreshStarScarMaterialProperty(EAttributeType attribute, float newValue, float oldValue)
	{
		RefreshStarScarMaterial();
	}

	public void RefreshStarScarMaterial()
	{
		if (AttributeComponent != null)
		{
			ActorComponent?.Actor?.CharRenderingComponent.SetStarScarEnergy(GetEnergyPercent());
		}
	}

	private float GetEnergyPercent()
	{
		if (!HasMorphTag)
		{
			if (HasEnableMorphTag)
			{
				return 1f;
			}
			return 0f;
		}
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)60);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)59);
		return currentValue / currentValue2;
	}

	private void OnMorphTagChange(int tagId, bool tagExist)
	{
		HasMorphTag = tagExist;
		RefreshStarScarMaterial();
	}

	private void OnEnableMorphTagChange(int tagId, bool tagExist)
	{
		HasEnableMorphTag = tagExist;
		RefreshStarScarMaterial();
	}
}
