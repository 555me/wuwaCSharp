using System.Collections.Generic;
using UnrealEngine;

public class RoleKuroFastCollisionComponent : BaseKuroFastCollisionComponent
{
	protected BaseTagComponent? TagComp;

	private bool HasDodgeTag;

	private bool HasUltimateDodgeTag;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private bool IsListening;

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

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return base.OnStart();
	}

	protected override void OnStartKuroFastCollision()
	{
		if (IsListening)
		{
			return;
		}
		IsListening = true;
		if (TagComp != null)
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

	protected override void OnStopKuroFastCollision()
	{
		if (IsListening)
		{
			IsListening = false;
			ClearAllTagCountChangedCallback();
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

	private void ListenForTagAddOrRemoveChanged(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		if (TagComp != null)
		{
			ITagTask tagTask = TagComp.ListenForTagAddOrRemove(tagId, onTagChange);
			if (tagTask != null)
			{
				TagTaskList.Add(tagTask);
			}
		}
	}

	private void ClearAllTagCountChangedCallback()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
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
		if (roleKuroFastCollisionComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		HasDodgeTag = roleKuroFastCollisionComponent.HasDodgeTag;
		HasUltimateDodgeTag = roleKuroFastCollisionComponent.HasUltimateDodgeTag;
		if (roleKuroFastCollisionComponent.TagTaskList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagTaskList), "TagTaskList"))
		{
			return false;
		}
		IsListening = roleKuroFastCollisionComponent.IsListening;
		return true;
	}
}
