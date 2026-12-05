using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerGuidePanel : UiPanelBase
{
	private enum EChildType
	{
		ItemOffset,
		TxtSubTitle,
		TxtTutorials,
		TexPicture,
		ScrollBuff
	}

	private GenericScrollViewNew<TowerBuffShowItem, long>? BuffShowLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BuffShowLayout = new GenericScrollViewNew<TowerBuffShowItem, long>(GetScrollViewWithScrollbar(4), InitBuffItem);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_ImgHelp_DailyTower_001_UI");
		SetTextureByPath(resourcePath, GetTexture(3));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "TowerGuideDes");
	}

	protected override void OnBeforeShow()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		int currentTowerId = TowerModel.Instance.CurrentTowerId;
		if (currentTowerId != 0)
		{
			Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(currentTowerId);
			if (towerInfo.HasValue)
			{
				GenericScrollViewNew<TowerBuffShowItem, long>? buffShowLayout = BuffShowLayout;
				TowerConfig value = towerInfo.Value;
				buffShowLayout.RefreshByData(value.ShowBuffs());
			}
		}
	}

	private TowerBuffShowItem InitBuffItem()
	{
		return new TowerBuffShowItem();
	}
}
