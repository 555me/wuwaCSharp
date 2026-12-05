using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeNodeData
{
	public int Id;

	public TrapDefenseTech Config;

	public bool IsUnlock;

	public int Row => Config.Row;

	public int Col => Config.Col;

	public ETrapDefenseTalentTreeType Type => (ETrapDefenseTalentTreeType)Config.Type;

	public int Index => (int)(Type - 1) * 2 + Col - 1;

	public string Icon => Config.IconPath;

	public string IconBig => Config.IconPathBig;

	public string Desc => Config.Desc;

	public string Name => Config.Name;

	public static TrapDefenseTalentTreeNodeData Create(TrapDefenseTech config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new TrapDefenseTalentTreeNodeData
		{
			Config = config,
			Id = config.Id
		};
	}

	public void SetUnlock()
	{
		IsUnlock = true;
	}

	public List<ICostData> GetCostData()
	{
		if (IsUnlock)
		{
			return new List<ICostData>();
		}
		CostData item = new CostData
		{
			ItemId = TrapDefenseConfig.Instance.GetTalentTreeCurrencyItemId(),
			Count = TrapDefenseModel.Instance.TalentTreeData.RemainPoints,
			Cost = Config.UnlockCost
		};
		return new List<ICostData> { item };
	}
}
