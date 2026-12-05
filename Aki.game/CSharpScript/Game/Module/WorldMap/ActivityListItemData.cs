using System;

namespace CSharpScript.Game.Module.WorldMap;

public class ActivityListItemData : IActivityListItemData
{
	public EMapPeriodicActivityId Id { get; set; }

	public double LeftTime { get; set; }

	public string LeftTimeText { get; set; }

	public int CurrentNum { get; set; }

	public int TotalNum { get; set; }

	public bool IsFinish { get; set; }

	public bool RedPoint { get; set; }

	public Action OnClickCb { get; set; }

	public Action<IActivityListItemData> OnLeftTimeRefreshCb { get; set; }
}
