using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoSaveMarkItem : UiPanelBase
{
	private enum EChildType
	{
		LogoTexture,
		PlayerNameText,
		PlayerUidText,
		DateText
	}

	public string? DateText;

	public string LogoConfigName = "PhotoLogo";

	protected override void OnRegisterComponent()
	{
		List<(int, Type)> list = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
		if (!string.IsNullOrEmpty(DateText))
		{
			list.Add((3, typeof(UUIText)));
		}
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		string logoPathByLanguage = UiResourceConfig.Instance.GetLogoPathByLanguage(LogoConfigName);
		UUITexture logoTexture = GetTexture(0);
		((UUIItem)logoTexture).SetUIActive(false);
		SetTextureByPath(logoPathByLanguage, GetTexture(0), null, (bool _) =>
		{
			if (logoTexture != null)
			{
				((UUIItem)logoTexture).SetUIActive(true);
				((UUITextureBase)logoTexture).SetSizeFromTexture();
			}
		});
		GetText(1).SetText(FunctionModel.Instance.GetPlayerName() ?? "", true);
		LguiUtil.Instance.SetLocalText(GetText(2), "FriendMyUid", new _003C_003Ez__ReadOnlySingleElementList<object>(FunctionModel.Instance.PlayerId));
		UUIText text = GetText(3);
		if (!string.IsNullOrEmpty(DateText) && text != null)
		{
			text.SetText(DateText, true);
		}
	}

	protected override void OnAfterShow()
	{
		bool global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.PhotoAndShareShowPlayerName, defaultValue: true);
		SetUiActive(global);
	}
}
