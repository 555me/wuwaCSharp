using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Ui;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Launcher.Action;

public class SubPackageDownLoadMobileClearInfoItem : LaunchComponentsAction, IHotFixLayoutItem
{
	private class ESubPackageDownLoadMobileClearInfoItem
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int EmptyItem = 2;

		public const int SpaceText = 3;

		public const int EmptyText = 4;

		public const int SelectItem = 5;
	}

	public Action<int?, bool, EToggleState, string?>? OnClickToggleCallBack;

	private int? SceneId;

	private bool IsVideo;

	private string? VoiceCode;

	private bool IsClicked;

	public void SetRootActor(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnClickToggle);
		HotFixManager.SetLocalText(GetText(4), "HotFixSubPackageHaveNoQuestSpaceClear");
		GetItem(5).SetUIActive(false);
	}

	public void Refresh(IHotFixLayoutData data)
	{
		ISubPackageDownLoadMobileClearInfoItemData subPackageDownLoadMobileClearInfoItemData = (ISubPackageDownLoadMobileClearInfoItemData)data;
		SceneId = null;
		IsVideo = false;
		VoiceCode = null;
		if (subPackageDownLoadMobileClearInfoItemData.Type == ESubPackageDownLoadPackageType.OptionalPlot)
		{
			RefreshItemByPlot(subPackageDownLoadMobileClearInfoItemData.HaveVideoCanClear == true);
		}
		if (subPackageDownLoadMobileClearInfoItemData.Type == ESubPackageDownLoadPackageType.OptionalScene)
		{
			RefreshItemByScene(subPackageDownLoadMobileClearInfoItemData.SceneId.GetValueOrDefault());
		}
		if (subPackageDownLoadMobileClearInfoItemData.Type == ESubPackageDownLoadPackageType.Voice)
		{
			RefreshItemByVoice(subPackageDownLoadMobileClearInfoItemData.VoiceLanguageCode ?? "");
		}
	}

	public void RefreshItemByScene(int sceneId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		SceneId = sceneId;
		if (SceneId <= 0)
		{
			GetItem(2).SetUIActive(true);
			((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(true);
		DownLoadSubPackageRow byId = PackSelectionTables.DownLoadSubPackageTableInstance.GetById(sceneId);
		HotFixManager.SetLocalText(GetText(1), byId.Title);
		long subPackageSpace = HotFixManager.GetSubPackageSpace(sceneId);
		GetText(3).SetText(HotFixManager.ByteConverter(subPackageSpace), true);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, true, false, false);
		}
	}

	public void RefreshItemByPlot(bool haveVideo)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		IsVideo = true;
		if (!haveVideo)
		{
			GetItem(2).SetUIActive(true);
			((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(true);
		HotFixManager.SetLocalText(GetText(1), "HotFixSubPackageClearTips_Plot_Item_Info");
		long canCleanVideoSpace = HotFixManager.GetCanCleanVideoSpace();
		GetText(3).SetText(HotFixManager.ByteConverter(canCleanVideoSpace), true);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, true, false, false);
		}
	}

	public void RefreshItemByVoice(string audioCode)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		VoiceCode = audioCode;
		if (string.IsNullOrEmpty(audioCode))
		{
			GetItem(2).SetUIActive(true);
			((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(true);
		IReadOnlyList<LaunchLangDefine> allLanguageDefines = LauncherLanguageLib.Instance.GetAllLanguageDefines();
		LaunchLangDefine launchLangDefine = null;
		foreach (LaunchLangDefine item in allLanguageDefines)
		{
			if (item.AudioCode == audioCode)
			{
				launchLangDefine = item;
				break;
			}
		}
		RoleVoiceLanguageTableRow roleVoiceLanguageTableRow = ((launchLangDefine != null) ? PackSelectionTables.RoleVoiceLanguageTableInstance.GetById(launchLangDefine.LanguageType) : null);
		if (roleVoiceLanguageTableRow != null)
		{
			HotFixManager.SetLocalText(GetText(1), roleVoiceLanguageTableRow.Text);
		}
		else
		{
			GetText(1).SetText(audioCode, true);
		}
		long localSizeByAudioCode = ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(audioCode);
		GetText(3).SetText(HotFixManager.ByteConverter(localSizeByAudioCode), true);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, true, false, false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		OnClickToggleCallBack?.Invoke(SceneId, IsVideo, state, VoiceCode);
		IsClicked = (int)state == 1;
	}

	public void SelectItem()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("SceneId", SceneId);
		buffer[1] = ("IsVideo", IsVideo);
		instance.Info("SubPackageDownLoadMobileClearInfoItem SelectItem", buffer);
		GetItem(5).SetUIActive(true);
	}

	public void UnSelectItem()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("SceneId", SceneId);
		buffer[1] = ("IsVideo", IsVideo);
		instance.Info("SubPackageDownLoadMobileClearInfoItem UnSelectItem", buffer);
		GetItem(5).SetUIActive(false);
	}

	public void ClickItemOnGamePad()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		EToggleState val = (EToggleState)(!IsClicked);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
		OnClickToggleCallBack?.Invoke(SceneId, IsVideo, val, VoiceCode);
		IsClicked = (int)val == 1;
	}
}
