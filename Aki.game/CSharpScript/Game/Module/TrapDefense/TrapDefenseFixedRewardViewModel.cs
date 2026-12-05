using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseFixedRewardViewModel
{
	public TrapDefenseModel Model;

	public static TrapDefenseFixedRewardViewModel Create(TrapDefenseModel model)
	{
		return new TrapDefenseFixedRewardViewModel
		{
			Model = model
		};
	}

	private TrapDefenseFixedRewardViewModel()
	{
	}

	public void OnViewClose()
	{
	}

	public List<TrapDefenseRewardItemData> GetFixedRewardDataList()
	{
		Model.RewardData.SortFixedRewardList();
		return Model.RewardData.FixedRewardDataList;
	}
}
