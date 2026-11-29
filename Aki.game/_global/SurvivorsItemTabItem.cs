using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class SurvivorsItemTabItem : LoopScrollMediumItemGrid<SurvivorsRogueItemCard>
{
	public Action<SurvivorsRogueItemCard, SurvivorsItemTabItem>? OnClickCallBack;

	protected override void OnRefresh(SurvivorsRogueItemCard data, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			QualityId = data.QualityId
		};
		SurvivorsItem value = SurvivorsRogueConfig.Instance.GetSurvivorsItem(data.Id).Value;
		propMediumItemGrid.IconPath = value.Icon;
		propMediumItemGrid.IsNewVisible = data.LockState != true && data.IsNew == true;
		propMediumItemGrid.BottomTextId = data.TitleId;
		propMediumItemGrid.IsProhibit = data.LockState == true;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected, bForce: true);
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
		OnClickCallBack?.Invoke((SurvivorsRogueItemCard)Data, this);
	}
}
