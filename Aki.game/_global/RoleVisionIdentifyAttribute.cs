using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleVisionIdentifyAttribute : UiPanelBase
{
	private enum EComponent
	{
		VerticalLayout,
		LayoutItem
	}

	public GenericLayout<VisionIdentifyItem, VisionSubPropViewData?>? AttributeScroller;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AttributeScroller = new GenericLayout<VisionIdentifyItem, VisionSubPropViewData>((UUILayoutBase)(object)GetVerticalLayout(0), InitItem);
	}

	private VisionIdentifyItem InitItem()
	{
		return new VisionIdentifyItem();
	}

	public void Refresh(List<VisionSubPropData> data, PhantomBattleData? dataBase, VisionDetailInfoComponentData? detailData)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		VisionAttrRecommendInfo roleCostAttrRecommendInfo = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(detailData.RoleId, detailData.Cost);
		List<AttrRecommendInfo> list = roleCostAttrRecommendInfo?.GetSubAttrRecommendInfo();
		int num = list?.Count ?? 0;
		List<VisionSubPropViewData> list2 = new List<VisionSubPropViewData>();
		foreach (VisionSubPropData datum in data)
		{
			VisionSubPropViewData visionSubPropViewData = new VisionSubPropViewData();
			visionSubPropViewData.Data = datum;
			visionSubPropViewData.SourceView = "VisionEquipmentView";
			visionSubPropViewData.CurrentVisionData = dataBase;
			if (datum.PhantomSubProp != null)
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(datum.PhantomSubProp.PhantomPropId);
				if (roleCostAttrRecommendInfo != null)
				{
					for (int i = 0; i < num; i++)
					{
						if (phantomSubPropertyById.AddType == list[i].GetAddType() && phantomSubPropertyById.PropId == list[i].GetAttrId())
						{
							visionSubPropViewData.NeedHighLight = true;
						}
					}
				}
			}
			list2.Add(visionSubPropViewData);
		}
		AttributeScroller.RefreshByData(list2);
	}
}
