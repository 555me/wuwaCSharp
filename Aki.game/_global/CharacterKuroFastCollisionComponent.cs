using System.Collections.Generic;
using UnrealEngine;

public class CharacterKuroFastCollisionComponent : BaseKuroFastCollisionComponent
{
	protected BaseTagComponent? TagComp;

	private static readonly int DyingTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"];

	private static readonly int IgnoreBulletTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.不被子弹命中"];

	private static readonly int IgnoreEnemyBulletTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不被敌方子弹命中"];

	private bool HasDyingTag;

	private bool HasIgnoreBulletTag;

	private bool HasIgnoreEnemyBulletTag;

	protected readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	protected bool IsListening;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return base.OnStart();
	}

	protected override bool OnEnd()
	{
		bool result = base.OnEnd();
		TagComp = null;
		return result;
	}

	protected override void OnStartKuroFastCollision()
	{
		base.OnStartKuroFastCollision();
		if (!IsListening)
		{
			IsListening = true;
			if (TagComp != null)
			{
				HasDyingTag = TagComp.HasTag(DyingTagId);
				HasIgnoreBulletTag = TagComp.HasTag(IgnoreBulletTagId);
				HasIgnoreEnemyBulletTag = TagComp.HasTag(IgnoreEnemyBulletTagId);
				ListenForTagAddOrRemoveChanged(DyingTagId, OnDyingTagChanged);
				ListenForTagAddOrRemoveChanged(IgnoreBulletTagId, OnIgnoreBulletTagChanged);
				ListenForTagAddOrRemoveChanged(IgnoreEnemyBulletTagId, OnIgnoreEnemyBulletTagChanged);
				UpdateDyingState();
				UpdateIgnoreBulletState();
				UpdateIgnoreEnemyBulletState();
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

	private void OnDyingTagChanged(int tagId, bool tagExist)
	{
		HasDyingTag = tagExist;
		UpdateDyingState();
	}

	private void OnIgnoreBulletTagChanged(int tagId, bool tagExist)
	{
		HasIgnoreBulletTag = tagExist;
		UpdateIgnoreBulletState();
	}

	private void OnIgnoreEnemyBulletTagChanged(int tagId, bool tagExist)
	{
		HasIgnoreEnemyBulletTag = tagExist;
		UpdateIgnoreEnemyBulletState();
	}

	protected void ListenForTagAddOrRemoveChanged(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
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

	private void UpdateDyingState()
	{
		UBulletHitWorldEntityManager bulletHitWorldEntityManager = BulletModel.Instance.GetBulletHitWorldEntityManager();
		if (bulletHitWorldEntityManager != null && ((UnrealObject)bulletHitWorldEntityManager).IsValid())
		{
			bulletHitWorldEntityManager.SetEntityDying(((ObjectBase)((EntityComponent)this).Entity).Id, HasDyingTag);
		}
	}

	private void UpdateIgnoreBulletState()
	{
		UBulletHitWorldEntityManager bulletHitWorldEntityManager = BulletModel.Instance.GetBulletHitWorldEntityManager();
		if (bulletHitWorldEntityManager != null && ((UnrealObject)bulletHitWorldEntityManager).IsValid())
		{
			bulletHitWorldEntityManager.SetEntityIgnoreBullet(((ObjectBase)((EntityComponent)this).Entity).Id, HasIgnoreBulletTag);
		}
	}

	private void UpdateIgnoreEnemyBulletState()
	{
		UBulletHitWorldEntityManager bulletHitWorldEntityManager = BulletModel.Instance.GetBulletHitWorldEntityManager();
		if (bulletHitWorldEntityManager != null && ((UnrealObject)bulletHitWorldEntityManager).IsValid())
		{
			bulletHitWorldEntityManager.SetEntityIgnoreEnemyBullet(((ObjectBase)((EntityComponent)this).Entity).Id, HasIgnoreEnemyBulletTag);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterKuroFastCollisionComponent characterKuroFastCollisionComponent = (CharacterKuroFastCollisionComponent)(object)componentTemplate;
		if (characterKuroFastCollisionComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		HasDyingTag = characterKuroFastCollisionComponent.HasDyingTag;
		HasIgnoreBulletTag = characterKuroFastCollisionComponent.HasIgnoreBulletTag;
		HasIgnoreEnemyBulletTag = characterKuroFastCollisionComponent.HasIgnoreEnemyBulletTag;
		if (characterKuroFastCollisionComponent.TagTaskList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagTaskList), "TagTaskList"))
		{
			return false;
		}
		IsListening = characterKuroFastCollisionComponent.IsListening;
		return true;
	}
}
