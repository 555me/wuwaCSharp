using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardCageListPanelModel : DockyardItemListPanelModel
{
	private int ConfigId;

	private int MaxCount;

	protected override void OnInit()
	{
		ComponentData.TitleText = "Fishing_CageText3";
		ComponentData.HelpBtnId = 193;
		DockyardCageData cageDataByConfigId = FishingModel.Instance.GetCageDataByConfigId(ConfigId);
		MaxCount = ((cageDataByConfigId != null) ? cageDataByConfigId.Data.MaxCount : 0);
		ComponentData.GetCountText = () => ShowItemList.Count + "/" + MaxCount;
		if (GetShowItemList().Count < MaxCount)
		{
			long shipCageNextHarvestTimeStamp = FishingModel.Instance.GetShipCageNextHarvestTimeStamp(ConfigId);
			double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
			double remainTime = ((double)shipCageNextHarvestTimeStamp - serverTimeStamp) / (double)TimeUtil.Instance.InverseMillisecond;
			string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat4(remainTime).CountDownText;
			ComponentData.TimeText = countDownText;
		}
	}

	public void Init(int configId)
	{
		ConfigId = configId;
	}

	public override List<DockyardItemBlockOriginalData> GetShowItemList()
	{
		return FishingModel.Instance.GetCageDataList(ConfigId);
	}

	protected override bool CheckOtherCanDragCondition(bool fromDragResult)
	{
		if (CheckSelectedInList())
		{
			return true;
		}
		bool flag = ShowItemList.Count < MaxCount;
		if (fromDragResult && !flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_CageFull");
		}
		return flag;
	}
}
