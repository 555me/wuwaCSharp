using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookPhotoShareView : UiPanelBase
{
	private enum EComponents
	{
		Texture,
		TitleItem,
		TypeText,
		NameText,
		DateItem,
		DateArtText
	}

	private HandBookPhotoData? HandBookPhotoData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(5, typeof(UUIArtText)),
			(1, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnBeforeShowImplement()
	{
		EventSystem.Instance.Add(EEventName.OnPhotoSaveViewPersonalInfoShowRefresh, (Action)OnPersonalInfoShowRefresh);
	}

	protected override void OnAfterHideImplement()
	{
		EventSystem.Instance.Remove(EEventName.OnPhotoSaveViewPersonalInfoShowRefresh, (Action)OnPersonalInfoShowRefresh);
	}

	private void OnPersonalInfoShowRefresh()
	{
		UpdatePersonalInfoShowView();
	}

	private void UpdatePersonalInfoShowView()
	{
		bool global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.PhotoAndShareShowPlayerName, defaultValue: true);
		GetItem(1).SetUIActive(global);
		GetItem(4).SetUIActive(global);
	}

	protected override void OnStart()
	{
		HandBookPhotoData = OpenParam as HandBookPhotoData;
		if (HandBookPhotoData != null)
		{
			int index = HandBookPhotoData.Index;
			GetText(2).SetText(HandBookPhotoData.TypeText[index], true);
			GetText(3).SetText(HandBookPhotoData.NameText[index], true);
			EHandBookTabType handBookType = HandBookPhotoData.HandBookType;
			int id = HandBookPhotoData.ConfigId[index];
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(handBookType, id);
			string text = TimeUtil.Instance.DateFormat9String(handBookInfo.CreateTimeStampSecond);
			UUIArtText? artText = GetArtText(5);
			if (artText != null)
			{
				artText.SetText(text);
			}
			UUITexture texture = GetTexture(0);
			SetTextureByPath(HandBookPhotoData.TextureList[index], texture);
			UpdatePersonalInfoShowView();
		}
	}
}
