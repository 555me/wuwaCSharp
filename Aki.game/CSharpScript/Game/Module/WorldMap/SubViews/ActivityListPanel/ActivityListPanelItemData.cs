using System;

namespace CSharpScript.Game.Module.WorldMap.SubViews.ActivityListPanel;

public class ActivityListPanelItemData : IActivityListPanelItemData
{
	public IActivityListItemData Data { get; set; }

	public Action OnClickCb { get; set; }
}
