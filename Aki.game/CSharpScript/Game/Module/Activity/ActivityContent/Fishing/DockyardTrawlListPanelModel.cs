using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardTrawlListPanelModel : DockyardItemListPanelModel
{
	protected int MaxCount;

	protected override void OnInit()
	{
		ComponentData.TitleText = "Fishing_CageText5";
		ComponentData.HelpBtnId = 194;
		MaxCount = DockyardModel.Instance.TrawlSize;
	}

	public override List<DockyardItemBlockOriginalData> GetShowItemList()
	{
		return DockyardModel.Instance.GetTrawlDataList();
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
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_DraftFull");
		}
		return flag;
	}
}
