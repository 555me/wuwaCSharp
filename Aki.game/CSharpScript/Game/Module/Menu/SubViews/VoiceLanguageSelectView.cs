using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class VoiceLanguageSelectView : LanguageSettingViewBase<VoiceLanguageSelectToggle>
{
	public VoiceLanguageSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("NeedShowRoleLangCustom");
		LguiUtil.Instance.SetLocalTextNew(CoverRoleTxt, "Override_VoiceDIY_CustomTip");
		if (boolConfig.HasValue && boolConfig.Value)
		{
			if (!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
			{
				LguiUtil.Instance.SetLocalTextNew(RoleLangDeleteHintTxt, "Notice_VoiceDIY_LanguageChange");
			}
			else if (CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance != null)
			{
				CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.NeedCoverAllPlayer = false;
			}
		}
		else
		{
			RoleLangDeleteHint.SetUIActive(false);
			((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(false);
		}
	}

	protected override void InitScrollViewData()
	{
		List<int> allLanguageTypeForAudio = LanguageUpdateManager.Instance.GetAllLanguageTypeForAudio();
		allLanguageTypeForAudio.Sort((int a, int b) => a - b);
		ScrollView.RefreshByData(allLanguageTypeForAudio);
		CancelButton.SetFunction(DoCloseBtn);
		ConfirmButton.SetFunction(DoConfirmBtn);
		ConfirmButton.SetLocalText("PowerConfirm");
	}

	protected override VoiceLanguageSelectToggle? CreateToggle(UUIItem uiItem, int index, bool isToggled)
	{
		VoiceLanguageSelectToggle voiceLanguageSelectToggle = new VoiceLanguageSelectToggle();
		voiceLanguageSelectToggle.Initialize(uiItem, index, isToggled);
		return voiceLanguageSelectToggle;
	}

	protected override void OnRefreshView(VoiceLanguageSelectToggle newToggle)
	{
		base.OnRefreshView(newToggle);
		string mainText = MenuDataIns.OptionsNameList[newToggle.GetIndex()];
		newToggle.SetMainText(mainText);
		if (SelectedToggle != null)
		{
			RefreshCoverRoleLangToggleVisible(SelectedToggle);
			RefreshRoleCoverHint(SelectedToggle);
		}
	}

	protected override void OnSelected(VoiceLanguageSelectToggle newToggle, EToggleState newToggleState)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)newToggle.Updater.Status == 2)
		{
			ConfirmButton.SetLocalText("PowerConfirm");
		}
		else
		{
			ConfirmButton.SetLocalText("GoToDownload");
		}
		RefreshCoverRoleLangToggleVisible(newToggle);
		RefreshRoleCoverHint(newToggle);
	}

	private void RefreshCoverRoleLangToggleVisible(VoiceLanguageSelectToggle newToggle)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("NeedShowRoleLangCustom");
		if (!boolConfig.HasValue || !boolConfig.Value)
		{
			((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if (!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if ((LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>()).Count == 0)
		{
			((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(false);
			return;
		}
		bool uIActive = (int)newToggle.Updater.Status == 2;
		if (GameSettingsManager.Instance.GetAudioCodeById(newToggle.GetIndex()) == LanguageSystem.Instance.PackageAudio)
		{
			((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void RefreshRoleCoverHint(VoiceLanguageSelectToggle newToggle)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			RoleLangDeleteHint.SetUIActive(false);
			return;
		}
		if (GameSettingsManager.Instance.GetAudioCodeById(newToggle.GetIndex()) == LanguageSystem.Instance.PackageAudio)
		{
			RoleLangDeleteHint.SetUIActive(false);
			return;
		}
		bool uIActive = (int)newToggle.Updater.Status == 2;
		RoleLangDeleteHint.SetUIActive(uIActive);
	}

	private void DoCloseBtn(int _)
	{
		CloseMe();
	}

	private void DoConfirmBtn(int _)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		if (SelectedToggle == null)
		{
			DoCloseBtn(0);
			return;
		}
		bool flag = !GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading;
		ELanguageDownloadStatus status = SelectedToggle.Updater.Status;
		if ((int)status > 1)
		{
			if ((int)status != 2)
			{
				return;
			}
			bool flag2 = GameSettingsManager.Instance.GetAudioCodeById(SelectedToggle.GetIndex()) != LanguageSystem.Instance.PackageAudio;
			if (flag)
			{
				if (flag2)
				{
					LocalStorage.SetGlobal(ELocalStorageGlobalKey.RoleLangCustomNeedCover, value: true);
				}
			}
			else
			{
				bool flag3 = (int)CoverRoleLangToggle.GetToggleState() == 1;
				if ((CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance != null) & flag2)
				{
					CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.NeedCoverAllPlayer = !flag3;
				}
			}
			IsConfirm = true;
			DoCloseBtn(0);
		}
		else
		{
			LanguageSettingViewBase.BackToPrevLangSettingViewName = EUiViewName.VoiceLanguageSelectView;
			UiManager.Instance.OpenView(EUiViewName.VoiceLanguageDownloadView, new object[2]
			{
				MenuModel.Instance.GetMenuDataByFunctionId(53),
				null
			});
			DoCloseBtn(0);
		}
	}
}
