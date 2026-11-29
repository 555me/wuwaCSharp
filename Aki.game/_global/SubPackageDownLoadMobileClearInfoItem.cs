using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using UnrealEngine;

public class SubPackageDownLoadMobileClearInfoItem : GridProxyAbstract<ISubPackageDownLoadMobileClearInfoItemData>
{
	private class ESubPackageDownLoadMobileClearInfoItem
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int EmptyItem = 2;

		public const int SpaceText = 3;
	}

	public Action<int?, bool, EToggleState, string?>? OnClickToggleCallBack;

	private int? SceneId;

	private bool IsVideo;

	private string? VoiceCode;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(ISubPackageDownLoadMobileClearInfoItemData data, bool isSelected, int gridIndex)
	{
		SceneId = null;
		IsVideo = false;
		VoiceCode = null;
		if (data.Type == ESubPackageDownLoadPackageType.OptionalPlot)
		{
			RefreshItemByPlot(data.HaveVideoCanClear == true);
		}
		if (data.Type == ESubPackageDownLoadPackageType.OptionalScene)
		{
			RefreshItemByScene(data.SceneId.GetValueOrDefault());
		}
		if (data.Type == ESubPackageDownLoadPackageType.Voice)
		{
			RefreshItemByVoice(data.VoiceLanguageCode ?? "");
		}
	}

	public void RefreshItemByScene(int sceneId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		SceneId = sceneId;
		if (SceneId <= 0)
		{
			GetItem(2).SetUIActive(true);
			((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(true);
		DownLoadSubPackage value = SubPackageConfig.Instance.GetDownLoadSubPackageById(SceneId.GetValueOrDefault()).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Title);
		long subPackageHaveDownLoadSpace = SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(SceneId.GetValueOrDefault());
		GetText(3).SetText(SubPackageDownLoadModel.Instance.ByteConverter(subPackageHaveDownLoadSpace), true);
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
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		IsVideo = true;
		if (!haveVideo)
		{
			GetItem(2).SetUIActive(true);
			((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageClearTips_Plot_Item_Info");
		long canCleanVideoSpace = SubPackageDownLoadModel.Instance.GetCanCleanVideoSpace();
		GetText(3).SetText(SubPackageDownLoadModel.Instance.ByteConverter(canCleanVideoSpace), true);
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
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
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
		LaunchLangDefine val = null;
		foreach (LaunchLangDefine item in allLanguageDefines)
		{
			if (item.AudioCode == audioCode)
			{
				val = item;
				break;
			}
		}
		Nullable val2 = ((val != null) ? ConfigRoleVoiceLanguageByLanguageId.GetConfig(val.LanguageType, true) : ((Nullable)null));
		if (val2.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RoleVoiceLanguage value = val2.Value;
			instance.SetLocalTextNew(text, value.Text);
		}
		else
		{
			GetText(1).SetText(audioCode, true);
		}
		long localSizeByAudioCode = ResourceDiffUpdaterManager.Instance.VoiceModule.GetLocalSizeByAudioCode(audioCode);
		GetText(3).SetText(SubPackageDownLoadModel.Instance.ByteConverter(localSizeByAudioCode), true);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, true, false, false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		OnClickToggleCallBack?.Invoke(SceneId, IsVideo, state, VoiceCode);
	}
}
