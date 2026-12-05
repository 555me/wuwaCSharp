using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAlbumConfirmItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText))
		};
	}

	public void SetState(EBrochureState state, int conditionGroupId)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(state == EBrochureState.Unlock);
		}
		bool flag = SpringManorModel.Instance.IsQuestTracking(conditionGroupId);
		switch (state)
		{
		case EBrochureState.Lock:
			if (flag)
			{
				UUIText? text2 = GetText(5);
				if (text2 != null)
				{
					text2.ShowTextNew("PictureAlbum_BtnName_UnTrack");
				}
			}
			else
			{
				UUIText? text3 = GetText(5);
				if (text3 != null)
				{
					text3.ShowTextNew("PictureAlbum_BtnName_Track");
				}
			}
			break;
		case EBrochureState.Unlock:
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.ShowTextNew("PictureAlbum_BtnName_Receive");
			}
			break;
		}
		}
		SetBtnBg(state == EBrochureState.Lock);
	}

	public void SetBtnBg(bool isTrackBtn)
	{
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!isTrackBtn);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(isTrackBtn);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!isTrackBtn);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(isTrackBtn);
		}
	}
}
