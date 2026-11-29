#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.KuroSDKManager")]
[UnrealStructLayout(616, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 616)]
public class UKuroSDKManager : UObject, IUnrealUObject, IUnrealObject
{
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

	public unsafe static void WriteExternalAchievements(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__WriteExternalAchievements_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	public unsafe static void UpdateChannelEvent(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__UpdateChannelEvent_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Start();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowVirtualKeyboard(bool state);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowExternalLogin();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowExitGameDialog();

	public unsafe static void Share(in TArray<byte>? imageData, string sKuroSDKEventParameter)
	{
		FString sKuroSDKEventParameter2 = FString.AllocTemp(sKuroSDKEventParameter);
		__Share_Internal((imageData ?? new TArray<byte>()).NativePtr, in sKuroSDKEventParameter2);
		FString.NativeDestruct(&sKuroSDKEventParameter2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetWindowsMode(bool mode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetIfGlobalSdk(bool ifGlobal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGamePadMode(bool mode);

	public unsafe static void SetFont(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__SetFont_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	public unsafe static void SetCursor(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__SetCursor_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	public unsafe static void RequestReviewApp(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__RequestReviewApp_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RequestPhotoPermission();

	public unsafe static void QueryProductInfo(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__QueryProductInfo_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void QueryExternalAchievements();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void PostSplashScreenEndSuccess();

	public unsafe static void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier, string data)
	{
		FString title2 = FString.AllocTemp(title);
		FString url2 = FString.AllocTemp(url);
		FString identifier2 = FString.AllocTemp(identifier);
		FString data2 = FString.AllocTemp(data);
		__OpenWebView_Internal(in title2, in url2, isLandscape, transparent, webAccelerated, in identifier2, in data2);
		FString.NativeDestruct(&title2);
		FString.NativeDestruct(&url2);
		FString.NativeDestruct(&identifier2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OpenSdkQRScan();

	public unsafe static void OpenDefaultWebView(string url)
	{
		FString url2 = FString.AllocTemp(url);
		__OpenDefaultWebView_Internal(in url2);
		FString.NativeDestruct(&url2);
	}

	public unsafe static void OpenCustomerService(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__OpenCustomerService_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	public unsafe static void LogMarketingEvent(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__LogMarketingEvent_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	public unsafe static void KuroSDKEvent(in UKuroSDKEventType iKuroSDKEvent, string sKuroSDKEventParameter)
	{
		FString sKuroSDKEventParameter2 = FString.AllocTemp(sKuroSDKEventParameter);
		fixed (UKuroSDKEventType* ptr = &iKuroSDKEvent)
		{
			void* ptr2 = ptr;
			__KuroSDKEvent_Internal(in iKuroSDKEvent, in sKuroSDKEventParameter2);
			FString.NativeDestruct(&sKuroSDKEventParameter2);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsUserCenterEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLogin();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsCustomerServiceEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Initialize();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetSharePlatform();

	public unsafe static string GetSdkParams(string data)
	{
		FString data2 = FString.AllocTemp(data);
		string result = FString.ToStringAndDeleteNativePtr(__GetSdkParams_Internal(in data2));
		FString.NativeDestruct(&data2);
		return result;
	}

	public unsafe static string GetSdkLoginInfo()
	{
		return FString.ToStringAndDeleteNativePtr(__GetSdkLoginInfo_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetSdkIsShowQuitTips();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetSdkIsQRScan();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetSdkInitState();

	public unsafe static string GetProjectId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetProjectId_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetPostWebViewInitState();

	public unsafe static string GetPackageId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetPackageId_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetIsAgreeProtocol();

	public unsafe static string GetDeepLinkStr()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeepLinkStr_Internal());
	}

	public static FLoginStruct GetCurrentLoginInfo()
	{
		return new FLoginStruct(__GetCurrentLoginInfo_Internal(), null);
	}

	public unsafe static string GetChannelName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetChannelName_Internal());
	}

	public unsafe static string GetChannelId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetChannelId_Internal());
	}

	public static FBasicInfo GetBasicInfo()
	{
		return new FBasicInfo(__GetBasicInfo_Internal(), null);
	}

	public unsafe static string GetAppChannelId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppChannelId_Internal());
	}

	public unsafe static string GetAgreementUrl()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAgreementUrl_Internal());
	}

	public unsafe static void GetAdsValue(string income, string data)
	{
		FString income2 = FString.AllocTemp(income);
		FString data2 = FString.AllocTemp(data);
		__GetAdsValue_Internal(in income2, in data2);
		FString.NativeDestruct(&income2);
		FString.NativeDestruct(&data2);
	}

	public static UKuroSDKManager? Get()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroSDKManager>(__Get_Internal());
	}

	public unsafe static void FreePlugin(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__FreePlugin_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ExitGame();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool DoInitSdkProcedure();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DoEngineExit();

	public unsafe static void CloseWebView(string identifier)
	{
		FString identifier2 = FString.AllocTemp(identifier);
		__CloseWebView_Internal(in identifier2);
		FString.NativeDestruct(&identifier2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClosePostWebView();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearLoginInfo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool CheckPhotoPermission();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CheckApplinksActivation();

	public unsafe static bool CallPluginAsync(string data, in FPluginCallback? callback)
	{
		FString data2 = FString.AllocTemp(data);
		bool result = __CallPluginAsync_Internal(in data2, callback?.NativePtr ?? 0);
		FString.NativeDestruct(&data2);
		return result;
	}

	public unsafe static string CallPlugin(string data)
	{
		FString data2 = FString.AllocTemp(data);
		string result = FString.ToStringAndDeleteNativePtr(__CallPlugin_Internal(in data2));
		FString.NativeDestruct(&data2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BindAccount();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteExternalAchievements_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateChannelEvent_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Share_Internal(nint imageData, in FString sKuroSDKEventParameter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFont_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCursor_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestReviewApp_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __QueryProductInfo_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenWebView_Internal(in FString title, in FString url, bool isLandscape, bool transparent, bool webAccelerated, in FString identifier, in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenDefaultWebView_Internal(in FString url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenCustomerService_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LogMarketingEvent_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroSDKEvent_Internal(in UKuroSDKEventType iKuroSDKEvent, in FString sKuroSDKEventParameter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSdkParams_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSdkLoginInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetProjectId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPackageId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeepLinkStr_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentLoginInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetChannelName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetChannelId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBasicInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppChannelId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAgreementUrl_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAdsValue_Internal(in FString income, in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Get_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FreePlugin_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CloseWebView_Internal(in FString identifier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CallPluginAsync_Internal(in FString data, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __CallPlugin_Internal(in FString data);

	static UKuroSDKManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSDK.KuroSDKManager");
	}

	protected UKuroSDKManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
