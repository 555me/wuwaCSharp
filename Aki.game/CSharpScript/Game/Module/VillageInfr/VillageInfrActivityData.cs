using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrActivityData : ActivityBaseData
{
	protected override void OnInit(ActivityData data)
	{
	}

	protected override void PhraseEx(ActivityData data)
	{
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckRedDot();
	}

	public bool CheckRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		VillageInfrModel instance = VillageInfrModel.Instance;
		if (!instance.HasTreeCanLevelUp() && !instance.GetCanVillageLevelUp() && !instance.HasScoreReward())
		{
			return instance.GetTaskRedDot();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		VillageInfrModel instance = VillageInfrModel.Instance;
		VillageInfrConfig instance2 = VillageInfrConfig.Instance;
		bool flag = false;
		foreach (IVillageInfrTreeData allTreeDatum in instance.GetAllTreeData())
		{
			if ((int)allTreeDatum.Status != 2)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return false;
		}
		if (instance.GetVillageLevel() < instance2.GetInfrMaxLevel())
		{
			return false;
		}
		bool flag2 = false;
		foreach (InfrV2ScoreReward item in instance2.GetScoreReward())
		{
			InfrV2ScoreReward current = item;
			if (!instance.IsScoreRewardReceived(current.Id))
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			return false;
		}
		bool flag3 = false;
		foreach (VillageInfrLimitTaskData activityTaskData in instance.GetActivityTaskDataList())
		{
			if ((int)activityTaskData.Status != 2)
			{
				flag3 = true;
				break;
			}
		}
		if (flag3)
		{
			return false;
		}
		return true;
	}

	public override ERedDotName? GetExternalButtonRedPointName()
	{
		return ERedDotName.VillageInfr;
	}
}
