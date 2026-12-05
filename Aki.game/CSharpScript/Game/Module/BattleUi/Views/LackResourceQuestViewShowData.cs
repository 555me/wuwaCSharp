using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class LackResourceQuestViewShowData : IMissionItemViewShowData
{
	public EMissionItemViewDataSource DataSource => EMissionItemViewDataSource.LackResourceQuest;

	public int ShowPriority { get; private init; }

	public long? ParentId => 0L;

	public long Id { get; private init; }

	public int TrackIconConfigId { get; private init; }

	public string TitleTextKey { get; private init; }

	public LackResourceQuestTextInfo? MainStepInfo { get; private init; }

	public List<LackResourceQuestTextInfo>? SubStepInfos { get; private init; }

	MissionViewStepTextInfoBase IMissionItemViewShowData.MainStepInfo => MainStepInfo;

	IReadOnlyList<MissionViewStepTextInfoBase> IMissionItemViewShowData.SubStepInfos => SubStepInfos;

	public static LackResourceQuestViewShowData Create(int id, int trackIconConfigId, string titleTextKey, LackResourceQuestTextInfo? mainStepText, List<LackResourceQuestTextInfo>? subStepTexts)
	{
		return new LackResourceQuestViewShowData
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
