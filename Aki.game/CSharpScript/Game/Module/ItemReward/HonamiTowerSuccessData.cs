namespace CSharpScript.Game.Module.ItemReward;

public class HonamiTowerSuccessData : IHonamiTowerSuccessData
{
	public IHonamiTowerRecordData[] RecordItemList { get; set; }

	public RewardItemData[] RewardItemList { get; set; }
}
