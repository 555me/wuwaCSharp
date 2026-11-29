namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRewardTabData
{
	public readonly ETrapDefenseRewardType Type;

	public TrapDefenseRewardTabData(ETrapDefenseRewardType type)
	{
		Type = type;
	}

	public string GetTitle()
	{
		return TrapDefenseDefine.rewardTypeNames[Type];
	}

	public string GetProgressText()
	{
		var (value, value2) = TrapDefenseModel.Instance.RewardData.GetRewardProgressByType(Type);
		return $"{value}/{value2}";
	}

	public bool IsFinished()
	{
		var (num, num2) = TrapDefenseModel.Instance.RewardData.GetRewardProgressByType(Type);
		return num >= num2;
	}

	public bool HasRedDot()
	{
		return TrapDefenseModel.Instance.RewardData.IsCanClaimLimitRewardByType(Type);
	}
}
