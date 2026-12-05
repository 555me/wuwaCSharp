using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class VoiceLanguageDownloadView : LanguageSettingViewBase<VoiceLanguageToggle>
{
	private bool IsDestroyed;

	public VoiceLanguageDownloadView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
	}

	protected override void OnStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		((ULGUIBehaviour)CoverRoleLangToggle).RootUIComp.Get().SetUIActive(false);
		ResourceManagerController.Instance.ChangeHttpTickFrequency();
		CancelButton.SetFunction((int _) =>
		{
			DoCloseBtn();
		});
		ConfirmButton.SetFunction(DoConfirmBtn);
		if (CloudGameManager.Instance.IsCloudGame)
		{
			ConfirmButton.SetUiActive(visibility: false);
		}
		ChildPopView?.PopItem?.OverrideBackBtnCallBack(DoCloseBtn);
		RoleLangDeleteHint.SetUIActive(false);
		string textStringId = ((!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading) ? "VoiceDIY_DeleteResource_Login" : "DeleteResource_VoiceDIY_Tip");
		LguiUtil.Instance.SetLocalTextNew(RoleLangDeleteHintTxt, textStringId);
	}

	protected override void OnBeforeDestroy()
	{
		IsDestroyed = true;
		ResourceManagerController.Instance.RestoreHttpTickFrequency();
	}

	protected override VoiceLanguageToggle? CreateToggle(UUIItem uiItem, int index, bool isToggled)
	{
		VoiceLanguageToggle voiceLanguageToggle = new VoiceLanguageToggle();
		voiceLanguageToggle.Initialize(uiItem, index, isToggled);
		return voiceLanguageToggle;
	}

	protected override void OnRefreshView(VoiceLanguageToggle newToggle)
	{
		base.OnRefreshView(newToggle);
		string mainText = MenuDataIns.OptionsNameList[newToggle.GetIndex()];
		newToggle.SetMainText(mainText);
		newToggle.SetDownloadStatusCallback(OnDownloadStatusCallback);
	}

	protected override void InitScrollViewData()
	{
		List<int> allLanguageTypeForAudio = LanguageUpdateManager.Instance.GetAllLanguageTypeForAudio();
		allLanguageTypeForAudio.Sort((int a, int b) => a - b);
		ScrollView.RefreshByData(allLanguageTypeForAudio);
	}

	protected override void OnAfterShow()
	{
		if (SelectedToggle != null)
		{
			ChangeButtonByToggleState(SelectedToggle);
		}
	}

	private void ChangeButtonByToggleState(VoiceLanguageToggle toggle)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		LanguageUpdater updater = toggle.GetUpdater();
		if (updater != null)
		{
			int targetConfig = MenuController.Instance.GetTargetConfig(EFunction.VOICELANGUAGE);
			bool flag = (int)updater.Status == 2 && toggle.GetIndex() == targetConfig;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("toggleIndex", toggle.GetIndex());
			buffer[1] = ("targetIndex", targetConfig);
			buffer[2] = ("updaterStatus", updater.Status);
			buffer[3] = ("isDownloading", updater.IsDownloading);
			buffer[4] = ("isInUse", flag);
			instance.Info((ELogModule)247, (ELogAuthor)96, "[语音下载] ChangeButtonByToggleState", (ReadOnlySpan<(string, object)>)buffer);
			if (updater.IsDownloading)
			{
				ConfirmButton.SetLocalText("PauseDownload");
			}
			else if ((int)updater.Status != 2)
			{
				ConfirmButton.SetLocalText("DownloadLanguage");
			}
			if ((int)updater.Status == 2)
			{
				ConfirmButton.SetLocalText("DeleteLanguage");
			}
			if (flag)
			{
				ConfirmButton.SetFunction(DoDisBtn);
			}
			else
			{
				ConfirmButton.SetFunction(DoConfirmBtn);
			}
		}
	}

	protected override void OnSelected(VoiceLanguageToggle newToggle, EToggleState newToggleState)
	{
		RefreshRoleHint(newToggle);
		RefreshUiBySelect(newToggle);
	}

	private void OnDownloadStatusCallback()
	{
		RefreshUiBySelect(SelectedToggle);
	}

	protected void RefreshRoleHint(VoiceLanguageToggle selectedToggle)
	{
		if (!CheckRoleLangCustom())
		{
			RoleLangDeleteHint.SetUIActive(false);
			return;
		}
		int index = selectedToggle.GetIndex();
		int languageTypeByAudioCode = LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
		if (index == languageTypeByAudioCode)
		{
			RoleLangDeleteHint.SetUIActive(false);
		}
		else if (GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			Dictionary<int, int>? obj = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
			bool uIActive = false;
			foreach (int value in obj.Values)
			{
				if (value == index)
				{
					uIActive = true;
					break;
				}
			}
			RoleLangDeleteHint.SetUIActive(uIActive);
		}
		else
		{
			RoleLangDeleteHint.SetUIActive(true);
		}
	}

	protected void RefreshUiBySelect(VoiceLanguageToggle selectedToggle)
	{
		if (!IsDestroyed)
		{
			ChangeButtonByToggleState(selectedToggle);
			selectedToggle.RefreshUi();
		}
	}

	protected bool CheckRoleLangCustom()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (CloudGameManager.Instance.IsCloudGame)
		{
			return false;
		}
		VoiceLanguageToggle? selectedToggle = SelectedToggle;
		if (((selectedToggle != null) ? ((int)selectedToggle.Updater.Status) : 0) != 2)
		{
			return false;
		}
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("NeedShowRoleLangCustom");
		if (!boolConfig.HasValue || !boolConfig.Value)
		{
			return false;
		}
		if (!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			return true;
		}
		return (LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>()).Count > 0;
	}

	private void DoCloseBtn()
	{
		EUiViewName? backToPrevLangSettingViewName = LanguageSettingViewBase.BackToPrevLangSettingViewName;
		if (backToPrevLangSettingViewName.HasValue)
		{
			CloseMe((bool success) =>
			{
				if (success)
				{
					UiManager.Instance.OpenView(backToPrevLangSettingViewName.Value, new object[2]
					{
						MenuModel.Instance.GetMenuDataByFunctionId(52),
						null
					});
					LanguageSettingViewBase.BackToPrevLangSettingViewName = null;
				}
			});
		}
		else
		{
			CloseMe();
		}
	}

	private void DoDisBtn(int _)
	{
		ScrollingTipsController.Instance.ShowTipsById("InUseCanNotDelete");
	}

	private void DoConfirmBtn(int _)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		ConfirmBoxDataNew confirmBoxDataNew = null;
		if (SelectedToggle == null)
		{
			return;
		}
		ELanguageDownloadStatus status = SelectedToggle.Updater.Status;
		bool isInLogin;
		if ((int)status > 1)
		{
			if ((int)status == 2)
			{
				confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VoiceDelete);
				bool flag = RoleLangDeleteHint.IsUIActiveSelf();
				if (CheckRoleLangCustom() & flag)
				{
					string key = ((!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading) ? "VoiceDIY_DeleteResourceResetDefault_Login" : "VoiceDIY_DeleteResourceResetDefaultTip");
					confirmBoxDataNew.Tip = PublicUtil.Instance.GetConfigTextByKey(key);
					confirmBoxDataNew.SetTipsBgRed = true;
				}
				Action value = () =>
				{
					SelectedToggle.Updater.Delete((UObject)(object)GlobalData.World);
					RefreshUiBySelect(SelectedToggle);
					CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel.Instance.CheckAndApplyPlayerVoiceAll();
					RefreshRoleHint(SelectedToggle);
				};
				confirmBoxDataNew.SetTextArgs(SelectedToggle.GetMainText());
				confirmBoxDataNew.FunctionMap[2] = value;
			}
		}
		else if (SelectedToggle.Updater.IsDownloading)
		{
			SelectedToggle.Updater.Pause();
			RefreshUiBySelect(SelectedToggle);
		}
		else
		{
			isInLogin = !GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading;
			bool flag2 = UKuroLauncherLibrary.GetNetworkConnectionType() == 3;
			EConfirmBoxConfigId eConfirmBoxConfigId = EConfirmBoxConfigId.VoiceDownload;
			if (isInLogin)
			{
				eConfirmBoxConfigId = (flag2 ? EConfirmBoxConfigId.VoiceDownloadLoginConfirmCell : EConfirmBoxConfigId.VoiceDownloadLoginConfirm);
			}
			else
			{
				eConfirmBoxConfigId = (flag2 ? EConfirmBoxConfigId.VoiceDownloadCell : EConfirmBoxConfigId.VoiceDownload);
			}
			confirmBoxDataNew = new ConfirmBoxDataNew(eConfirmBoxConfigId);
			string text = LauncherTextLib.SpaceSizeFormat(SelectedToggle.Updater.TotalDiskSize - SelectedToggle.Updater.LocalDiskSize);
			confirmBoxDataNew.SetTextArgs(SelectedToggle.GetMainText(), text);
			confirmBoxDataNew.FunctionMap[2] = ConfirmCallback;
		}
		if (confirmBoxDataNew != null)
		{
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		void ConfirmCallback()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			if (isInLogin)
			{
				int index = SelectedToggle.GetIndex();
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.VoiceLanguage, index);
				GameSettingsManager.Instance.OverrideLoginCacheValue(EFunction.VOICELANGUAGE, index);
				if (UiManager.Instance.GetViewByName(EUiViewName.LoginView) is LoginOfficialView)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("languageCode", SelectedToggle.Updater.LanguageCode);
					buffer[1] = ("index", index);
					instance.Info((ELogModule)247, (ELogAuthor)96, "登录界面态下载语音确认", (ReadOnlySpan<(string, object)>)buffer);
					ReConnectController.Instance.Logout(ELogoutReason.LoginViewQuit);
				}
				else
				{
					Log.Instance.Error((ELogModule)247, (ELogAuthor)96, "登录界面态下载语音确认时未找到 LoginView 实例，已写入设置但未触发 LogOut", new ReadOnlySpan<(string, object)>(("languageCode", (object)SelectedToggle.Updater.LanguageCode)));
				}
			}
			else
			{
				UniTaskExtensions.Forget(UniTaskExtension.Then(SelectedToggle.Updater.Update((IResourceUpdateView)(object)SelectedToggle, (UObject)(object)GlobalData.World), (Action)(() =>
				{
					Log.Instance.Info((ELogModule)5, (ELogAuthor)31, "Language " + SelectedToggle.Updater.LanguageCode + " download success", default(ReadOnlySpan<(string, object)>));
					RefreshUiBySelect(SelectedToggle);
				}), (Action)(() =>
				{
					Log.Instance.Info((ELogModule)5, (ELogAuthor)31, "Language " + SelectedToggle.Updater.LanguageCode + " download fail", default(ReadOnlySpan<(string, object)>));
					RefreshUiBySelect(SelectedToggle);
				})));
				RefreshUiBySelect(SelectedToggle);
			}
		}
	}
}
