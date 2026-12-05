using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class GuessJokerSettleViewBase : UiViewBase, IUiViewCameraBehavior
{
	protected string? CameraName;

	private GuessJokerDialogLogic? DialogLogic;

	protected GuessJokerSettleViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickRematchButton)),
			(5, new Action(OnClickConfirmButton))
		};
	}

	protected override void OnStart()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = true;
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		bool firstPass = SpringManorModel.Instance.ActivityData.GetGuessJokerGameData(levelId).FirstPass;
		if (!GuessJokerGamePlayModel.Instance.IsFinish & firstPass)
		{
			uIActive = false;
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		if (DialogLogic == null)
		{
			DialogLogic = new GuessJokerDialogLogic();
		}
		DialogLogic.InitData(new GuessJokerDialogData
		{
			GetDialogItem = (EGuessJokerPlayerType playerType) => GetItem(6),
			GetDialogText = (EGuessJokerPlayerType playerType) => GetText(8)
		});
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, "GuessJoker_WinText", new _003C_003Ez__ReadOnlySingleElementList<object>(GetWinnerName()));
		SetTextureByPath(GetEmojiTexturePath(), GetTexture(2));
		GetText(3).ShowTextNew(GetDescText());
		string playerNameByType = GuessJokerGamePlayModel.Instance.GetPlayerNameByType(EGuessJokerPlayerType.Ai);
		GetText(7).SetText(playerNameByType, true);
	}

	protected override void OnAfterShow()
	{
		GuessJokerGamePlayModel.Instance?.SetActiveDialogLogic(DialogLogic);
		GuessJokerGamePlayModel.Instance?.SetNpcPokerState(GetNpcPokerState());
	}

	protected override void OnBeforeHide()
	{
		GuessJokerGamePlayModel.Instance?.SetActiveDialogLogic(null);
		DialogLogic?.Clear();
		ResumeTimeDilation();
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("GuessJokerSettleViewBase");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("GuessJokerSettleViewBase");
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int roleId = GuessJokerGamePlayModel.Instance.GetRoleId();
		Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(roleId);
		if (jokerAiConfigByRoleId.HasValue)
		{
			GuessJokerAiConfig value = jokerAiConfigByRoleId.Value;
			string cameraNameByCameraId = GuessJokerUtils.GetCameraNameByCameraId(value.SettleCameraId);
			if (cameraNameByCameraId != null)
			{
				CameraName = cameraNameByCameraId;
				UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)cameraNameByCameraId, viewId, operationType);
			}
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (CameraName != null)
		{
			UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)CameraName, nextViewName, closeViewId, operationType);
			CameraName = null;
		}
	}

	private void OnClickRematchButton()
	{
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		GuessJokerController.Instance.RequestJokerGuessRematch(levelId, () =>
		{
			CloseMe();
		});
	}

	private void OnClickConfirmButton()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		GuessJokerGamePlayModel.Instance.ExitGame();
		bool flag = false;
		bool firstPass = SpringManorModel.Instance.ActivityData.GetGuessJokerGameData(levelId).FirstPass;
		if (!GuessJokerGamePlayModel.Instance.IsFinish & firstPass)
		{
			flag = true;
		}
		if (flag && levelId == 1010)
		{
			GuessJokerGamePlayModel.Instance.HideAllGuessJokerNpc();
			CloseMe();
		}
		else
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(GuessJokerGamePlayModel.Instance.OpenSelectRoleView(), (Action)(() =>
			{
				CloseMe();
			})));
		}
	}

	protected abstract string GetWinnerName();

	protected abstract EPokerStateType GetNpcPokerState();

	protected abstract string GetEmojiTexturePath();

	protected abstract EUiViewName GetViewName();

	protected abstract string GetDescText();
}
