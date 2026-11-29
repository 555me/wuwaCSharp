using System;

namespace CSharpScript.Game.Module.WorldMap;

public interface IActivityListItemData
{
	EMapPeriodicActivityId Id { get; set; }

	double LeftTime { get; set; }

	string LeftTimeText { get; set; }

	int CurrentNum { get; set; }

	int TotalNum { get; set; }

	bool IsFinish { get; set; }

	bool RedPoint { get; set; }

	Action OnClickCb { get; set; }

	Action<IActivityListItemData> OnLeftTimeRefreshCb { get; set; }
}
