using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

public class SdkLoginView : UiViewBase
{
	private enum EComponent
	{
		CancelButton,
		CreateButton,
		DescText,
		VerticalLayout,
		LoginButton
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TSDKLoginCallback _003C_003E9__5_1;

		public static TOpenViewCallBack _003C_003E9__5_0;

		internal void _003COnClickCreateButton_003Eb__5_0(bool isSuccess, int _)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			PlatformReportCreateNewAccount val = new PlatformReportCreateNewAccount();
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			TSDKLoginCallback val2 = _003C_003E9__5_1;
			if (val2 == null)
			{
				TSDKLoginCallback val3 = (string msg, bool needReLogin, bool needSelectLoginFunction, ILoginResponseData? data) =>
				{
					UiManager.Instance.CloseView(EUiViewName.SdkTipsMiddlePopUpView);
					if (data != null)
					{
						UiManager.Instance.CloseView(EUiViewName.SdkLoginView);
						LoginController.Instance.OnSdkLoginResult(data.code, data.cuid, data.username);
					}
					else if (data == null && msg != "" && msg != PlatformSdkServerMsgExtensions.ToEnumString((PlatformSdkServerMsg)0))
					{
						ScrollingTipsController.Instance.ShowTipsByText(msg);
					}
					else if (data == null)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
						ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					}
				};
				_003C_003E9__5_1 = val3;
				val2 = val3;
			}
			platformSdk.BindAccountThenLogin(val2, "", "");
		}

		internal void _003COnClickCreateButton_003Eb__5_1(string msg, bool needReLogin, bool needSelectLoginFunction, ILoginResponseData? data)
		{
			UiManager.Instance.CloseView(EUiViewName.SdkTipsMiddlePopUpView);
			if (data != null)
			{
				UiManager.Instance.CloseView(EUiViewName.SdkLoginView);
				LoginController.Instance.OnSdkLoginResult(data.code, data.cuid, data.username);
			}
			else if (data == null && msg != "" && msg != PlatformSdkServerMsgExtensions.ToEnumString((PlatformSdkServerMsg)0))
			{
				ScrollingTipsController.Instance.ShowTipsByText(msg);
			}
			else if (data == null)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
				ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
			}
		}
	}

	public SdkLoginView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickCancelButton)),
			(1, new Action(OnClickCreateButton)),
			(4, new Action(OnClickLoginButton))
		};
	}

	protected override void OnAfterShow()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		PlatformReportSelectLogin val = new PlatformReportSelectLogin();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
	}

	private void OnClickCancelButton()
	{
		LoginModel.Instance.SetSdkLoginState(LoginDefine.ESdkLoginState.Logout);
		CloseMe();
	}

	private void OnClickCreateButton()
	{
		SdkPopUpViewData sdkPopUpViewData = new SdkPopUpViewData();
		sdkPopUpViewData.ViewType = ESdkPopUpViewType.Creating;
		sdkPopUpViewData.NeedMask = true;
		sdkPopUpViewData.Text = ConfigMultiTextLang.GetLocalTextNew("CreatingAccount", (string)null);
		UiManager.Instance.OpenView(EUiViewName.SdkTipsMiddlePopUpView, sdkPopUpViewData, (bool isSuccess, int _) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			PlatformReportCreateNewAccount val = new PlatformReportCreateNewAccount();
			PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			TSDKLoginCallback val2 = _003C_003Ec._003C_003E9__5_1;
			if (val2 == null)
			{
				TSDKLoginCallback val3 = (string msg, bool needReLogin, bool needSelectLoginFunction, ILoginResponseData? data) =>
				{
					UiManager.Instance.CloseView(EUiViewName.SdkTipsMiddlePopUpView);
					if (data != null)
					{
						UiManager.Instance.CloseView(EUiViewName.SdkLoginView);
						LoginController.Instance.OnSdkLoginResult(data.code, data.cuid, data.username);
					}
					else if (data == null && msg != "" && msg != PlatformSdkServerMsgExtensions.ToEnumString((PlatformSdkServerMsg)0))
					{
						ScrollingTipsController.Instance.ShowTipsByText(msg);
					}
					else if (data == null)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SdkServerNetworkError);
						ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					}
				};
				_003C_003Ec._003C_003E9__5_1 = val3;
				val2 = val3;
			}
			platformSdk.BindAccountThenLogin(val2, "", "");
		});
	}

	private void OnClickLoginButton()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		PlatformReportClickOldAccount val = new PlatformReportClickOldAccount();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty((PlatformSdkReportBaseData)(object)val);
		SdkMailViewData sdkMailViewData = new SdkMailViewData();
		string privacyPolicy = PlatformSdkConfig.Instance.GetPrivacyPolicy();
		string termsOfService = PlatformSdkConfig.Instance.GetTermsOfService();
		string childPolicy = PlatformSdkConfig.Instance.GetChildPolicy();
		if (termsOfService != null && termsOfService != "")
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("MenuConfig_114_Name", (string)null);
			SdkProtocolData item = SdkProtocolData.Create(termsOfService, localTextNew);
			sdkMailViewData.ProtocolData.Add(item);
		}
		if (privacyPolicy != null && privacyPolicy != "")
		{
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("MenuConfig_115_Name", (string)null);
			SdkProtocolData item2 = SdkProtocolData.Create(privacyPolicy, localTextNew2);
			sdkMailViewData.ProtocolData.Add(item2);
		}
		if (childPolicy != null && childPolicy != "")
		{
			string localTextNew3 = ConfigMultiTextLang.GetLocalTextNew("MenuConfig_116_Name", (string)null);
			SdkProtocolData item3 = SdkProtocolData.Create(childPolicy, localTextNew3);
			sdkMailViewData.ProtocolData.Add(item3);
		}
		UiManager.Instance.OpenView(EUiViewName.SdkMailView, sdkMailViewData);
	}
}
