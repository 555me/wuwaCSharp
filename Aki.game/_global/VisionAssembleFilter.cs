using System.Collections.Generic;
using FilterDefine;

public class VisionAssembleFilter : CommonFilter
{
	private object GetVisionAssembleGroupAttribute(object data, Dictionary<int, string> currentSelectMap)
	{
		List<int> list = new List<int>();
		foreach (VisionAssembleAttrData visionAssembleViewAttrDatum in VisionEquipGroupModel.Instance.GetVisionAssembleViewAttrData((int)data, compareMode: false, 0))
		{
			int attrId = visionAssembleViewAttrDatum.AttrId;
			int num = ((!visionAssembleViewAttrDatum.IfPercentage) ? 1 : 2);
			int item = attrId * 10 + num;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Attribute, GetVisionAssembleGroupAttribute);
	}
}
