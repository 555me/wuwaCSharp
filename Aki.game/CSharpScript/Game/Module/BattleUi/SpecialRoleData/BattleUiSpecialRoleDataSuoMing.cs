using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataSuoMing : BattleUiSpecialRoleDataBase
{
	protected override void OnInit()
	{
		base.OnInit();
		if (RoleData != null)
		{
			RoleData.CheckEnergyTag = true;
			RoleData.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1SuomingMd10011.大招状态.大招解锁"], OnEnergyTagChanged);
			RoleData.AttributeComponent?.AddListener((EAttributeType)60, OnEnergyChanged);
			RoleData.AttributeComponent?.AddListener((EAttributeType)59, OnEnergyChanged);
		}
		RefreshSuperSkillState();
	}

	protected override void OnClear()
	{
		RoleData?.AttributeComponent?.RemoveListener((EAttributeType)60, OnEnergyChanged);
		RoleData?.AttributeComponent?.RemoveListener((EAttributeType)59, OnEnergyChanged);
	}

	private void OnEnergyTagChanged(int tagId, bool tagExist)
	{
		RefreshSuperSkillState();
	}

	private void OnEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshSuperSkillState();
	}

	private void RefreshSuperSkillState()
	{
		BaseAttributeComponent baseAttributeComponent = RoleData?.AttributeComponent;
		BaseTagComponent baseTagComponent = RoleData?.GameplayTagComponent;
		if (baseAttributeComponent == null || baseTagComponent == null)
		{
			RoleData?.SetHasEnergyTag(tagExist: false);
			return;
		}
		float currentValue = baseAttributeComponent.GetCurrentValue((EAttributeType)60);
		float currentValue2 = baseAttributeComponent.GetCurrentValue((EAttributeType)59);
		bool flag = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1SuomingMd10011.大招状态.大招解锁"]);
		RoleData?.SetHasEnergyTag(flag && currentValue >= currentValue2);
	}
}
