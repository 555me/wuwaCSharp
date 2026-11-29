using Aki.Game.Module.MechaSystem.Data;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaStuntItemGridRedDotComponent : MediumItemGridComponent
{
	private ERedDotName? RedDotName;

	private int StuntId;

	private UUIItem? BoundRedDotItem;

	private bool IsBindingActive;

	protected override string GetResourceId()
	{
		return "UiItem_ItemRedDot";
	}

	protected override void OnRefresh(object? data = null)
	{
		UnBindRedDot();
		if (!(data is MechaStuntItemGridRedDotData mechaStuntItemGridRedDotData))
		{
			RedDotName = null;
			SetActive(visibility: false);
		}
		else
		{
			RedDotName = mechaStuntItemGridRedDotData.RedDotName;
			StuntId = mechaStuntItemGridRedDotData.StuntId;
			SetActive(visibility: true);
		}
	}

	public override void SetActive(bool visibility)
	{
		IsBindingActive = visibility;
		if (!visibility)
		{
			UnBindRedDot();
		}
		base.SetActive(visibility);
		if (visibility)
		{
			BindRedDot();
		}
	}

	protected override void OnAfterShow()
	{
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	protected override void OnDeactivate()
	{
		UnBindRedDot();
		RedDotName = null;
		IsBindingActive = false;
	}

	private void UnBindRedDot()
	{
		if (RedDotName.HasValue && BoundRedDotItem != null)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, BoundRedDotItem, StuntId);
			BoundRedDotItem = null;
		}
	}

	private void BindRedDot()
	{
		if (IsBindingActive && RedDotName.HasValue && RootItem != null && !WaitToDestroy)
		{
			BoundRedDotItem = RootItem;
			RedDotController.Instance.BindRedDot(RedDotName.Value, BoundRedDotItem, null, StuntId);
		}
	}
}
