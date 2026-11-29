using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonComponentModel;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankTimeModel : RankTimeItemModelBase
{
	protected override void OnButtonClick()
	{
		TowerDefenseRankViewModelV2 towerDefenseRankViewModelV = new TowerDefenseRankViewModelV2();
		towerDefenseRankViewModelV.InstanceId = InstanceId;
		UiManager.Instance.OpenView(EUiViewName.TowerDefenseRankViewV2, towerDefenseRankViewModelV);
	}

	protected override TableTextArgNew OnGetContent()
	{
		if (TowerDefenseModel.Instance.PhantomMessageCache.IsPassedInstance(InstanceId))
		{
			string bestRecordText = TowerDefenseModel.Instance.RankData.GetBestRecordText(InstanceId);
			return new TableTextArgNew("ChallengeOL_Bestrecord", new _003C_003Ez__ReadOnlySingleElementList<object>(bestRecordText));
		}
		return new TableTextArgNew("ChallengeOL_Norecord");
	}
}
