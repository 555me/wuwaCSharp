using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class AdvanceNoticeNewSkinTabView : AdvanceNoticeTabViewBase
{
	private class EComponentDefine
	{
		public const int BgTexture = 0;

		public const int SubTitleText = 1;

		public const int TitleText = 2;

		public const int DescText = 3;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	protected override void RefreshView()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int currentSubTabId = ViewModel.CurrentSubTabId;
		AdvertisingTabCostume advertisingTabCostumeById = AdvanceNoticeConfig.Instance.GetAdvertisingTabCostumeById(currentSubTabId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), advertisingTabCostumeById.SubTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), advertisingTabCostumeById.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), advertisingTabCostumeById.Description);
		SetTextureWithPath(GetTexture(0), advertisingTabCostumeById.MainPic);
	}
}
