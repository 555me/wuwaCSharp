using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandbookDisplayGrid : GridProxyAbstract<IHandbookGridData>
{
	private class EComponents
	{
		public const int Texture = 0;

		public const int PanelTitle = 1;

		public const int TxtTitle = 2;

		public const int Button = 3;

		public const int SpriteBg = 4;

		public const int SpriteLockBg = 5;

		public const int TextureLock = 6;
	}

	private int MarkId;

	private IHandbookGridData HandBookGridData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnButtonClicked)) };
	}

	public override void Refresh(IHandbookGridData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		HandBookGridData = data;
		Building buildingById = BuildingConfig.Instance.GetBuildingById(data.Id);
		RefreshTexture(buildingById.BuildingTexture, data.IsUnlock);
		SetPanelTitleVisible(bVisible: true);
		if (data.IsUnlock)
		{
			SetTitleByTextId(buildingById.Name);
		}
		else
		{
			GetText(2).SetText("???", true);
		}
		GetItem(4).SetUIActive(data.IsUnlock);
		GetItem(5).SetUIActive(!data.IsUnlock);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(data.IsUnlock);
		MarkId = buildingById.MapMarkId;
	}

	private void RefreshTexture(string path, bool isUnlock)
	{
		UUITexture texture = GetTexture(0);
		UUITexture textureLock = GetTexture(6);
		((UUIItem)texture).SetUIActive(false);
		((UUIItem)textureLock).SetUIActive(false);
		if (!string.IsNullOrEmpty(path))
		{
			SetTextureByPath(path, texture, null, (bool _) =>
			{
				((UUIItem)texture).SetUIActive(true);
			});
			SetTextureByPath(path, textureLock, null, (bool _) =>
			{
				((UUIItem)textureLock).SetUIActive(!isUnlock);
			});
		}
	}

	private void SetPanelTitleVisible(bool bVisible)
	{
		GetItem(1).SetUIActive(bVisible);
	}

	private void SetTitleByTextId(string textId)
	{
		GetText(2).ShowTextNew(textId);
	}

	private void OnButtonClicked()
	{
		if (HandBookGridData.IsUnlock)
		{
			if (MarkId <= 0)
			{
				Log.Instance.Error((ELogModule)233, (ELogAuthor)59, "HandbookDisplayGrid 无效markId", default(ReadOnlySpan<(string, object)>));
				return;
			}
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = MarkId,
				MarkType = EMarkType.None
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
		else if (UiManager.Instance.IsViewOpen(EUiViewName.MoonChasingMainView))
		{
			MoonChasingController.Instance.OpenBuildingTipsInfoView(HandBookGridData.Id);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Moonfiesta_BuildingUnlock");
		}
	}
}
