using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class ToolWindowView : UiViewBase
{
	private ToolWindowButtonItem? ButtonLogUpload;

	private ToolWindowButtonItem? ButtonFixPatch;

	private ToolWindowButtonItem? ButtonNetworkDetection;

	private ToolWindowButtonItem? ButtonVulkan;

	public ToolWindowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		GetText(0).ShowTextNew("PrefabTextItem_HotfixTool_Text");
		ButtonFixPatch = new ToolWindowButtonItem(GetItem(1));
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_HotfixTool_clear_Text", (string)null);
		ButtonFixPatch.SetText(localTextNew);
		ButtonFixPatch.BindCallback(FixPatch);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_Tool_Clean");
		ButtonFixPatch.RefreshIcon(resourcePath, (bool result) =>
		{
			ButtonFixPatch.SetIconVisible(bVisible: true);
		});
		ButtonLogUpload = new ToolWindowButtonItem(GetItem(2));
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_HotfixTool_upload_Text", (string)null);
		ButtonLogUpload.SetText(localTextNew2);
		ButtonLogUpload.BindCallback(OpenLogUpload);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_Tool_Upload");
		ButtonLogUpload.RefreshIcon(resourcePath2, (bool result) =>
		{
			ButtonLogUpload.SetIconVisible(bVisible: true);
		});
		ButtonNetworkDetection = new ToolWindowButtonItem(GetItem(3));
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("NetworkDetection_Title");
		ButtonNetworkDetection.SetText(multiTextByKey);
		ButtonNetworkDetection.BindCallback(NetworkDetection);
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_IconNet");
		ButtonNetworkDetection.RefreshIcon(resourcePath3, (bool result) =>
		{
			ButtonNetworkDetection.SetIconVisible(bVisible: true);
		});
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId(20360);
		bool item = GameSettingsManager.Instance.CheckConfigValidByCheckList(menuConfigByFunctionId.Value).Item1;
		GetItem(4).SetUIActive(item);
		if (item)
		{
			ButtonVulkan = new ToolWindowButtonItem(GetItem(4));
			string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey("ToolsImageSet_Text");
			ButtonVulkan.SetText(multiTextByKey2);
			ButtonVulkan.BindCallback(OnClickVulkan);
			string resourcePath4 = UiResourceConfig.Instance.GetResourcePath("SP_IconVulkan");
			ButtonVulkan.RefreshIcon(resourcePath4, (bool result) =>
			{
				ButtonVulkan.SetIconVisible(bVisible: true);
			});
		}
	}

	private void OpenLogUpload()
	{
		LogUploadOpenParam param = new LogUploadOpenParam
		{
			OpenSourceType = EKuroSdkOpenCustomerServerType.Login,
			AutoStartUpload = false
		};
		UiManager.Instance.OpenView(EUiViewName.LogUploadView, param);
	}

	private void FixPatch()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ClearHotPatchConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, ConfirmCallback);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void ConfirmCallback()
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.PatchCleanProcessing);
			confirmBoxDataNew2.SetAfterShowFunction(() =>
			{
				HotPatch.Instance.ClearPatch();
			});
			confirmBoxDataNew2.SetCloseFunction(() =>
			{
				HotPatch.Instance.ClearPatch();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
	}

	private void NetworkDetection()
	{
		UiManager.Instance.OpenView(EUiViewName.NetworkDetectionView);
	}

	private void OnClickVulkan()
	{
		UiManager.Instance.OpenView(EUiViewName.VulkanSetView);
	}
}
