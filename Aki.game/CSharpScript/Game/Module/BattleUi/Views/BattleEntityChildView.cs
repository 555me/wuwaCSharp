using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleEntityChildView : BattleChildView
{
	private Entity? Entity;

	private readonly Dictionary<EAttributeType, Action<EAttributeType, float, float>> AttributeChangedCallbackMap = new Dictionary<EAttributeType, Action<EAttributeType, float, float>>();

	private readonly List<ITagTask> TagCountChangeTaskList = new List<ITagTask>();

	private readonly List<ITagTask> TagSignificantChangedTaskList = new List<ITagTask>();

	private readonly List<UAsyncTaskEffectApplied> GameplayEffectAppliedTaskList = new List<UAsyncTaskEffectApplied>();

	public override void Reset()
	{
		Deactivate(Entity);
		base.Reset();
	}

	public void Reactivate(Entity entity)
	{
		if (!ObjectSystem.Instance.IsValid((ObjectBase)(object)entity))
		{
			return;
		}
		if (IsValid())
		{
			if (GetEntityId() != ((ObjectBase)entity).Id)
			{
				Deactivate(GetEntity());
				Activate(entity);
			}
		}
		else
		{
			Activate(entity);
		}
	}

	public void Activate(Entity entity)
	{
		if (ObjectSystem.Instance.IsValid((ObjectBase)(object)entity))
		{
			Entity = entity;
			OnActivate();
			AddEntityEvents(entity);
		}
	}

	public void Deactivate(Entity? entity)
	{
		if (ObjectSystem.Instance.IsValid((ObjectBase)(object)entity))
		{
			if (!ObjectSystem.Instance.IsValid((ObjectBase)(object)Entity))
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "在休眠时，当前实体不存在，请先调用Activate", default(ReadOnlySpan<(string, object)>));
				return;
			}
			if (GetEntityId() != ((ObjectBase)entity).Id)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "在休眠时，休眠实体不是当前实体", default(ReadOnlySpan<(string, object)>));
				return;
			}
			RemoveEntityEvents(entity);
			OnDeactivate();
			Entity = null;
		}
	}

	protected virtual void OnActivate()
	{
	}

	protected virtual void OnDeactivate()
	{
	}

	protected virtual void AddEntityEvents(Entity entity)
	{
	}

	protected virtual void RemoveEntityEvents(Entity entity)
	{
		ClearAllAttributeChangedCallback(entity);
		ClearAllTagCountChangedCallback();
		ClearAllTagSignificantChangedCallback();
		ClearAllGameplayEffectAppliedCallback();
	}

	public Entity? GetEntity()
	{
		return Entity;
	}

	public int? GetEntityId()
	{
		return ((ObjectBase)(Entity?)).Id;
	}

	public virtual bool IsValid()
	{
		return ObjectSystem.Instance.IsValid((ObjectBase)(object)Entity);
	}

	protected void ListenForAttributeChanged(Entity entity, EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent component = entity.GetComponent<BaseAttributeComponent>();
		if (component != null)
		{
			component.AddListener(attributeId, onAttributeChanged);
			AttributeChangedCallbackMap[attributeId] = onAttributeChanged;
		}
	}

	protected void RemoveListenAttributeChanged(Entity entity, EAttributeType attributeId, Action<EAttributeType, float, float> onAttributeChanged)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent component = entity.GetComponent<BaseAttributeComponent>();
		if (component != null)
		{
			component.RemoveListener(attributeId, onAttributeChanged);
			AttributeChangedCallbackMap.Remove(attributeId);
		}
	}

	private void ClearAllAttributeChangedCallback(Entity entity)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent component = entity.GetComponent<BaseAttributeComponent>();
		if (component == null)
		{
			return;
		}
		foreach (var (attrId, callback) in AttributeChangedCallbackMap)
		{
			component.RemoveListener(attrId, callback);
		}
	}

	protected void ListenForTagCountChanged(Entity entity, OneOf<int, string> effectGameplayTag, BaseTagComponent.TTagChangedCallback onGameplayEffectStackChange)
	{
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			int tagId = 0;
			if (effectGameplayTag.IsT1)
			{
				tagId = effectGameplayTag.AsT1;
			}
			else if (effectGameplayTag.IsT2)
			{
				tagId = GameplayTagUtils.GetTagIdByName(effectGameplayTag.AsT2);
			}
			ITagTask item = component.ListenForTagAnyCountChanged(tagId, onGameplayEffectStackChange);
			TagCountChangeTaskList.Add(item);
		}
	}

	private void ClearAllTagCountChangedCallback()
	{
		foreach (ITagTask tagCountChangeTask in TagCountChangeTaskList)
		{
			tagCountChangeTask.EndTask();
		}
		TagCountChangeTaskList.Clear();
	}

	protected void ListenForTagSignificantChanged(Entity entity, int gameplayTagId, BaseTagComponent.TTagSwitchedCallback callback)
	{
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			ITagTask item = component.ListenForTagAddOrRemove(gameplayTagId, callback);
			TagSignificantChangedTaskList.Add(item);
		}
	}

	protected void ListenForTagAddNewOrRemovedWithTag(BaseTagComponent tagComponent, int gameplayTagId, BaseTagComponent.TTagSwitchedCallback callback, Stat? callbackStat = null)
	{
		ITagTask item = tagComponent.ListenForTagAddOrRemove(gameplayTagId, callback, callbackStat);
		TagSignificantChangedTaskList.Add(item);
	}

	private void ClearAllTagSignificantChangedCallback()
	{
		foreach (ITagTask tagSignificantChangedTask in TagSignificantChangedTaskList)
		{
			tagSignificantChangedTask.EndTask();
		}
		TagSignificantChangedTaskList.Clear();
	}

	private void ClearAllGameplayEffectAppliedCallback()
	{
		foreach (UAsyncTaskEffectApplied gameplayEffectAppliedTask in GameplayEffectAppliedTaskList)
		{
			gameplayEffectAppliedTask.EndTask();
		}
		GameplayEffectAppliedTaskList.Clear();
	}
}
