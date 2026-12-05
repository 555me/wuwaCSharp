#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.KuroSDKManager")]
[UnrealStructLayout(616, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 616)]
public class UKuroSDKManager : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __WriteExternalAchievements_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UpdateChannelEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ShowVirtualKeyboard_FunctionParams
	{
		[FieldOffset(0)]
		public bool state;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __Share_FunctionParams
	{
		[FieldOffset(0)]
		public byte imageData;

		[FieldOffset(16)]
		public FString sKuroSDKEventParameter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetWindowsMode_FunctionParams
	{
		[FieldOffset(0)]
		public bool mode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIfGlobalSdk_FunctionParams
	{
		[FieldOffset(0)]
		public bool ifGlobal;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetGamePadMode_FunctionParams
	{
		[FieldOffset(0)]
		public bool mode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetFont_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCursor_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RequestReviewApp_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __QueryProductInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __OpenWebView_FunctionParams
	{
		[FieldOffset(0)]
		public FString title;

		[FieldOffset(16)]
		public FString url;

		[FieldOffset(32)]
		public bool isLandscape;

		[FieldOffset(33)]
		public bool transparent;

		[FieldOffset(34)]
		public bool webAccelerated;

		[FieldOffset(40)]
		public FString identifier;

		[FieldOffset(56)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenDefaultWebView_FunctionParams
	{
		[FieldOffset(0)]
		public FString url;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenCustomerService_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LogMarketingEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __KuroSDKEvent_FunctionParams
	{
		[FieldOffset(0)]
		public UKuroSDKEventType iKuroSDKEvent;

		[FieldOffset(8)]
		public FString sKuroSDKEventParameter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsUserCenterEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsLogin_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsCustomerServiceEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSdkParams_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSdkLoginInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetSdkIsShowQuitTips_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetSdkIsQRScan_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetSdkInitState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetProjectId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetPostWebViewInitState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPackageId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetIsAgreeProtocol_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDeepLinkStr_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetCurrentLoginInfo_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetChannelName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetChannelId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __GetBasicInfo_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAppChannelId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAgreementUrl_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAdsValue_FunctionParams
	{
		[FieldOffset(0)]
		public FString income;

		[FieldOffset(16)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Get_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __FreePlugin_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __DoInitSdkProcedure_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CloseWebView_FunctionParams
	{
		[FieldOffset(0)]
		public FString identifier;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CheckPhotoPermission_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CallPluginAsync_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;

		[FieldOffset(16)]
		public byte callback;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __CallPlugin_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;

		[FieldOffset(16)]
		public FString __Result;
	}

	public new const string __ObjectPath = "/Script/KuroSDK.KuroSDKManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_InitDelegate;

	private FSDKSdkInitDelegate? _InitDelegate;

	internal static int __PropertyOffset_LoginSuccessDelegate;

	private FSDKLoginSuccessType? _LoginSuccessDelegate;

	internal static int __PropertyOffset_LoginDelegate;

	private FSDKLoginDelegate? _LoginDelegate;

	internal static int __PropertyOffset_KickDelegate;

	private FSDKKickDelegate? _KickDelegate;

	internal static int __PropertyOffset_LogoutDelegate;

	private FSDKLogoutDelegate? _LogoutDelegate;

	internal static int __PropertyOffset_ExitDelegate;

	private FSDKExitDelegate? _ExitDelegate;

	internal static int __PropertyOffset_HasExitDelegate;

	private FSDKHasExitDelegate? _HasExitDelegate;

	internal static int __PropertyOffset_PaymentDelegate;

	private FSDKPaymentDelegate? _PaymentDelegate;

	internal static int __PropertyOffset_PostRedPointDelegate;

	private FSDKPostRedPointDelegate? _PostRedPointDelegate;

	internal static int __PropertyOffset_PostProductDelegate;

	private FSDKProductDelegate? _PostProductDelegate;

	internal static int __PropertyOffset_ProtocolCallBack;

	private FSDKProtocolDelegate? _ProtocolCallBack;

	internal static int __PropertyOffset_GameStateChangeCallBack;

	private FSDKGameStateChangeDelegate? _GameStateChangeCallBack;

	internal static int __PropertyOffset_RequestPhotoPermissionDelegate;

	private FSDKRequestPermissionResultDelagate? _RequestPhotoPermissionDelegate;

	internal static int __PropertyOffset_AnnounceInitDelegate;

	private FSDKAnnounceInitDelegate? _AnnounceInitDelegate;

	internal static int __PropertyOffset_AnnounceOpenDelegate;

	private FSDKAnnounceOpenDelegate? _AnnounceOpenDelegate;

	internal static int __PropertyOffset_AnnounceRedPointDelegate;

	private FSDKAnnounceRedPointDelegate? _AnnounceRedPointDelegate;

	internal static int __PropertyOffset_CustomerServiceResultDelegate;

	private FSDKCustomerServiceResultDelegate? _CustomerServiceResultDelegate;

	internal static int __PropertyOffset_GetParamsDelegate;

	private FSDKGetParamsDelegate? _GetParamsDelegate;

	internal static int __PropertyOffset_OnLoginDelegate;

	private FSDKOnLoginDelegate? _OnLoginDelegate;

	internal static int __PropertyOffset_DeepLinkDelegate;

	private FSDKDeepLinkDelegate? _DeepLinkDelegate;

	internal static int __PropertyOffset_GetAdsValueDelegate;

	private FSDKGetAdsValueDelegate? _GetAdsValueDelegate;

	internal static int __PropertyOffset_GetSharePlatformDelegate;

	private FSDKGetSharePlatformDelegate? _GetSharePlatformDelegate;

	internal static int __PropertyOffset_ShareResultDelegate;

	private FSDKShareResultDelegate? _ShareResultDelegate;

	internal static int __PropertyOffset_LogDelegate;

	private FSDKLogDelegate? _LogDelegate;

	internal static int __PropertyOffset_WebViewCloseDelegate;

	private FSDKWebViewCloseDelegate? _WebViewCloseDelegate;

	internal static int __PropertyOffset_ExternalLoginCallBack;

	private FSDKExternalLoginDelegate? _ExternalLoginCallBack;

	internal static int __PropertyOffset_ExternalQueryAchievementsDelegate;

	private FSDKExternalQueryAchievementsDelegate? _ExternalQueryAchievementsDelegate;

	internal static int __PropertyOffset_ExternalWriteAchievementsDelegate;

	private FSDKExternalWriteAchievementsDelegate? _ExternalWriteAchievementsDelegate;

	internal static int __PropertyOffset_OnActivatedByApplinksDelegate;

	private FSDKOnActivatedByApplinks? _OnActivatedByApplinksDelegate;

	private static nint __WriteExternalAchievements_NativeFunctionPtr;

	private static nint __UpdateChannelEvent_NativeFunctionPtr;

	private static nint __Start_NativeFunctionPtr;

	private static nint __ShowVirtualKeyboard_NativeFunctionPtr;

	private static nint __ShowExternalLogin_NativeFunctionPtr;

	private static nint __ShowExitGameDialog_NativeFunctionPtr;

	private static nint __Share_NativeFunctionPtr;

	private static nint __SetWindowsMode_NativeFunctionPtr;

	private static nint __SetIfGlobalSdk_NativeFunctionPtr;

	private static nint __SetGamePadMode_NativeFunctionPtr;

	private static nint __SetFont_NativeFunctionPtr;

	private static nint __SetCursor_NativeFunctionPtr;

	private static nint __RequestReviewApp_NativeFunctionPtr;

	private static nint __RequestPhotoPermission_NativeFunctionPtr;

	private static nint __QueryProductInfo_NativeFunctionPtr;

	private static nint __QueryExternalAchievements_NativeFunctionPtr;

	private static nint __PostSplashScreenEndSuccess_NativeFunctionPtr;

	private static nint __OpenWebView_NativeFunctionPtr;

	private static nint __OpenSdkQRScan_NativeFunctionPtr;

	private static nint __OpenDefaultWebView_NativeFunctionPtr;

	private static nint __OpenCustomerService_NativeFunctionPtr;

	private static nint __LogMarketingEvent_NativeFunctionPtr;

	private static nint __KuroSDKEvent_NativeFunctionPtr;

	private static nint __IsUserCenterEnable_NativeFunctionPtr;

	private static nint __IsLogin_NativeFunctionPtr;

	private static nint __IsCustomerServiceEnable_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __GetSharePlatform_NativeFunctionPtr;

	private static nint __GetSdkParams_NativeFunctionPtr;

	private static nint __GetSdkLoginInfo_NativeFunctionPtr;

	private static nint __GetSdkIsShowQuitTips_NativeFunctionPtr;

	private static nint __GetSdkIsQRScan_NativeFunctionPtr;

	private static nint __GetSdkInitState_NativeFunctionPtr;

	private static nint __GetProjectId_NativeFunctionPtr;

	private static nint __GetPostWebViewInitState_NativeFunctionPtr;

	private static nint __GetPackageId_NativeFunctionPtr;

	private static nint __GetIsAgreeProtocol_NativeFunctionPtr;

	private static nint __GetDeepLinkStr_NativeFunctionPtr;

	private static nint __GetCurrentLoginInfo_NativeFunctionPtr;

	private static nint __GetChannelName_NativeFunctionPtr;

	private static nint __GetChannelId_NativeFunctionPtr;

	private static nint __GetBasicInfo_NativeFunctionPtr;

	private static nint __GetAppChannelId_NativeFunctionPtr;

	private static nint __GetAgreementUrl_NativeFunctionPtr;

	private static nint __GetAdsValue_NativeFunctionPtr;

	private static nint __Get_NativeFunctionPtr;

	private static nint __FreePlugin_NativeFunctionPtr;

	private static nint __ExitGame_NativeFunctionPtr;

	private static nint __DoInitSdkProcedure_NativeFunctionPtr;

	private static nint __DoEngineExit_NativeFunctionPtr;

	private static nint __CloseWebView_NativeFunctionPtr;

	private static nint __ClosePostWebView_NativeFunctionPtr;

	private static nint __ClearLoginInfo_NativeFunctionPtr;

	private static nint __CheckPhotoPermission_NativeFunctionPtr;

	private static nint __CheckApplinksActivation_NativeFunctionPtr;

	private static nint __CallPluginAsync_NativeFunctionPtr;

	private static nint __CallPlugin_NativeFunctionPtr;

	private static nint __BindAccount_NativeFunctionPtr;

	public FSDKSdkInitDelegate InitDelegate
	{
		get
		{
			FastCheckIsValid();
			return _InitDelegate ?? (_InitDelegate = new FSDKSdkInitDelegate(NativePtr + __PropertyOffset_InitDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_InitDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKLoginSuccessType LoginSuccessDelegate
	{
		get
		{
			FastCheckIsValid();
			return _LoginSuccessDelegate ?? (_LoginSuccessDelegate = new FSDKLoginSuccessType(NativePtr + __PropertyOffset_LoginSuccessDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_LoginSuccessDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKLoginDelegate LoginDelegate
	{
		get
		{
			FastCheckIsValid();
			return _LoginDelegate ?? (_LoginDelegate = new FSDKLoginDelegate(NativePtr + __PropertyOffset_LoginDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_LoginDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKKickDelegate KickDelegate
	{
		get
		{
			FastCheckIsValid();
			return _KickDelegate ?? (_KickDelegate = new FSDKKickDelegate(NativePtr + __PropertyOffset_KickDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_KickDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKLogoutDelegate LogoutDelegate
	{
		get
		{
			FastCheckIsValid();
			return _LogoutDelegate ?? (_LogoutDelegate = new FSDKLogoutDelegate(NativePtr + __PropertyOffset_LogoutDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_LogoutDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKExitDelegate ExitDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ExitDelegate ?? (_ExitDelegate = new FSDKExitDelegate(NativePtr + __PropertyOffset_ExitDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ExitDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKHasExitDelegate HasExitDelegate
	{
		get
		{
			FastCheckIsValid();
			return _HasExitDelegate ?? (_HasExitDelegate = new FSDKHasExitDelegate(NativePtr + __PropertyOffset_HasExitDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_HasExitDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKPaymentDelegate PaymentDelegate
	{
		get
		{
			FastCheckIsValid();
			return _PaymentDelegate ?? (_PaymentDelegate = new FSDKPaymentDelegate(NativePtr + __PropertyOffset_PaymentDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PaymentDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKPostRedPointDelegate PostRedPointDelegate
	{
		get
		{
			FastCheckIsValid();
			return _PostRedPointDelegate ?? (_PostRedPointDelegate = new FSDKPostRedPointDelegate(NativePtr + __PropertyOffset_PostRedPointDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PostRedPointDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKProductDelegate PostProductDelegate
	{
		get
		{
			FastCheckIsValid();
			return _PostProductDelegate ?? (_PostProductDelegate = new FSDKProductDelegate(NativePtr + __PropertyOffset_PostProductDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PostProductDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKProtocolDelegate ProtocolCallBack
	{
		get
		{
			FastCheckIsValid();
			return _ProtocolCallBack ?? (_ProtocolCallBack = new FSDKProtocolDelegate(NativePtr + __PropertyOffset_ProtocolCallBack, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ProtocolCallBack, value?.NativePtr ?? 0);
		}
	}

	public FSDKGameStateChangeDelegate GameStateChangeCallBack
	{
		get
		{
			FastCheckIsValid();
			return _GameStateChangeCallBack ?? (_GameStateChangeCallBack = new FSDKGameStateChangeDelegate(NativePtr + __PropertyOffset_GameStateChangeCallBack, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_GameStateChangeCallBack, value?.NativePtr ?? 0);
		}
	}

	public FSDKRequestPermissionResultDelagate RequestPhotoPermissionDelegate
	{
		get
		{
			FastCheckIsValid();
			return _RequestPhotoPermissionDelegate ?? (_RequestPhotoPermissionDelegate = new FSDKRequestPermissionResultDelagate(NativePtr + __PropertyOffset_RequestPhotoPermissionDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_RequestPhotoPermissionDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKAnnounceInitDelegate AnnounceInitDelegate
	{
		get
		{
			FastCheckIsValid();
			return _AnnounceInitDelegate ?? (_AnnounceInitDelegate = new FSDKAnnounceInitDelegate(NativePtr + __PropertyOffset_AnnounceInitDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnnounceInitDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKAnnounceOpenDelegate AnnounceOpenDelegate
	{
		get
		{
			FastCheckIsValid();
			return _AnnounceOpenDelegate ?? (_AnnounceOpenDelegate = new FSDKAnnounceOpenDelegate(NativePtr + __PropertyOffset_AnnounceOpenDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnnounceOpenDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKAnnounceRedPointDelegate AnnounceRedPointDelegate
	{
		get
		{
			FastCheckIsValid();
			return _AnnounceRedPointDelegate ?? (_AnnounceRedPointDelegate = new FSDKAnnounceRedPointDelegate(NativePtr + __PropertyOffset_AnnounceRedPointDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AnnounceRedPointDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKCustomerServiceResultDelegate CustomerServiceResultDelegate
	{
		get
		{
			FastCheckIsValid();
			return _CustomerServiceResultDelegate ?? (_CustomerServiceResultDelegate = new FSDKCustomerServiceResultDelegate(NativePtr + __PropertyOffset_CustomerServiceResultDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CustomerServiceResultDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKGetParamsDelegate GetParamsDelegate
	{
		get
		{
			FastCheckIsValid();
			return _GetParamsDelegate ?? (_GetParamsDelegate = new FSDKGetParamsDelegate(NativePtr + __PropertyOffset_GetParamsDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_GetParamsDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKOnLoginDelegate OnLoginDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnLoginDelegate ?? (_OnLoginDelegate = new FSDKOnLoginDelegate(NativePtr + __PropertyOffset_OnLoginDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLoginDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKDeepLinkDelegate DeepLinkDelegate
	{
		get
		{
			FastCheckIsValid();
			return _DeepLinkDelegate ?? (_DeepLinkDelegate = new FSDKDeepLinkDelegate(NativePtr + __PropertyOffset_DeepLinkDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_DeepLinkDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKGetAdsValueDelegate GetAdsValueDelegate
	{
		get
		{
			FastCheckIsValid();
			return _GetAdsValueDelegate ?? (_GetAdsValueDelegate = new FSDKGetAdsValueDelegate(NativePtr + __PropertyOffset_GetAdsValueDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_GetAdsValueDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKGetSharePlatformDelegate GetSharePlatformDelegate
	{
		get
		{
			FastCheckIsValid();
			return _GetSharePlatformDelegate ?? (_GetSharePlatformDelegate = new FSDKGetSharePlatformDelegate(NativePtr + __PropertyOffset_GetSharePlatformDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_GetSharePlatformDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKShareResultDelegate ShareResultDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ShareResultDelegate ?? (_ShareResultDelegate = new FSDKShareResultDelegate(NativePtr + __PropertyOffset_ShareResultDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ShareResultDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKLogDelegate LogDelegate
	{
		get
		{
			FastCheckIsValid();
			return _LogDelegate ?? (_LogDelegate = new FSDKLogDelegate(NativePtr + __PropertyOffset_LogDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_LogDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKWebViewCloseDelegate WebViewCloseDelegate
	{
		get
		{
			FastCheckIsValid();
			return _WebViewCloseDelegate ?? (_WebViewCloseDelegate = new FSDKWebViewCloseDelegate(NativePtr + __PropertyOffset_WebViewCloseDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_WebViewCloseDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKExternalLoginDelegate ExternalLoginCallBack
	{
		get
		{
			FastCheckIsValid();
			return _ExternalLoginCallBack ?? (_ExternalLoginCallBack = new FSDKExternalLoginDelegate(NativePtr + __PropertyOffset_ExternalLoginCallBack, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ExternalLoginCallBack, value?.NativePtr ?? 0);
		}
	}

	public FSDKExternalQueryAchievementsDelegate ExternalQueryAchievementsDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ExternalQueryAchievementsDelegate ?? (_ExternalQueryAchievementsDelegate = new FSDKExternalQueryAchievementsDelegate(NativePtr + __PropertyOffset_ExternalQueryAchievementsDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ExternalQueryAchievementsDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKExternalWriteAchievementsDelegate ExternalWriteAchievementsDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ExternalWriteAchievementsDelegate ?? (_ExternalWriteAchievementsDelegate = new FSDKExternalWriteAchievementsDelegate(NativePtr + __PropertyOffset_ExternalWriteAchievementsDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ExternalWriteAchievementsDelegate, value?.NativePtr ?? 0);
		}
	}

	public FSDKOnActivatedByApplinks OnActivatedByApplinksDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnActivatedByApplinksDelegate ?? (_OnActivatedByApplinksDelegate = new FSDKOnActivatedByApplinks(NativePtr + __PropertyOffset_OnActivatedByApplinksDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnActivatedByApplinksDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSDKManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSDKManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void WriteExternalAchievements(string data)
	{
		__WriteExternalAchievements_FunctionParams* ptr = (__WriteExternalAchievements_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__WriteExternalAchievements_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __WriteExternalAchievements_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__WriteExternalAchievements_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void UpdateChannelEvent(string data)
	{
		__UpdateChannelEvent_FunctionParams* ptr = (__UpdateChannelEvent_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateChannelEvent_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateChannelEvent_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UpdateChannelEvent_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Start()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Start_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ShowVirtualKeyboard(bool state)
	{
		__ShowVirtualKeyboard_FunctionParams* ptr = (__ShowVirtualKeyboard_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowVirtualKeyboard_NativeFunctionPtr, ptr);
		ptr->state = state;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowVirtualKeyboard_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ShowExternalLogin()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowExternalLogin_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ShowExitGameDialog()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowExitGameDialog_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void Share(in TArray<byte>? imageData, string sKuroSDKEventParameter)
	{
		__Share_FunctionParams* ptr = (__Share_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Share_NativeFunctionPtr, ptr);
		TArray<byte>? obj = imageData;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->imageData));
		}
		FString.CopyFrom(&ptr->sKuroSDKEventParameter, sKuroSDKEventParameter);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Share_NativeFunctionPtr, ptr);
		imageData?.MoveAssign((nint)(&ptr->imageData));
		UnrealReflectionUtils.DestroyStruct(__Share_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetWindowsMode(bool mode)
	{
		__SetWindowsMode_FunctionParams* ptr = (__SetWindowsMode_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetWindowsMode_NativeFunctionPtr, ptr);
		ptr->mode = mode;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetWindowsMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetIfGlobalSdk(bool ifGlobal)
	{
		__SetIfGlobalSdk_FunctionParams* ptr = (__SetIfGlobalSdk_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetIfGlobalSdk_NativeFunctionPtr, ptr);
		ptr->ifGlobal = ifGlobal;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetIfGlobalSdk_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetGamePadMode(bool mode)
	{
		__SetGamePadMode_FunctionParams* ptr = (__SetGamePadMode_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetGamePadMode_NativeFunctionPtr, ptr);
		ptr->mode = mode;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetGamePadMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetFont(string data)
	{
		__SetFont_FunctionParams* ptr = (__SetFont_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetFont_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetFont_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetFont_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCursor(string data)
	{
		__SetCursor_FunctionParams* ptr = (__SetCursor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCursor_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCursor_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetCursor_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RequestReviewApp(string data)
	{
		__RequestReviewApp_FunctionParams* ptr = (__RequestReviewApp_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RequestReviewApp_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RequestReviewApp_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RequestReviewApp_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RequestPhotoPermission()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RequestPhotoPermission_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void QueryProductInfo(string data)
	{
		__QueryProductInfo_FunctionParams* ptr = (__QueryProductInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__QueryProductInfo_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __QueryProductInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__QueryProductInfo_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void QueryExternalAchievements()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __QueryExternalAchievements_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void PostSplashScreenEndSuccess()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostSplashScreenEndSuccess_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier, string data)
	{
		__OpenWebView_FunctionParams* ptr = (__OpenWebView_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenWebView_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->title, title);
		FString.CopyFrom(&ptr->url, url);
		ptr->isLandscape = isLandscape;
		ptr->transparent = transparent;
		ptr->webAccelerated = webAccelerated;
		FString.CopyFrom(&ptr->identifier, identifier);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenWebView_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__OpenWebView_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void OpenSdkQRScan()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenSdkQRScan_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void OpenDefaultWebView(string url)
	{
		__OpenDefaultWebView_FunctionParams* ptr = (__OpenDefaultWebView_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenDefaultWebView_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->url, url);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenDefaultWebView_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__OpenDefaultWebView_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void OpenCustomerService(string data)
	{
		__OpenCustomerService_FunctionParams* ptr = (__OpenCustomerService_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenCustomerService_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenCustomerService_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__OpenCustomerService_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void LogMarketingEvent(string data)
	{
		__LogMarketingEvent_FunctionParams* ptr = (__LogMarketingEvent_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__LogMarketingEvent_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __LogMarketingEvent_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__LogMarketingEvent_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void KuroSDKEvent(in UKuroSDKEventType iKuroSDKEvent, string sKuroSDKEventParameter)
	{
		__KuroSDKEvent_FunctionParams* ptr = (__KuroSDKEvent_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroSDKEvent_NativeFunctionPtr, ptr);
		ptr->iKuroSDKEvent = iKuroSDKEvent;
		FString.CopyFrom(&ptr->sKuroSDKEventParameter, sKuroSDKEventParameter);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroSDKEvent_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__KuroSDKEvent_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool IsUserCenterEnable()
	{
		__IsUserCenterEnable_FunctionParams* ptr = (__IsUserCenterEnable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsUserCenterEnable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsUserCenterEnable_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsLogin()
	{
		__IsLogin_FunctionParams* ptr = (__IsLogin_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsLogin_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsLogin_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsCustomerServiceEnable()
	{
		__IsCustomerServiceEnable_FunctionParams* ptr = (__IsCustomerServiceEnable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsCustomerServiceEnable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsCustomerServiceEnable_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void Initialize()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Initialize_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void GetSharePlatform()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSharePlatform_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static string GetSdkParams(string data)
	{
		__GetSdkParams_FunctionParams* ptr = (__GetSdkParams_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkParams_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkParams_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetSdkParams_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetSdkLoginInfo()
	{
		__GetSdkLoginInfo_FunctionParams* ptr = (__GetSdkLoginInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkLoginInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkLoginInfo_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetSdkLoginInfo_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetSdkIsShowQuitTips()
	{
		__GetSdkIsShowQuitTips_FunctionParams* ptr = (__GetSdkIsShowQuitTips_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkIsShowQuitTips_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkIsShowQuitTips_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetSdkIsQRScan()
	{
		__GetSdkIsQRScan_FunctionParams* ptr = (__GetSdkIsQRScan_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkIsQRScan_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkIsQRScan_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetSdkInitState()
	{
		__GetSdkInitState_FunctionParams* ptr = (__GetSdkInitState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkInitState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkInitState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetProjectId()
	{
		__GetProjectId_FunctionParams* ptr = (__GetProjectId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetProjectId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetProjectId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetProjectId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetPostWebViewInitState()
	{
		__GetPostWebViewInitState_FunctionParams* ptr = (__GetPostWebViewInitState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPostWebViewInitState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetPostWebViewInitState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetPackageId()
	{
		__GetPackageId_FunctionParams* ptr = (__GetPackageId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPackageId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetPackageId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetPackageId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetIsAgreeProtocol()
	{
		__GetIsAgreeProtocol_FunctionParams* ptr = (__GetIsAgreeProtocol_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetIsAgreeProtocol_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetIsAgreeProtocol_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetDeepLinkStr()
	{
		__GetDeepLinkStr_FunctionParams* ptr = (__GetDeepLinkStr_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDeepLinkStr_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDeepLinkStr_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetDeepLinkStr_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static FLoginStruct GetCurrentLoginInfo()
	{
		__GetCurrentLoginInfo_FunctionParams* ptr = (__GetCurrentLoginInfo_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentLoginInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCurrentLoginInfo_NativeFunctionPtr, ptr);
		FLoginStruct result = new FLoginStruct((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetCurrentLoginInfo_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetChannelName()
	{
		__GetChannelName_FunctionParams* ptr = (__GetChannelName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetChannelName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetChannelName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetChannelName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetChannelId()
	{
		__GetChannelId_FunctionParams* ptr = (__GetChannelId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetChannelId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetChannelId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetChannelId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static FBasicInfo GetBasicInfo()
	{
		__GetBasicInfo_FunctionParams* ptr = (__GetBasicInfo_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBasicInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetBasicInfo_NativeFunctionPtr, ptr);
		FBasicInfo result = new FBasicInfo((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetBasicInfo_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetAppChannelId()
	{
		__GetAppChannelId_FunctionParams* ptr = (__GetAppChannelId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAppChannelId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAppChannelId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetAppChannelId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetAgreementUrl()
	{
		__GetAgreementUrl_FunctionParams* ptr = (__GetAgreementUrl_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAgreementUrl_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAgreementUrl_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetAgreementUrl_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetAdsValue(string income, string data)
	{
		__GetAdsValue_FunctionParams* ptr = (__GetAdsValue_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAdsValue_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->income, income);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAdsValue_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetAdsValue_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static UKuroSDKManager? Get()
	{
		__Get_FunctionParams* ptr = (__Get_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Get_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Get_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSDKManager>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static void FreePlugin(string data)
	{
		__FreePlugin_FunctionParams* ptr = (__FreePlugin_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__FreePlugin_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __FreePlugin_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__FreePlugin_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ExitGame()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ExitGame_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool DoInitSdkProcedure()
	{
		__DoInitSdkProcedure_FunctionParams* ptr = (__DoInitSdkProcedure_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DoInitSdkProcedure_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DoInitSdkProcedure_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void DoEngineExit()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DoEngineExit_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void CloseWebView(string identifier)
	{
		__CloseWebView_FunctionParams* ptr = (__CloseWebView_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CloseWebView_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->identifier, identifier);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CloseWebView_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__CloseWebView_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClosePostWebView()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClosePostWebView_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ClearLoginInfo()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearLoginInfo_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool CheckPhotoPermission()
	{
		__CheckPhotoPermission_FunctionParams* ptr = (__CheckPhotoPermission_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CheckPhotoPermission_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckPhotoPermission_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void CheckApplinksActivation()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckApplinksActivation_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool CallPluginAsync(string data, in FPluginCallback? callback)
	{
		__CallPluginAsync_FunctionParams* ptr = (__CallPluginAsync_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CallPluginAsync_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CallPluginAsync_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__CallPluginAsync_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static string CallPlugin(string data)
	{
		__CallPlugin_FunctionParams* ptr = (__CallPlugin_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CallPlugin_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CallPlugin_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__CallPlugin_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void BindAccount()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __BindAccount_NativeFunctionPtr, null);
	}

	static UKuroSDKManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSDK.KuroSDKManager");
	}

	protected UKuroSDKManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
