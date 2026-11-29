using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardWareHouseListPanelModel : DockyardItemListPanelModel
{
	protected override void OnInit()
	{
		ComponentData.TitleText = "Fishing_CageText1";
	}

	public override List<DockyardItemBlockOriginalData> GetShowItemList()
	{
		return DockyardModel.Instance.GetWareHouseDataList();
	}
}
