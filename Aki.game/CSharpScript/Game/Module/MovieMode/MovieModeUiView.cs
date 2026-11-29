using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MovieMode;

public class MovieModeUiView : UiPanelBase
{
	private enum EComponents
	{
		BtnMask,
		BtnExit,
		BtnPhoto,
		SpriteBtnPhotoIcon,
		RightDownBtnRoot
	}

	private UUIButtonComponent? ExitBtn;

	private UUIButtonComponent? PhotoBtn;

	private UUIButtonComponent? MaskBtn;

	private int TickHandle = -1;

	private float DelayShowUiDuration;

	private bool IsCanShowUi;

	private bool IsMovieModeHideUi;

	private TimerHandle? TimerHandle;

	private bool IsAnyKeyPressed;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AddEvents();
		InitParameter();
		InitMaskBtn();
		InitExitBtn();
		InitRightDownButtons();
		ApplyMovieAspectOffset();
		AddTick();
		RefreshUiVisible();
	}

	private void InitParameter()
	{
		DelayShowUiDuration = ((OpenParam as IEnterMovieModeParams)?.DelayDuration).GetValueOrDefault();
		DelayShowUiDuration *= 1000f;
		IsCanShowUi = DelayShowUiDuration == 0f;
	}

	private void InitMaskBtn()
	{
		MaskBtn = GetButton(0);
		UUIButtonComponent? maskBtn = MaskBtn;
		if (maskBtn != null)
		{
			maskBtn.OnClickCallBack.Bind((Action)OnClickMaskBtn);
		}
	}

	private void OnClickMaskBtn()
	{
		MovieModeController.Instance.ResetMovieModeHideUi(isHide: false);
	}

	private void OnMovieModeHideUiChange(bool isHide)
	{
		HandleMovieModeHideUiChange(isHide);
	}

	private void HandleMovieModeHideUiChange(bool isHide)
	{
		if (IsMovieModeHideUi != isHide)
		{
			IsMovieModeHideUi = isHide;
			RefreshUiVisible();
		}
	}

	private void InitExitBtn()
	{
		ExitBtn = GetButton(1);
		UUIButtonComponent? exitBtn = ExitBtn;
		if (exitBtn != null)
		{
			exitBtn.OnClickCallBack.Bind((Action)OnClickExitBtn);
		}
	}

	private void OnClickExitBtn()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ExitMovieModeParams param = new ExitMovieModeParams
		{
			BlendTime = (ConfigCommonParamById.GetIntConfig("ExitMovieModeTimeThreshold") ?? 1)
		};
		MovieModeController.Instance.ExitMovieMode(param);
	}

	private void InitRightDownButtons()
	{
		InitPhotoBtn();
	}

	private void InitPhotoBtn()
	{
		PhotoBtn = GetButton(2);
		UUIButtonComponent? photoBtn = PhotoBtn;
		if (photoBtn != null)
		{
			photoBtn.OnClickCallBack.Bind((Action)OnClickPhotoBtn);
		}
	}

	private void OnClickPhotoBtn()
	{
		PhotographController.Instance.ScreenShot(new PhotoSaveViewParam
		{
			ScreenShot = true,
			PrepareFullScreenShot = false,
			IsHiddenBattleView = true,
			HandBookPhotoData = null,
			GachaData = null,
			FragmentMemory = null,
			RoleSkinData = null,
			ShareId = 1
		});
	}

	public void OnTick(float deltaTime)
	{
		OnTickCanShowUi(deltaTime);
	}

	private void OnTickCanShowUi(float deltaTime)
	{
		if (!IsCanShowUi)
		{
			DelayShowUiDuration -= deltaTime;
			if (DelayShowUiDuration <= 0f)
			{
				IsCanShowUi = true;
				MovieModeController.Instance.ResetMovieModeHideUi(isHide: false);
			}
		}
	}

	private void AddTick()
	{
		TickHandle = MovieModeController.Instance.AddTick(OnTick);
	}

	private void RemoveTick()
	{
		MovieModeController.Instance.RemoveTick(TickHandle);
		TickHandle = -1;
	}

	private void ApplyMovieAspectOffset()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		IMovieModeAspectOffset aspectOffset = MovieModeController.Instance.GetAspectOffset();
		if (aspectOffset == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)88, "MovieModeUiView:MovieModeController.GetAspectOffset is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FVector2D anchorOffset = ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().GetAnchorOffset();
		FVector2D anchorOffset2 = GetItem(4).GetAnchorOffset();
		if (aspectOffset.IsWidthBlend)
		{
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetAnchorOffsetX(anchorOffset.X - aspectOffset.Offset);
			}
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetAnchorOffsetX(anchorOffset2.X - aspectOffset.Offset);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(1);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetAnchorOffsetY(anchorOffset.Y - aspectOffset.Offset);
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetAnchorOffsetY(anchorOffset2.Y + aspectOffset.Offset);
			}
		}
	}

	private void RefreshUiVisible()
	{
		RefreshExitBtnVisible();
		RefreshPhotoBtnVisible();
		RefreshMaskBtnVisible();
	}

	private void RefreshExitBtnVisible()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool valueOrDefault = (OpenParam as IEnterMovieModeParams)?.IsEnableEsc == true;
		UUIButtonComponent? exitBtn = ExitBtn;
		if (exitBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)exitBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive((!IsMovieModeHideUi & valueOrDefault) && IsCanShowUi);
			}
		}
	}

	private void RefreshPhotoBtnVisible()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool valueOrDefault = (OpenParam as IEnterMovieModeParams)?.IsEnablePhoto == true;
		UUIButtonComponent? photoBtn = PhotoBtn;
		if (photoBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)photoBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive((!IsMovieModeHideUi & valueOrDefault) && IsCanShowUi);
			}
		}
	}

	private void RefreshMaskBtnVisible()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? maskBtn = MaskBtn;
		if (maskBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)maskBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(IsMovieModeHideUi);
			}
		}
	}

	private void TryActivateTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			MovieModeController.Instance.ResetMovieModeHideUi(isHide: true);
			DeactivateTimer();
		}), (float)MovieModeModel.Instance.MovieModeHideUiTimeThreshold, (Stat)null, (string)null, true, 1f);
	}

	private void DeactivateTimer()
	{
		if (TimerHandle != null && TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		EventSystem.Instance.Add(EEventName.MovieModeHideUiChange, (Delegate)new Action<bool>(OnMovieModeHideUiChange));
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		if (bPress)
		{
			DeactivateTimer();
			IsAnyKeyPressed = true;
			MovieModeController.Instance.ResetMovieModeHideUi(isHide: false);
		}
		else if (IsAnyKeyPressed)
		{
			ActivateTimer();
			IsAnyKeyPressed = false;
		}
	}

	public void ActivateTimer()
	{
		DeactivateTimer();
		TryActivateTimer();
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		EventSystem.Instance.Remove(EEventName.MovieModeHideUiChange, (Delegate)new Action<bool>(OnMovieModeHideUiChange));
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTick();
		RemoveEvents();
		DeactivateTimer();
	}
}
