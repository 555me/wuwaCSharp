using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerRecommendView : UiViewBase
{
	private enum EChildType
	{
		ScrollView,
		TipText
	}

	private GenericScrollViewNew<TowerRecommendItem, TowerRecommendFormation>? FormationScroll;

	public TowerRecommendView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		FormationScroll = new GenericScrollViewNew<TowerRecommendItem, TowerRecommendFormation>(GetScrollViewWithScrollbar(0), RefreshItem);
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		FormationScroll = null;
	}

	private void RefreshView()
	{
		if (TowerModel.Instance.RecommendFormation != null && TowerModel.Instance.RecommendFormation.Length != 0)
		{
			FormationScroll.SetActive(bActive: true);
			List<TowerRecommendFormation> list = new List<TowerRecommendFormation>();
			int num = TowerModel.Instance.RecommendFormation.Length;
			for (int i = 0; i < num; i++)
			{
				list.Add(TowerModel.Instance.RecommendFormation[i]);
			}
			FormationScroll.RefreshByData(list);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_DataFromOther_Text");
		}
		else
		{
			FormationScroll.SetActive(bActive: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_DataCollation_Text");
		}
	}

	private TowerRecommendItem RefreshItem()
	{
		return new TowerRecommendItem();
	}
}
