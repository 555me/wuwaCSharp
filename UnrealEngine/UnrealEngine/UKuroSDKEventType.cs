using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSDK.UKuroSDKEventType")]
public enum UKuroSDKEventType : byte
{
	KuroSDKLogin,
	KuroSDKKick,
	KuroSDKSelectedRole,
	KuroSDKCreateRole,
	KuroSDKUpgradeRole,
	KuroSDKExit,
	KuroSDKLogout,
	KuroSDKOpenLoginWnd,
	KuroPay,
	KuroOpenSdkUrlWnd,
	KuroInitializePostWebView,
	KuroOpenPostWebView,
	KuroOpenPrivacyClauseWnd,
	KuroOpenUserCenter,
	KuroReadProductInfo,
	KuroShowAgreement,
	KuroNotiLanguage,
	KuroDoInit,
	UKuroSDKEventType_MAX
}
