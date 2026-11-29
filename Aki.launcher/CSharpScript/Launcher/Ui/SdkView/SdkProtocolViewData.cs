using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;

namespace CSharpScript.Launcher.Ui.SdkView;

public class SdkProtocolViewData
{
	public string TitleId = "";

	public string DescTextId = "";

	public Action? EnterCallback;

	public Action? CancelCallback;

	public List<SdkProtocolViewLayoutData> LayoutData = new List<SdkProtocolViewLayoutData>();

	public static SdkProtocolViewData CreateViewData(Action enterCallback, Action cancelCallback)
	{
		bool flag = BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
		List<SdkProtocolViewLayoutData> list = new List<SdkProtocolViewLayoutData>();
		if (flag)
		{
			string teamOfService = PlatformSdkConfig.Instance.GetTermsOfService();
			string privacyPolicy = PlatformSdkConfig.Instance.GetPrivacyPolicy();
			if (!string.IsNullOrEmpty(teamOfService))
			{
				list.Add(SdkProtocolViewLayoutData.CreateLayoutData("UserProtocol", "手柄LT", (SdkProtocolView owner) =>
				{
					OpenWebView(owner, teamOfService);
				}));
			}
			if (!string.IsNullOrEmpty(privacyPolicy))
			{
				list.Add(SdkProtocolViewLayoutData.CreateLayoutData("PrivacyPolicy", "手柄RT", (SdkProtocolView owner) =>
				{
					OpenWebView(owner, privacyPolicy);
				}));
			}
		}
		else
		{
			string teamOfService2 = PlatformSdkConfig.Instance.GetTermsOfService();
			string privacyPolicy2 = PlatformSdkConfig.Instance.GetPrivacyPolicy();
			string childPolicy = PlatformSdkConfig.Instance.GetChildPolicy();
			if (!string.IsNullOrEmpty(teamOfService2))
			{
				list.Add(SdkProtocolViewLayoutData.CreateLayoutData("UserProtocol", "手柄LT", (SdkProtocolView owner) =>
				{
					OpenWebView(owner, teamOfService2);
				}));
			}
			if (!string.IsNullOrEmpty(privacyPolicy2))
			{
				list.Add(SdkProtocolViewLayoutData.CreateLayoutData("PrivacyPolicy", "手柄RT", (SdkProtocolView owner) =>
				{
					OpenWebView(owner, privacyPolicy2);
				}));
			}
			if (!string.IsNullOrEmpty(childPolicy))
			{
				list.Add(SdkProtocolViewLayoutData.CreateLayoutData("ChildProtocol", "手柄右边上键", (SdkProtocolView owner) =>
				{
					OpenWebView(owner, childPolicy);
				}));
			}
		}
		return Create("SdkProtocolTitle", "SdkProtocolDesc", enterCallback, cancelCallback, list);
	}

	private static void OpenWebView(SdkProtocolView owner, string url)
	{
		PlatformSdkManagerNew.Instance.GetPlatformSdk()?.OpenWebView(url);
	}

	public static SdkProtocolViewData Create(string titleId, string descTextId, Action enterCallback, Action cancelCallback, List<SdkProtocolViewLayoutData> layoutData)
	{
		return new SdkProtocolViewData
		{
			TitleId = titleId,
			DescTextId = descTextId,
			EnterCallback = enterCallback,
			CancelCallback = cancelCallback,
			LayoutData = layoutData
		};
	}
}
