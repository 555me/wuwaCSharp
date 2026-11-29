using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public interface IMissionItemViewShowData
{
	EMissionItemViewDataSource DataSource { get; }

	long Id { get; }

	int ShowPriority { get; }

	int TrackIconConfigId { get; }

	string? TitleTextKey { get; }

	MissionViewStepTextInfoBase? MainStepInfo { get; }

	IReadOnlyList<MissionViewStepTextInfoBase>? SubStepInfos { get; }

	long? ParentId { get; }
}
