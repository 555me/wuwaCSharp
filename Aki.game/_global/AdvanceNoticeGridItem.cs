using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdvanceNoticeGridItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemButton = 0;

		public const int BgTexture = 1;

		public const int TypeIconSprite = 2;

		public const int TitleDescText = 3;
	}

	private int TabId;

	private UUITextureTransitionComponent? TextureTransitionComp;

	public readonly int AdvertisingPageInfoId;

	public AdvanceNoticeGridItem(int advertisingPageInfoId)
	{
		AdvertisingPageInfoId = advertisingPageInfoId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnItemButtonClick)) };
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetTexture(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
		TextureTransitionComp = (UUITextureTransitionComponent?)(object)((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
	}

	public void RefreshByTabId(int tabId)
	{
		TabId = tabId;
		Refresh();
	}

	public void Refresh()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AdvertisingTabInfo advertisingTabInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingTabInfoById(TabId);
		SetTextureByPath(advertisingTabInfoById.EntryButtonImage, GetTexture(1), null, (bool _) =>
		{
			TextureTransitionComp.SetAllStateTexture(((UUITextureBase)GetTexture(1)).GetTexture());
		});
		SetSpriteByPath(advertisingTabInfoById.TabIcon, GetSprite(2), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), advertisingTabInfoById.EntryButtonText);
	}

	private void OnItemButtonClick()
	{
		AdvanceNoticeController.Instance?.OpenAdvanceNoticeView(AdvertisingPageInfoId, TabId);
	}
}
