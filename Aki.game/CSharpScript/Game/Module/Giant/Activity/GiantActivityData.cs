using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Giant.Activity;

public class GiantActivityData : ActivityBaseData
{
	protected override void PhraseEx(ActivityData data)
	{
		GiantActivityInfo giantActivityInfo = data.GiantActivityInfo;
		if (giantActivityInfo != null)
		{
			GiantModel instance = GiantModel.Instance;
			if (instance != null)
			{
				instance.SetActivityId(Id);
				instance.SetGotRewardIds((IReadOnlyList<int>)giantActivityInfo.GotRewardIds);
				instance.SetInteractedNodeIds((IReadOnlyList<int>)giantActivityInfo.ActiveIds);
				instance.SetTotalStableValue(giantActivityInfo.TotalStableValue);
			}
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (GiantModel.Instance == null)
		{
			return false;
		}
		GiantEcoNetType[] array = new GiantEcoNetType[3]
		{
			default,
			(GiantEcoNetType)1,
			(GiantEcoNetType)2
		};
		foreach (GiantEcoNetType eco in array)
		{
			if (GiantConfig.CanEcoLevelUp(eco) || GiantConfig.HasNewAccessForEco(eco))
			{
				return true;
			}
		}
		if (!GiantConfig.HasClaimableNode())
		{
			return GiantConfig.HasUnreadActivatedNode();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		return GiantConfig.IsActivityAllFinished();
	}
}
