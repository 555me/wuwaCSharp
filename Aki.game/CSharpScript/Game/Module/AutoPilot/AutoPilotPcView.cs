using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotPcView : AutoPilotView
{
	private enum EAutoPilotPcComponents
	{
		PhotoBtn,
		MovieBtn,
		MovieBtnProgress,
		MovieBtnIcon,
		SkipBtn,
		MovieModePhotoBtn,
		RideShareBtn,
		ExitBtn,
		RightDownBtnRoot
	}

	private UUIButtonComponent? MovieModePhotoBtn;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override int GetSkipBtnCompId()
	{
		return 4;
	}

	protected override int GetRideShareBtnCompId()
	{
		return 6;
	}

	protected override int GetExitBtnCompId()
	{
		return 7;
	}

	protected override int GetPhotoBtnCompId()
	{
		return 0;
	}

	protected override int GetMovieBtnCompId()
	{
		return 1;
	}

	protected override int GetMovieBtnProgressCompId()
	{
		return 2;
	}

	protected override void InitUi()
	{
		base.InitUi();
		InitMovieModePhotoBtn();
	}

	protected override void HandleClickSkipBtn()
	{
		AutoPilotController.Instance.SkipToTarget();
	}

	private void InitMovieModePhotoBtn()
	{
		MovieModePhotoBtn = GetButton(5);
		UUIButtonComponent? movieModePhotoBtn = MovieModePhotoBtn;
		if (movieModePhotoBtn != null)
		{
			movieModePhotoBtn.OnClickCallBack.Bind((Action)OnClickPhotoBtn);
		}
	}

	protected override void RefreshUiVisible()
	{
		base.RefreshUiVisible();
		RefreshMovieModePhotoBtnVisible();
	}

	protected override void RefreshUiByIsMovieModeHideUi()
	{
		base.RefreshUiByIsMovieModeHideUi();
		RefreshMovieModePhotoBtnVisible();
	}

	protected override void RefreshUiByIsInMovieMode()
	{
		base.RefreshUiByIsInMovieMode();
		RefreshPhotoBtnVisible();
		RefreshMovieModePhotoBtnVisible();
	}

	private void RefreshMovieModePhotoBtnVisible()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool isInMovieMode = AutoPilotModel.Instance.GetIsInMovieMode();
		UUIButtonComponent? movieModePhotoBtn = MovieModePhotoBtn;
		if (movieModePhotoBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)movieModePhotoBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isInMovieMode && !IsMovieModeHideUi);
			}
		}
	}

	protected override void RefreshPhotoBtnVisible()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool isInMovieMode = AutoPilotModel.Instance.GetIsInMovieMode();
		UUIButtonComponent? photoBtn = PhotoBtn;
		if (photoBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)photoBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!isInMovieMode);
			}
		}
	}
}
