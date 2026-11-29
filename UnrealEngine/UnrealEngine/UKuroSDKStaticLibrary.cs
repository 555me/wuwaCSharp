using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.KuroSDKStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroSDKStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSDK.KuroSDKStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSDKStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSDKStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowVirtualKeyboard(bool state);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ShowExitGameDialog();

	public unsafe static void ShareTexture(string texturePath, string sKuroSDKEventParameter)
	{
		FString texturePath2 = FString.AllocTemp(texturePath);
		FString sKuroSDKEventParameter2 = FString.AllocTemp(sKuroSDKEventParameter);
		__ShareTexture_Internal(in texturePath2, in sKuroSDKEventParameter2);
		FString.NativeDestruct(&texturePath2);
		FString.NativeDestruct(&sKuroSDKEventParameter2);
	}

	public unsafe static void Share(string imagePath, string sKuroSDKEventParameter)
	{
		FString imagePath2 = FString.AllocTemp(imagePath);
		FString sKuroSDKEventParameter2 = FString.AllocTemp(sKuroSDKEventParameter);
		__Share_Internal(in imagePath2, in sKuroSDKEventParameter2);
		FString.NativeDestruct(&imagePath2);
		FString.NativeDestruct(&sKuroSDKEventParameter2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetIfGlobalSdk(bool ifGlobal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void PostSplashSuccess();

	public unsafe static void OpenWebView(string title, string url, bool isLandScape, bool transparent, bool webAccelerated, string identifier, string data)
	{
		FString title2 = FString.AllocTemp(title);
		FString url2 = FString.AllocTemp(url);
		FString identifier2 = FString.AllocTemp(identifier);
		FString data2 = FString.AllocTemp(data);
		__OpenWebView_Internal(in title2, in url2, isLandScape, transparent, webAccelerated, in identifier2, in data2);
		FString.NativeDestruct(&title2);
		FString.NativeDestruct(&url2);
		FString.NativeDestruct(&identifier2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OpenQRScan();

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
	public static extern void IsShowQuitTips();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void IsCanQRScan();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Initialize();

	public unsafe static void GetSdkParams(string data)
	{
		FString data2 = FString.AllocTemp(data);
		__GetSdkParams_Internal(in data2);
		FString.NativeDestruct(&data2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetProjectId();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetPostWebViewInitState();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetIsAgreeProtocol();

	public static FLoginStruct GetCurrentLoginInfo()
	{
		return new FLoginStruct(__GetCurrentLoginInfo_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetChannelName();

	public unsafe static string GetChannelId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetChannelId_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetBaseDeviceInfo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetAppChannelId();

	public unsafe static string GetAndroidGalleryExternalFilePath()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAndroidGalleryExternalFilePath_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetAgreementUrl();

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

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearSdkInstance();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShareTexture_Internal(in FString texturePath, in FString sKuroSDKEventParameter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Share_Internal(in FString imagePath, in FString sKuroSDKEventParameter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenWebView_Internal(in FString title, in FString url, bool isLandScape, bool transparent, bool webAccelerated, in FString identifier, in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenDefaultWebView_Internal(in FString url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenCustomerService_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LogMarketingEvent_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroSDKEvent_Internal(in UKuroSDKEventType iKuroSDKEvent, in FString sKuroSDKEventParameter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSdkParams_Internal(in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentLoginInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetChannelId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAndroidGalleryExternalFilePath_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAdsValue_Internal(in FString income, in FString data);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Get_Internal();

	static UKuroSDKStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSDK.KuroSDKStaticLibrary");
	}

	protected UKuroSDKStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
