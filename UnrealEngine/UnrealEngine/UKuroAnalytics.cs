using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KRDataAnalyticsPlugin.KuroAnalytics")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAnalytics : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KRDataAnalyticsPlugin.KuroAnalytics";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnalytics()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnalytics(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void UserUnset(string Property, int Index = 0)
	{
		FString Property2 = FString.AllocTemp(Property);
		__UserUnset_Internal(in Property2, Index);
		FString.NativeDestruct(&Property2);
	}

	public unsafe static void UserUniqueAppend(string Properties, int Index = 0)
	{
		FString Properties2 = FString.AllocTemp(Properties);
		__UserUniqueAppend_Internal(in Properties2, Index);
		FString.NativeDestruct(&Properties2);
	}

	public unsafe static void UserSetOnce(string Properties, int Index = 0)
	{
		FString Properties2 = FString.AllocTemp(Properties);
		__UserSetOnce_Internal(in Properties2, Index);
		FString.NativeDestruct(&Properties2);
	}

	public unsafe static void UserSet(string Properties, int Index = 0)
	{
		FString Properties2 = FString.AllocTemp(Properties);
		__UserSet_Internal(in Properties2, Index);
		FString.NativeDestruct(&Properties2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UserDelete(int Index = 0);

	public unsafe static void UserAppend(string Properties, int Index = 0)
	{
		FString Properties2 = FString.AllocTemp(Properties);
		__UserAppend_Internal(in Properties2, Index);
		FString.NativeDestruct(&Properties2);
	}

	public unsafe static void UserAdd(string Property, float Value, int Index = 0)
	{
		FString Property2 = FString.AllocTemp(Property);
		__UserAdd_Internal(in Property2, Value, Index);
		FString.NativeDestruct(&Property2);
	}

	public unsafe static bool TrackUpdate(string EventName, string Properties, string EventId, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		FString Properties2 = FString.AllocTemp(Properties);
		FString EventId2 = FString.AllocTemp(EventId);
		bool result = __TrackUpdate_Internal(in EventName2, in Properties2, in EventId2, Index);
		FString.NativeDestruct(&EventName2);
		FString.NativeDestruct(&Properties2);
		FString.NativeDestruct(&EventId2);
		return result;
	}

	public unsafe static bool TrackOverwrite(string EventName, string Properties, string EventId, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		FString Properties2 = FString.AllocTemp(Properties);
		FString EventId2 = FString.AllocTemp(EventId);
		bool result = __TrackOverwrite_Internal(in EventName2, in Properties2, in EventId2, Index);
		FString.NativeDestruct(&EventName2);
		FString.NativeDestruct(&Properties2);
		FString.NativeDestruct(&EventId2);
		return result;
	}

	public unsafe static bool TrackFirstWithId(string EventName, string Properties, string FirstCheckId, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		FString Properties2 = FString.AllocTemp(Properties);
		FString FirstCheckId2 = FString.AllocTemp(FirstCheckId);
		bool result = __TrackFirstWithId_Internal(in EventName2, in Properties2, in FirstCheckId2, Index);
		FString.NativeDestruct(&EventName2);
		FString.NativeDestruct(&Properties2);
		FString.NativeDestruct(&FirstCheckId2);
		return result;
	}

	public unsafe static bool TrackFirst(string EventName, string Properties, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		FString Properties2 = FString.AllocTemp(Properties);
		bool result = __TrackFirst_Internal(in EventName2, in Properties2, Index);
		FString.NativeDestruct(&EventName2);
		FString.NativeDestruct(&Properties2);
		return result;
	}

	public unsafe static bool Track(string EventName, string Properties, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		FString Properties2 = FString.AllocTemp(Properties);
		bool result = __Track_Internal(in EventName2, in Properties2, Index);
		FString.NativeDestruct(&EventName2);
		FString.NativeDestruct(&Properties2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ToggleSampleCPUFrequency(bool bActive, float SampleInterval);

	public unsafe static void TimeEvent(string EventName, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		__TimeEvent_Internal(in EventName2, Index);
		FString.NativeDestruct(&EventName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetTrackStatus(int Status = 1, int Index = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OptOutTracking(int Index = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void OptInTracking(int Index = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Logout(int Index = 0);

	public unsafe static void Login(string AccountId, int Index = 0)
	{
		FString AccountId2 = FString.AllocTemp(AccountId);
		__Login_Internal(in AccountId2, Index);
		FString.NativeDestruct(&AccountId2);
	}

	public unsafe static void InitializeEncryptInstance(string appid, string serverurl, KAMode mode, bool bEnableLog, string timeZone, bool bEnableEncrypt, string EncryptPublicKey, int EncryptVersion, string SymmetricEncryption, string AsymmetricEncryption)
	{
		FString appid2 = FString.AllocTemp(appid);
		FString serverurl2 = FString.AllocTemp(serverurl);
		FString timeZone2 = FString.AllocTemp(timeZone);
		FString EncryptPublicKey2 = FString.AllocTemp(EncryptPublicKey);
		FString SymmetricEncryption2 = FString.AllocTemp(SymmetricEncryption);
		FString AsymmetricEncryption2 = FString.AllocTemp(AsymmetricEncryption);
		__InitializeEncryptInstance_Internal(in appid2, in serverurl2, mode, bEnableLog, in timeZone2, bEnableEncrypt, in EncryptPublicKey2, EncryptVersion, in SymmetricEncryption2, in AsymmetricEncryption2);
		FString.NativeDestruct(&appid2);
		FString.NativeDestruct(&serverurl2);
		FString.NativeDestruct(&timeZone2);
		FString.NativeDestruct(&EncryptPublicKey2);
		FString.NativeDestruct(&SymmetricEncryption2);
		FString.NativeDestruct(&AsymmetricEncryption2);
	}

	public unsafe static bool InitializeDefaultInsWithURL_Appid(string ServerURL, string Appid, float ExitWaitTime, int MaxPendingLog, float SendHttpTimeout, bool bExitFlush, float CalibrateIntervalTime, bool bCalibratedStopTimer)
	{
		FString ServerURL2 = FString.AllocTemp(ServerURL);
		FString Appid2 = FString.AllocTemp(Appid);
		bool result = __InitializeDefaultInsWithURL_Appid_Internal(in ServerURL2, in Appid2, ExitWaitTime, MaxPendingLog, SendHttpTimeout, bExitFlush, CalibrateIntervalTime, bCalibratedStopTimer);
		FString.NativeDestruct(&ServerURL2);
		FString.NativeDestruct(&Appid2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Initialize();

	public unsafe static void Identify(string DistinctId, int Index = 0)
	{
		FString DistinctId2 = FString.AllocTemp(DistinctId);
		__Identify_Internal(in DistinctId2, Index);
		FString.NativeDestruct(&DistinctId2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasInstanceTimeCalibrated(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasInstanceInitialized(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasDefaultInstanceInitialized();

	public unsafe static string GetSuperProperties(int Index = 0)
	{
		return FString.ToStringAndDeleteNativePtr(__GetSuperProperties_Internal(Index));
	}

	public unsafe static string GetServerUrl(int Index = 0)
	{
		return FString.ToStringAndDeleteNativePtr(__GetServerUrl_Internal(Index));
	}

	public unsafe static string GetPresetProperties(int Index = 0)
	{
		return FString.ToStringAndDeleteNativePtr(__GetPresetProperties_Internal(Index));
	}

	public unsafe static string GetMachineID()
	{
		return FString.ToStringAndDeleteNativePtr(__GetMachineID_Internal());
	}

	public unsafe static string GetDistinctId(int Index = 0)
	{
		return FString.ToStringAndDeleteNativePtr(__GetDistinctId_Internal(Index));
	}

	public unsafe static string GetDeviceId(int Index = 0)
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceId_Internal(Index));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetCurrentCPUSampledMaxFrequency();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetCurrentCPUSampledAvgFrequency();

	public unsafe static string GetAppId(int Index = 0)
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppId_Internal(Index));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Flush(int Index = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableTracking(bool bIsEnable, int Index = 0);

	public static void EnableThirdPartySharing(in TArray<string>? EventTypeList, int Index = 0)
	{
		__EnableThirdPartySharing_Internal((EventTypeList ?? new TArray<string>()).NativePtr, Index);
	}

	public unsafe static void EnableAutoTrackWithTypeAndProperties(in TArray<string>? EventTypeList, string Properties, int Index = 0)
	{
		FString Properties2 = FString.AllocTemp(Properties);
		__EnableAutoTrackWithTypeAndProperties_Internal((EventTypeList ?? new TArray<string>()).NativePtr, in Properties2, Index);
		FString.NativeDestruct(&Properties2);
	}

	public static void EnableAutoTrackWithType(in TArray<string>? EventTypeList, int Index = 0)
	{
		__EnableAutoTrackWithType_Internal((EventTypeList ?? new TArray<string>()).NativePtr, Index);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableAutoTrack(int Index = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyInstance(int Index, bool Flush = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyAllInstance(bool Flush);

	public static bool CreateSimpleInstance(in FKACreateInstanceParam? Param)
	{
		return __CreateSimpleInstance_Internal((Param ?? new FKACreateInstanceParam()).NativePtr);
	}

	public static void CalibrateTime(in FKAOnTimeCalibrated? OnTimeCalibrated, int Index = 0)
	{
		__CalibrateTime_Internal(OnTimeCalibrated?.NativePtr ?? 0, Index);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserUnset_Internal(in FString Property, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserUniqueAppend_Internal(in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserSetOnce_Internal(in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserSet_Internal(in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserAppend_Internal(in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserAdd_Internal(in FString Property, float Value, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TrackUpdate_Internal(in FString EventName, in FString Properties, in FString EventId, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TrackOverwrite_Internal(in FString EventName, in FString Properties, in FString EventId, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TrackFirstWithId_Internal(in FString EventName, in FString Properties, in FString FirstCheckId, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TrackFirst_Internal(in FString EventName, in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Track_Internal(in FString EventName, in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TimeEvent_Internal(in FString EventName, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Login_Internal(in FString AccountId, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeEncryptInstance_Internal(in FString appid, in FString serverurl, KAMode mode, bool bEnableLog, in FString timeZone, bool bEnableEncrypt, in FString EncryptPublicKey, int EncryptVersion, in FString SymmetricEncryption, in FString AsymmetricEncryption);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitializeDefaultInsWithURL_Appid_Internal(in FString ServerURL, in FString Appid, float ExitWaitTime, int MaxPendingLog, float SendHttpTimeout, bool bExitFlush, float CalibrateIntervalTime, bool bCalibratedStopTimer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Identify_Internal(in FString DistinctId, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSuperProperties_Internal(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetServerUrl_Internal(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPresetProperties_Internal(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetMachineID_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDistinctId_Internal(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceId_Internal(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppId_Internal(int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableThirdPartySharing_Internal(nint EventTypeList, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableAutoTrackWithTypeAndProperties_Internal(nint EventTypeList, in FString Properties, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableAutoTrackWithType_Internal(nint EventTypeList, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CreateSimpleInstance_Internal(nint Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalibrateTime_Internal(nint OnTimeCalibrated, int Index);

	static UKuroAnalytics()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KRDataAnalyticsPlugin.KuroAnalytics");
	}

	protected UKuroAnalytics(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
