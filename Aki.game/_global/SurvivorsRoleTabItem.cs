using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class SurvivorsRoleTabItem : LoopScrollMediumItemGrid<SurvivorsHandbookItemDataBase>
{
	public Action<SurvivorsHandbookItemDataBase, SurvivorsRoleTabItem>? OnClickCallBack;

	protected override void OnRefresh(SurvivorsHandbookItemDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRole value = SurvivorsRogueConfig.Instance.GetSurvivorsRole(data.Id).Value;
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(value.TrialRoleId).Value;
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			Data = data,
			BottomTextId = value2.Name,
			IconPath = value2.RoleHeadIconBig,
			QualityId = value2.QualityId,
			IsProhibit = data.LockState,
			IsNewVisible = data.IsNew
		};
		SetElement(value2.ElementId);
		Apply(parameters);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SetSelected(bSelected: true, bForce: true);
		if (fireEvent)
		{
			OnExtendToggleStateChanged(GetItemGridExtendToggle().ToggleState);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		OnClickCallBack?.Invoke((SurvivorsHandbookItemDataBase)Data, this);
	}
}
