using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;

public class WorldMapSecondaryUiContext
{
	private ButtonItem? ConfirmButtonItem;

	private bool IsConfirmBtnActiveInner = true;

	public MarkItem? MarkItem { get; set; }

	public TSetSpriteByPathAction? SetSpriteByPathAction { get; set; }

	public UUISprite? Icon { get; set; }

	public UUIText? Title { get; set; }

	public UUIText? AreaText { get; set; }

	public UUIItem? AreaIconItem { get; set; }

	public UUIText? DescriptionText { get; set; }

	public ButtonItem? TrackButtonItem { get; set; }

	public UUISprite? DownStateIcon { get; set; }

	public UUIItem? PanelProgressItem { get; set; }

	public UUIVerticalLayout? PanelListLayout { get; set; }

	public UUIButtonComponent? DelButton { get; set; }

	public MapTipsActivateTipPanel? MapTipsActivateTipPanel { get; set; }

	public bool TakeAction { get; set; }

	public void SetConfirmBtnItem(ButtonItem item)
	{
		ConfirmButtonItem = item;
	}

	public void SetConfirmBtnActive(bool active)
	{
		ConfirmButtonItem?.SetActive(active);
		IsConfirmBtnActiveInner = active;
	}

	public bool GetIsConfirmBtnActive()
	{
		if (ConfirmButtonItem != null)
		{
			return IsConfirmBtnActiveInner;
		}
		return false;
	}

	public void SetConfirmBtnText(string? textId, params object[] args)
	{
		if (textId != null)
		{
			ConfirmButtonItem?.TrySetLocalTextNew(textId, args);
		}
	}

	public void SetConfirmBtnEnableClick(bool state)
	{
		ConfirmButtonItem?.SetEnableClick(state);
	}
}
