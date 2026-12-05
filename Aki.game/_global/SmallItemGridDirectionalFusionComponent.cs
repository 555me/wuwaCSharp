using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class SmallItemGridDirectionalFusionComponent : SmallItemGridComponent
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemIconTag";
	}

	protected override void OnRefresh(object? phantomFetterId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (phantomFetterId == null)
		{
			SetActive(visibility: false);
			return;
		}
		int num = (int)phantomFetterId;
		if (num < 0)
		{
			SetActive(visibility: false);
			return;
		}
		UUITexture texture = GetTexture(0);
		if (num == 0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconElementAttriNone");
			SetTextureByPath(resourcePath, texture);
			SetActive(visibility: true);
			return;
		}
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(num);
		string fetterElementPath = fetterGroupById.FetterElementPath;
		if (string.IsNullOrEmpty(fetterElementPath))
		{
			SetActive(visibility: false);
			return;
		}
		SetTextureByPath(fetterElementPath, texture);
		SetActive(visibility: true);
	}
}
