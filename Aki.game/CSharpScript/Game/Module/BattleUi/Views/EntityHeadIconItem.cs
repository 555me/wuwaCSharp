using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class EntityHeadIconItem : UiPanelBase
{
	protected int EntityId;

	protected EntityHandle? EntityHandle;

	protected PawnHeadInfoComponent? PawnHeadInfoComponent;

	protected bool HeadDialogVisible;

	public void InitEntityId(int entityId)
	{
		EntityId = entityId;
		EntityHandle = CharacterModel.Instance.GetHandle(entityId);
		EntityHandle? entityHandle = EntityHandle;
		object pawnHeadInfoComponent;
		if (entityHandle == null)
		{
			pawnHeadInfoComponent = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			pawnHeadInfoComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnHeadInfoComponent>() : null);
		}
		PawnHeadInfoComponent = (PawnHeadInfoComponent?)pawnHeadInfoComponent;
	}

	public virtual void Update()
	{
		RefreshAlpha();
	}

	protected void RefreshAlpha()
	{
		if (RootItem != null)
		{
			bool headDialogVisible = GetHeadDialogVisible();
			if (headDialogVisible != HeadDialogVisible)
			{
				HeadDialogVisible = headDialogVisible;
				RootItem.SetAlpha(headDialogVisible ? 0.2f : 1f);
			}
		}
	}

	protected bool GetHeadDialogVisible()
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		return PawnHeadInfoComponent?.IsDialogTextActive() ?? false;
	}
}
