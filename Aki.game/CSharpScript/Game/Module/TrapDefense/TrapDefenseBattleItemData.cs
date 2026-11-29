using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBattleItemData
{
	public TrapDefenseItem Config;

	public int InventoryCount;

	public int LimitCount = 1;

	public string Name => Config.Name;

	public string Desc => Config.Desc;

	public string Icon => Config.Icon;

	public int Type => Config.ItemType;

	public int ExploreToolId => Config.ExploreToolId;

	public bool IsUseSkill => Config.SkillIndex >= 0;

	public int SkillIndex => Config.SkillIndex;

	public static TrapDefenseBattleItemData Create(TrapDefenseItem config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new TrapDefenseBattleItemData
		{
			Config = config
		};
	}

	public void UpdateByServerData(int count, int limitCount)
	{
		InventoryCount = count;
		LimitCount = limitCount;
		EventSystem.Instance.Emit(EEventName.TrapDefenseInventoryDataUpdate);
	}
}
