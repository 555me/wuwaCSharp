using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.KuroSDKStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroSDKStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ShowVirtualKeyboard_FunctionParams
	{
		[FieldOffset(0)]
		public bool state;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ShareTexture_FunctionParams
	{
		[FieldOffset(0)]
		public FString texturePath;

		[FieldOffset(16)]
		public FString sKuroSDKEventParameter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __Share_FunctionParams
	{
		[FieldOffset(0)]
		public FString imagePath;

		[FieldOffset(16)]
		public FString sKuroSDKEventParameter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIfGlobalSdk_FunctionParams
	{
		[FieldOffset(0)]
		public bool ifGlobal;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __OpenWebView_FunctionParams
	{
		[FieldOffset(0)]
		public FString title;

		[FieldOffset(16)]
		public FString url;

		[FieldOffset(32)]
		public bool isLandScape;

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

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSdkParams_FunctionParams
	{
		[FieldOffset(0)]
		public FString data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetPostWebViewInitState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetIsAgreeProtocol_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetCurrentLoginInfo_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetChannelId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAndroidGalleryExternalFilePath_FunctionParams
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

	public new const string __ObjectPath = "/Script/KuroSDK.KuroSDKStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __ShowVirtualKeyboard_NativeFunctionPtr;

	private static nint __ShowExitGameDialog_NativeFunctionPtr;

	private static nint __ShareTexture_NativeFunctionPtr;

	private static nint __Share_NativeFunctionPtr;

	private static nint __SetIfGlobalSdk_NativeFunctionPtr;

	private static nint __PostSplashSuccess_NativeFunctionPtr;

	private static nint __OpenWebView_NativeFunctionPtr;

	private static nint __OpenQRScan_NativeFunctionPtr;

	private static nint __OpenDefaultWebView_NativeFunctionPtr;

	private static nint __OpenCustomerService_NativeFunctionPtr;

	private static nint __LogMarketingEvent_NativeFunctionPtr;

	private static nint __KuroSDKEvent_NativeFunctionPtr;

	private static nint __IsShowQuitTips_NativeFunctionPtr;

	private static nint __IsCanQRScan_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __GetSdkParams_NativeFunctionPtr;

	private static nint __GetProjectId_NativeFunctionPtr;

	private static nint __GetPostWebViewInitState_NativeFunctionPtr;

	private static nint __GetIsAgreeProtocol_NativeFunctionPtr;

	private static nint __GetCurrentLoginInfo_NativeFunctionPtr;

	private static nint __GetChannelName_NativeFunctionPtr;

	private static nint __GetChannelId_NativeFunctionPtr;

	private static nint __GetBaseDeviceInfo_NativeFunctionPtr;

	private static nint __GetAppChannelId_NativeFunctionPtr;

	private static nint __GetAndroidGalleryExternalFilePath_NativeFunctionPtr;

	private static nint __GetAgreementUrl_NativeFunctionPtr;

	private static nint __GetAdsValue_NativeFunctionPtr;

	private static nint __Get_NativeFunctionPtr;

	private static nint __ClearSdkInstance_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void ShowVirtualKeyboard(bool state)
	{
		__ShowVirtualKeyboard_FunctionParams* ptr = (__ShowVirtualKeyboard_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowVirtualKeyboard_NativeFunctionPtr, ptr);
		ptr->state = state;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowVirtualKeyboard_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ShowExitGameDialog()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowExitGameDialog_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ShareTexture(string texturePath, string sKuroSDKEventParameter)
	{
		__ShareTexture_FunctionParams* ptr = (__ShareTexture_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShareTexture_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->texturePath, texturePath);
		FString.CopyFrom(&ptr->sKuroSDKEventParameter, sKuroSDKEventParameter);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShareTexture_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ShareTexture_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Share(string imagePath, string sKuroSDKEventParameter)
	{
		__Share_FunctionParams* ptr = (__Share_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Share_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->imagePath, imagePath);
		FString.CopyFrom(&ptr->sKuroSDKEventParameter, sKuroSDKEventParameter);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Share_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__Share_NativeFunctionPtr, ptr);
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
	public unsafe static void PostSplashSuccess()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostSplashSuccess_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void OpenWebView(string title, string url, bool isLandScape, bool transparent, bool webAccelerated, string identifier, string data)
	{
		__OpenWebView_FunctionParams* ptr = (__OpenWebView_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenWebView_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->title, title);
		FString.CopyFrom(&ptr->url, url);
		ptr->isLandScape = isLandScape;
		ptr->transparent = transparent;
		ptr->webAccelerated = webAccelerated;
		FString.CopyFrom(&ptr->identifier, identifier);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenWebView_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__OpenWebView_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void OpenQRScan()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenQRScan_NativeFunctionPtr, null);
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
	public unsafe static void IsShowQuitTips()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsShowQuitTips_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void IsCanQRScan()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsCanQRScan_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void Initialize()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Initialize_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void GetSdkParams(string data)
	{
		__GetSdkParams_FunctionParams* ptr = (__GetSdkParams_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkParams_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->data, data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkParams_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetSdkParams_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void GetProjectId()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetProjectId_NativeFunctionPtr, null);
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
	public unsafe static bool GetIsAgreeProtocol()
	{
		__GetIsAgreeProtocol_FunctionParams* ptr = (__GetIsAgreeProtocol_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetIsAgreeProtocol_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetIsAgreeProtocol_NativeFunctionPtr, ptr);
		return ptr->__Result;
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
	public unsafe static void GetChannelName()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetChannelName_NativeFunctionPtr, null);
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
	public unsafe static void GetBaseDeviceInfo()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetBaseDeviceInfo_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void GetAppChannelId()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAppChannelId_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static string GetAndroidGalleryExternalFilePath()
	{
		__GetAndroidGalleryExternalFilePath_FunctionParams* ptr = (__GetAndroidGalleryExternalFilePath_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAndroidGalleryExternalFilePath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAndroidGalleryExternalFilePath_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetAndroidGalleryExternalFilePath_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetAgreementUrl()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAgreementUrl_NativeFunctionPtr, null);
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
	public unsafe static void ClearSdkInstance()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearSdkInstance_NativeFunctionPtr, null);
	}

	static UKuroSDKStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSDK.KuroSDKStaticLibrary");
	}

	protected UKuroSDKStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
