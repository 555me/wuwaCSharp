using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class FloroRanchUiItemBase : UiPanelBase
{
	protected FloroRanchEntityBase? Entity;

	public bool CanBindEntity = true;

	protected Action<int> OnEntityChangedCallback = (int point) =>
	{
	};

	public FloroRanchEntityBase? GetEntity()
	{
		return Entity;
	}

	public void BindData(FloroRanchEntityBase entity)
	{
		if (!CanBindEntity)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, GetType().Name + " 已经绑定了数据", new ReadOnlySpan<(string, object)>(("entity", (object)entity.Info())));
			return;
		}
		Entity = entity;
		CanBindEntity = false;
		OnEntityChangedCallback?.Invoke(entity.GetPoint());
	}

	public void UnbindData()
	{
		if (Entity != null)
		{
			int point = Entity.GetPoint();
			Entity = null;
			CanBindEntity = true;
			OnEntityChangedCallback?.Invoke(point);
		}
	}

	public virtual UniTask ShowUiItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask HideUiItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask RefreshItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayShowAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayNormalAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayHideAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	public virtual UniTask MoveToItem(UUIItem targetItem)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask MoveToOriginalPosition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void MoveToOriginalPositionImmediate()
	{
	}

	public virtual Nullable GetRewardPopTransform()
	{
		return null;
	}

	public virtual UniTask PlayEatAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayBeEatAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlaySacrificeAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayFusionHideAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayFusionShowAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayEvolveUpAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlaySkillAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void ShowCoinNiagara(long count)
	{
	}

	public void ResetLayer()
	{
		int hierarchyIndex = Entity?.CheckGetComponent<FloroRanchEntityDataComponent>()?.Point ?? (-1);
		GetOriginalItem().SetHierarchyIndex(hierarchyIndex);
	}

	public void SetLayerTop()
	{
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetHierarchyIndex(99);
		}
	}

	public void BindEntityChangedCallback(Action<int> callback)
	{
		OnEntityChangedCallback = callback;
	}
}
