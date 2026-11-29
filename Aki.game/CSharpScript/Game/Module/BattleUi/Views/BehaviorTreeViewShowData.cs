using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BehaviorTreeViewShowData : IMissionItemViewShowData
{
	public BtType BtType;

	public int TreeConfigId;

	public bool IsInChallenge;

	public BehaviorTreeStepTextInfo? MainStepInfo;

	public List<BehaviorTreeStepTextInfo>? SubStepInfos;

	public EMissionItemViewDataSource DataSource => EMissionItemViewDataSource.BehaviorTree;

	public long Id { get; private init; }

	public int TrackIconConfigId { get; private init; }

	public int ShowPriority { get; private init; }

	public string? TitleTextKey { get; private init; }

	public long? ParentId { get; private init; }

	MissionViewStepTextInfoBase IMissionItemViewShowData.MainStepInfo => MainStepInfo;

	IReadOnlyList<MissionViewStepTextInfoBase> IMissionItemViewShowData.SubStepInfos => SubStepInfos;

	public static BehaviorTreeViewShowData Create(BtType btType, long treeIncId, int treeConfigId, bool bInChallenge, int trackIconConfigId, int showPriority, string? titleTextKey, BehaviorTreeStepTextInfo? mainStepText, List<BehaviorTreeStepTextInfo>? subStepText, long? parentId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new BehaviorTreeViewShowData
		{
			BtType = btType,
			Id = treeIncId,
			TreeConfigId = treeConfigId,
			IsInChallenge = bInChallenge,
			TrackIconConfigId = trackIconConfigId,
			ShowPriority = showPriority,
			TitleTextKey = titleTextKey,
			MainStepInfo = mainStepText,
			SubStepInfos = subStepText,
			ParentId = parentId
		};
	}
}
