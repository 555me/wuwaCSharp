using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ArtemisChatRightItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTime = 0;

		public const int TextureHead = 1;

		public const int TxtPlayerName = 2;

		public const int PnlChatContent = 3;

		public const int TxtChat = 4;

		public const int SpriteIconState = 5;

		public const int TextureChatEmote = 6;

		public const int PnlInput = 7;

		public const int BtnPic = 8;

		public const int TextPic = 9;
	}

	private string? TexturePath;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUISizeControlByOther)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickPictureButton)) };
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public void SetContent(IArtemisChatItemData data)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		SetPlayerHead();
		((ULGUIBehaviour)GetUiSizeControlByOther(3)).GetRootComponent().SetUIActive(!string.IsNullOrEmpty(data.Content));
		if (!string.IsNullOrEmpty(data.Content))
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.ShowTextNew(data.Content);
			}
		}
		bool flag = !string.IsNullOrEmpty(data.PicturePath);
		TexturePath = data.PicturePath;
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		string path = (flag ? null : data.PicturePath);
		TrySetTextureByPath(path, GetTexture(9));
	}

	private void SetPlayerHead()
	{
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(numberPropById.GetValueOrDefault());
		UUITexture headTexture = GetTexture(1);
		UUITexture val = headTexture;
		if (val != null)
		{
			((UUIItem)val).SetUIActive(false);
		}
		if (playerHeadData == null)
		{
			return;
		}
		SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), headTexture, (bool _) =>
		{
			UUITexture val2 = headTexture;
			if (val2 != null)
			{
				((UUIItem)val2).SetUIActive(true);
			}
		});
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew("Activity_ArtemisChatRoverName");
		}
	}

	private void OnClickPictureButton()
	{
		if (!string.IsNullOrEmpty(TexturePath))
		{
			InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(TexturePath);
			InfoDisplayController.Instance.OpenInfoDisplayImgView();
		}
	}
}
