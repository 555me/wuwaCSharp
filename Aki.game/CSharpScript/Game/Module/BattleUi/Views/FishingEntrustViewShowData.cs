using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FishingEntrustViewShowData : IMissionItemViewShowData
{
	public EMissionItemViewDataSource DataSource => EMissionItemViewDataSource.FishingEntrust;

	public int ShowPriority { get; private init; }

	public long? ParentId => 0L;

	public long Id { get; private init; }

	public int TrackIconConfigId { get; private init; }

	public string TitleTextKey { get; private init; }

	public FishingEntrustStepTextInfo? MainStepInfo { get; private init; }

	public List<FishingEntrustStepTextInfo>? SubStepInfos { get; private init; }

	MissionViewStepTextInfoBase IMissionItemViewShowData.MainStepInfo => MainStepInfo;

	IReadOnlyList<MissionViewStepTextInfoBase> IMissionItemViewShowData.SubStepInfos => SubStepInfos;

	public static FishingEntrustViewShowData Create(int id, int trackIconConfigId, string titleTextKey, FishingEntrustStepTextInfo? mainStepText, List<FishingEntrustStepTextInfo>? subStepTexts)
	{
		return new FishingEntrustViewShowData
		{
			Id = id,
			TrackIconConfigId = trackIconConfigId,
			TitleTextKey = titleTextKey,
			MainStepInfo = mainStepText,
			SubStepInfos = subStepTexts,
			ShowPriority = id
		};
	}
}
