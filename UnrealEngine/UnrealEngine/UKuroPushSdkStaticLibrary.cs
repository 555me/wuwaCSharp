using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPushSdk.KuroPushSdkStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPushSdkStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UnBindAlias_FunctionParams
	{
		[FieldOffset(0)]
		public FString alias;

		[FieldOffset(16)]
		public FString sn;

		[FieldOffset(32)]
		public bool isSelf;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __StartPushSdk_FunctionParams
	{
		[FieldOffset(0)]
		public FString appId;

		[FieldOffset(16)]
		public FString appKey;

		[FieldOffset(32)]
		public FString appSecret;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetTag_FunctionParams
	{
		[FieldOffset(0)]
		public FString tags;

		[FieldOffset(16)]
		public FString sn;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetRunInBackGround_FunctionParams
	{
		[FieldOffset(0)]
		public bool state;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetPushMode_FunctionParams
	{
		[FieldOffset(0)]
		public bool turnOn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetNotificationIcon_FunctionParams
	{
		[FieldOffset(0)]
		public FString smallIcon;

		[FieldOffset(16)]
		public FString largeIcon;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __SetLocationEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool isEnable;

		[FieldOffset(1)]
		public bool isVerify;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetLocalSetNotificationIcon_FunctionParams
	{
		[FieldOffset(0)]
		public FString smallIcon;

		[FieldOffset(16)]
		public FString largeIcon;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetLocalChannelIdAndName_FunctionParams
	{
		[FieldOffset(0)]
		public FString channelId;

		[FieldOffset(16)]
		public FString channelName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetLocalChannelId_FunctionParams
	{
		[FieldOffset(0)]
		public FString channelId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetChannel_FunctionParams
	{
		[FieldOffset(0)]
		public FString channelId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetBudge_FunctionParams
	{
		[FieldOffset(0)]
		public FString budge;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetApplicationGroupIdentify_FunctionParams
	{
		[FieldOffset(0)]
		public FString identify;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SendFeedBackMessage_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionId;

		[FieldOffset(16)]
		public FString taskId;

		[FieldOffset(32)]
		public FString msgId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __PushLocalNotification_FunctionParams
	{
		[FieldOffset(0)]
		public FString title;

		[FieldOffset(16)]
		public FString body;

		[FieldOffset(32)]
		public FString exData;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPushTurnOn_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetVersion_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetStatus_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetPushObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetClientId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BindAlias_FunctionParams
	{
		[FieldOffset(0)]
		public FString alias;

		[FieldOffset(16)]
		public FString sn;
	}

	public new const string __ObjectPath = "/Script/KuroPushSdk.KuroPushSdkStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __VoipRegistration_NativeFunctionPtr;

	private static nint __UnBindAlias_NativeFunctionPtr;

	private static nint __TurnOnPush_NativeFunctionPtr;

	private static nint __TurnOffPush_NativeFunctionPtr;

	private static nint __StartPushSdk_NativeFunctionPtr;

	private static nint __SetTag_NativeFunctionPtr;

	private static nint __SetRunInBackGround_NativeFunctionPtr;

	private static nint __SetPushMode_NativeFunctionPtr;

	private static nint __SetNotificationIcon_NativeFunctionPtr;

	private static nint __SetLocationEnable_NativeFunctionPtr;

	private static nint __SetLocalSetNotificationIcon_NativeFunctionPtr;

	private static nint __SetLocalChannelIdAndName_NativeFunctionPtr;

	private static nint __SetLocalChannelId_NativeFunctionPtr;

	private static nint __SetDebug_NativeFunctionPtr;

	private static nint __SetChannel_NativeFunctionPtr;

	private static nint __SetBudge_NativeFunctionPtr;

	private static nint __SetApplicationGroupIdentify_NativeFunctionPtr;

	private static nint __SendFeedBackMessage_NativeFunctionPtr;

	private static nint __Resume_NativeFunctionPtr;

	private static nint __ResetBudge_NativeFunctionPtr;

	private static nint __RegistRemoteNotification_NativeFunctionPtr;

	private static nint __PushLocalNotification_NativeFunctionPtr;

	private static nint __OpenNotification_NativeFunctionPtr;

	private static nint __IsPushTurnOn_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	private static nint __GetVersion_NativeFunctionPtr;

	private static nint __GetStatus_NativeFunctionPtr;

	private static nint __GetPushObject_NativeFunctionPtr;

	private static nint __GetClientId_NativeFunctionPtr;

	private static nint __Destroy_NativeFunctionPtr;

	private static nint __ClearNotificationForNotificationBar_NativeFunctionPtr;

	private static nint __CheckManifest_NativeFunctionPtr;

	private static nint __BindAlias_NativeFunctionPtr;

	private static nint __AreNotificationEnable_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPushSdkStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPushSdkStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void VoipRegistration()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __VoipRegistration_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void UnBindAlias(string alias, string sn, bool isSelf)
	{
		__UnBindAlias_FunctionParams* ptr = (__UnBindAlias_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnBindAlias_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->alias, alias);
		FString.CopyFrom(&ptr->sn, sn);
		ptr->isSelf = isSelf;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnBindAlias_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UnBindAlias_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TurnOnPush()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TurnOnPush_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void TurnOffPush()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TurnOffPush_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void StartPushSdk(string appId, string appKey, string appSecret)
	{
		__StartPushSdk_FunctionParams* ptr = (__StartPushSdk_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartPushSdk_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->appId, appId);
		FString.CopyFrom(&ptr->appKey, appKey);
		FString.CopyFrom(&ptr->appSecret, appSecret);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartPushSdk_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__StartPushSdk_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool SetTag(string tags, string sn)
	{
		__SetTag_FunctionParams* ptr = (__SetTag_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTag_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->tags, tags);
		FString.CopyFrom(&ptr->sn, sn);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTag_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SetTag_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void SetRunInBackGround(bool state)
	{
		__SetRunInBackGround_FunctionParams* ptr = (__SetRunInBackGround_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetRunInBackGround_NativeFunctionPtr, ptr);
		ptr->state = state;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetRunInBackGround_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetPushMode(bool turnOn)
	{
		__SetPushMode_FunctionParams* ptr = (__SetPushMode_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPushMode_NativeFunctionPtr, ptr);
		ptr->turnOn = turnOn;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetPushMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetNotificationIcon(ref string smallIcon, ref string largeIcon)
	{
		__SetNotificationIcon_FunctionParams* ptr = (__SetNotificationIcon_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetNotificationIcon_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->smallIcon, smallIcon);
		FString.CopyFrom(&ptr->largeIcon, largeIcon);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetNotificationIcon_NativeFunctionPtr, ptr);
		smallIcon = FString.ToString(&ptr->smallIcon);
		largeIcon = FString.ToString(&ptr->largeIcon);
		UnrealReflectionUtils.DestroyStruct(__SetNotificationIcon_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLocationEnable(bool isEnable, bool isVerify)
	{
		__SetLocationEnable_FunctionParams* ptr = (__SetLocationEnable_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLocationEnable_NativeFunctionPtr, ptr);
		ptr->isEnable = isEnable;
		ptr->isVerify = isVerify;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLocationEnable_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLocalSetNotificationIcon(ref string smallIcon, ref string largeIcon)
	{
		__SetLocalSetNotificationIcon_FunctionParams* ptr = (__SetLocalSetNotificationIcon_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLocalSetNotificationIcon_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->smallIcon, smallIcon);
		FString.CopyFrom(&ptr->largeIcon, largeIcon);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLocalSetNotificationIcon_NativeFunctionPtr, ptr);
		smallIcon = FString.ToString(&ptr->smallIcon);
		largeIcon = FString.ToString(&ptr->largeIcon);
		UnrealReflectionUtils.DestroyStruct(__SetLocalSetNotificationIcon_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLocalChannelIdAndName(ref string channelId, ref string channelName)
	{
		__SetLocalChannelIdAndName_FunctionParams* ptr = (__SetLocalChannelIdAndName_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLocalChannelIdAndName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->channelId, channelId);
		FString.CopyFrom(&ptr->channelName, channelName);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLocalChannelIdAndName_NativeFunctionPtr, ptr);
		channelId = FString.ToString(&ptr->channelId);
		channelName = FString.ToString(&ptr->channelName);
		UnrealReflectionUtils.DestroyStruct(__SetLocalChannelIdAndName_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLocalChannelId(ref string channelId)
	{
		__SetLocalChannelId_FunctionParams* ptr = (__SetLocalChannelId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLocalChannelId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->channelId, channelId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLocalChannelId_NativeFunctionPtr, ptr);
		channelId = FString.ToString(&ptr->channelId);
		UnrealReflectionUtils.DestroyStruct(__SetLocalChannelId_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetDebug()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetDebug_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void SetChannel(string channelId)
	{
		__SetChannel_FunctionParams* ptr = (__SetChannel_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetChannel_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->channelId, channelId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetChannel_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetChannel_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetBudge(string budge)
	{
		__SetBudge_FunctionParams* ptr = (__SetBudge_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBudge_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->budge, budge);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetBudge_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetBudge_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetApplicationGroupIdentify(string identify)
	{
		__SetApplicationGroupIdentify_FunctionParams* ptr = (__SetApplicationGroupIdentify_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetApplicationGroupIdentify_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->identify, identify);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetApplicationGroupIdentify_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetApplicationGroupIdentify_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SendFeedBackMessage(string actionId, string taskId, string msgId)
	{
		__SendFeedBackMessage_FunctionParams* ptr = (__SendFeedBackMessage_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendFeedBackMessage_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->actionId, actionId);
		FString.CopyFrom(&ptr->taskId, taskId);
		FString.CopyFrom(&ptr->msgId, msgId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendFeedBackMessage_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SendFeedBackMessage_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Resume()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Resume_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ResetBudge()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetBudge_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void RegistRemoteNotification()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegistRemoteNotification_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void PushLocalNotification(string title, string body, string exData)
	{
		__PushLocalNotification_FunctionParams* ptr = (__PushLocalNotification_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PushLocalNotification_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->title, title);
		FString.CopyFrom(&ptr->body, body);
		FString.CopyFrom(&ptr->exData, exData);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PushLocalNotification_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__PushLocalNotification_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void OpenNotification()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenNotification_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool IsPushTurnOn()
	{
		__IsPushTurnOn_FunctionParams* ptr = (__IsPushTurnOn_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPushTurnOn_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPushTurnOn_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void Init()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Init_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static string GetVersion()
	{
		__GetVersion_FunctionParams* ptr = (__GetVersion_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetVersion_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetVersion_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetVersion_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static int GetStatus()
	{
		__GetStatus_FunctionParams* ptr = (__GetStatus_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStatus_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStatus_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static UKuroPushObject? GetPushObject()
	{
		__GetPushObject_FunctionParams* ptr = (__GetPushObject_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPushObject_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetPushObject_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPushObject>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static string GetClientId()
	{
		__GetClientId_FunctionParams* ptr = (__GetClientId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClientId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetClientId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetClientId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void Destroy()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Destroy_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ClearNotificationForNotificationBar()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearNotificationForNotificationBar_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void CheckManifest()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckManifest_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void BindAlias(string alias, string sn)
	{
		__BindAlias_FunctionParams* ptr = (__BindAlias_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BindAlias_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->alias, alias);
		FString.CopyFrom(&ptr->sn, sn);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __BindAlias_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__BindAlias_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void AreNotificationEnable()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AreNotificationEnable_NativeFunctionPtr, null);
	}

	static UKuroPushSdkStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPushSdk.KuroPushSdkStaticLibrary");
	}

	protected UKuroPushSdkStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
