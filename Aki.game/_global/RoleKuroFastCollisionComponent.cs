using UnrealEngine;

public class RoleKuroFastCollisionComponent : CharacterKuroFastCollisionComponent
{
	private bool HasDodgeTag;

	private bool HasUltimateDodgeTag;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public bool CanDodge()
	{
		if (HasDodgeTag)
		{
			return !HasUltimateDodgeTag;
		}
		return false;
	}

	protected override void OnStartKuroFastCollision()
	{
		bool isListening = IsListening;
		base.OnStartKuroFastCollision();
		if (!isListening && TagComp != null)
		{
			HasDodgeTag = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.角色闪避"]);
			HasUltimateDodgeTag = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.极限闪避"]);
			ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.角色闪避"], OnDodgeTagChanged);
			ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.极限闪避"], OnUltimateDodgeTagChanged);
			if (CanDodge())
			{
				UpdateDodgeState();
			}
		}
	}

	private void OnDodgeTagChanged(int tagId, bool tagExist)
	{
		HasDodgeTag = tagExist;
		UpdateDodgeState();
	}

	private void OnUltimateDodgeTagChanged(int tagId, bool tagExist)
	{
		HasUltimateDodgeTag = tagExist;
		UpdateDodgeState();
	}

	private void UpdateDodgeState()
	{
		UBulletHitWorldEntityManager bulletHitWorldEntityManager = BulletModel.Instance.GetBulletHitWorldEntityManager();
		if (bulletHitWorldEntityManager != null)
		{
			bulletHitWorldEntityManager.SetEntityCanDodge(((ObjectBase)((EntityComponent)this).Entity).Id, CanDodge());
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleKuroFastCollisionComponent roleKuroFastCollisionComponent = (RoleKuroFastCollisionComponent)(object)componentTemplate;
		HasDodgeTag = roleKuroFastCollisionComponent.HasDodgeTag;
		HasUltimateDodgeTag = roleKuroFastCollisionComponent.HasUltimateDodgeTag;
		return true;
	}
}
