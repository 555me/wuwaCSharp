using CSharpScript.Game.Ui;

public class RoleFavorViewComponentBase : UiPanelBase
{
	protected RoleFavorContentDataBase? ContentData;

	protected bool IsActive;

	public void SetData(RoleFavorContentDataBase contentData, bool isActive = true)
	{
		ContentData = contentData;
		IsActive = isActive;
		OnSetData(contentData);
		if (isActive)
		{
			OnRefreshView();
		}
		SetComponentActive(isActive);
	}

	protected virtual void OnSetData(RoleFavorContentDataBase contentData)
	{
	}

	protected virtual void OnRefreshView()
	{
	}

	public void SetComponentActive(bool active)
	{
		IsActive = active;
		if (RootItem != null)
		{
			RootItem.SetUIActive(active);
		}
	}

	public RoleFavorContentDataBase? GetContentData()
	{
		return ContentData;
	}

	protected override void OnBeforeDestroy()
	{
		ContentData = null;
		IsActive = false;
	}
}
