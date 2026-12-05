namespace CSharpScript.Game.Module.ItemReward;

public interface IHonamiTowerSuccessData
{
	IHonamiTowerRecordData[] RecordItemList { get; set; }

	RewardItemData[] RewardItemList { get; set; }
}
