using System;

namespace CSharpScript.Game.Module.WorldMap.SubViews.ActivityListPanel;

public interface IActivityListPanelItemData
{
	IActivityListItemData Data { get; set; }

	Action OnClickCb { get; set; }
}
