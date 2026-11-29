using System.Collections.Generic;
using CSharpScript.Game.Phantom.Vision.View;

public class VisionDetailInfoComponentData
{
	public int RoleId;

	public int Cost;

	public PhantomBattleData? DataBase;

	public List<VisionDetailDesc>? DescData;

	public List<AttrListScrollData> GetMainPropData(bool needAddType = false)
	{
		return DataBase.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType, needAddType);
	}

	public List<VisionSubPropData> GetSubPropData()
	{
		return DataBase.GetEquipmentViewPreviewData();
	}

	public void AddDescData(VisionDetailDesc data)
	{
		if (DescData == null)
		{
			DescData = new List<VisionDetailDesc>();
		}
		DescData.Add(data);
	}
}
