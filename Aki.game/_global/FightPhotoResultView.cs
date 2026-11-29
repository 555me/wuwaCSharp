using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FightPhotoResultView : UiViewBase
{
	private enum EComponents
	{
		BtnClose,
		ItemPhotoSingleShowPanel,
		TextureBigPhoto1,
		TextureBigPhoto2,
		TextureBigPhoto3,
		TextTitle,
		TextureSmallPhoto1,
		TextureSmallPhoto2,
		TextureSmallPhoto3,
		TextureRoleHead,
		TextDialogue,
		BtnContinue,
		BtnBack,
		ItemPhotoAllShowPanel,
		ItemSuccessPanel,
		BtnLevelSelect,
		TextBtn
	}

	public FightPhotoResultView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUITexture)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIText)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCloseBtnClicked)),
			(11, new Action(OnContinueBtnClicked)),
			(12, new Action(OnBackBtnClicked)),
			(15, new Action(OnLevelSelectBtnClicked))
		};
	}

	protected override void OnStart()
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		List<UTexture2D> savedFightPhotos = PhotographController.Instance.GetSavedFightPhotos();
		int count = savedFightPhotos.Count;
		for (int i = 0; i < count; i++)
		{
			UTexture2D texture = savedFightPhotos[i];
			UUITexture texture2 = GetTexture(6 + i);
			SetTextureWithAutoFit(texture2, texture);
			UUITexture texture3 = GetTexture(2 + i);
			SetTextureWithAutoFit(texture3, texture);
		}
		FightPhotoActivityData? activityData = FightPhotoController.Instance.GetActivityData();
		FightPhotoLevelData currentLevelData = activityData.GetCurrentLevelData();
		SetTextureByPath(currentLevelData.NpcHeadIcon, GetTexture(9));
		LguiUtil.Instance.SetLocalTextNew(GetText(10), currentLevelData.NpcDialogue);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(currentLevelData.Name, (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(currentLevelData.IsDifficulty ? "FightPhotoDifficulty" : "FightPhotoEasy", (string)null);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(localTextNew + "-" + localTextNew2, true);
		}
		FightPhotoLevelData nextLevelData = activityData.GetNextLevelData(currentLevelData.LevelId);
		bool flag = nextLevelData?.IsUnLock ?? false;
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (flag)
		{
			string localTextNew3 = ConfigMultiTextLang.GetLocalTextNew(nextLevelData.LevelSimpleName, (string)null);
			LguiUtil.Instance.SetLocalTextNew(GetText(16), "FightPhoto_Nextlevel_Buttun", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew3));
		}
	}

	private void SetTextureWithAutoFit(UUITexture uiTexture, UTexture2D texture)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		((UUITextureBase)uiTexture).SetTexture((UTexture)(object)texture);
		int num = texture.Blueprint_GetSizeX();
		int num2 = texture.Blueprint_GetSizeY();
		float width = ((UUIItem)uiTexture).GetWidth();
		float height = ((UUIItem)uiTexture).GetHeight();
		int num3 = num / num2;
		float num4 = width / height;
		FVector4 val = new FVector4(0f, 0f, 1f, 1f);
		if ((float)num3 > num4)
		{
			float num5 = height / (float)num2;
			float num6 = width / num5;
			float num7 = ((float)num - num6) / 2f / (float)num;
			float num8 = num6 / (float)num;
			val = new FVector4(num7, 0f, num8, 1f);
		}
		else
		{
			float num9 = width / (float)num;
			float num10 = height / num9;
			float num11 = ((float)num2 - num10) / 2f / (float)num2;
			float num12 = num10 / (float)num2;
			val = new FVector4(0f, num11, 1f, num12);
		}
		uiTexture.SetUVRect(val);
	}

	protected override void OnBeforeDestroy()
	{
		PhotographController.Instance.ClearAllSavedFightPhotos();
	}

	private void OnCloseBtnClicked()
	{
		PhotographController.Instance.CloseFightPhotographMode();
	}

	private void OnContinueBtnClicked()
	{
		CloseMe();
	}

	protected override void OnAfterPlayStartSequence()
	{
		UiNavigationModel.Instance?.RepeatMove();
	}

	private void OnBackBtnClicked()
	{
		FightPhotoController.Instance.LeaveInstanceDungeon();
	}

	private void OnLevelSelectBtnClicked()
	{
		FightPhotoActivityData activityData = FightPhotoController.Instance.GetActivityData();
		if (activityData != null)
		{
			FightPhotoLevelData currentLevelData = activityData.GetCurrentLevelData();
			if (currentLevelData != null)
			{
				FightPhotoLevelData nextLevelData = activityData.GetNextLevelData(currentLevelData.LevelId);
				FightPhotoLevelData fightPhotoLevelData = ((nextLevelData != null && nextLevelData.IsUnLock) ? nextLevelData : currentLevelData);
				activityData.SetCurrentLevelId(fightPhotoLevelData.LevelId);
				UiManager.Instance.OpenView(EUiViewName.FightPhotoMainView, activityData);
			}
		}
	}
}
