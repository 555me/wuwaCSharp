using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticPS5Library")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticPS5Library : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticPS5Library";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticPS5Library()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticPS5Library(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UpdateTrophyProgressWithContextIdAndHandleIdAsync(int context, int handle, int trophyId, int progress, in FPlayStationUpdateTrophyCallBack? callback)
	{
		__UpdateTrophyProgressWithContextIdAndHandleIdAsync_Internal(context, handle, trophyId, progress, callback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int UpdateTrophyProgressWithContextIdAndHandleId(int context, int handle, int trophyId, int progress);

	public unsafe static int UpdateTrophyProgress(ref string userId, int trophyId, int progress)
	{
		FString userId2 = FString.AllocTemp(userId);
		int result = __UpdateTrophyProgress_Internal(ref userId2, trophyId, progress);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	public static void UnlockTrophyWithContextIdAndHandleIdAsync(int contextId, int handle, int trophyId, in FPlayStationUnlockTrophyCallBack? callback)
	{
		__UnlockTrophyWithContextIdAndHandleIdAsync_Internal(contextId, handle, trophyId, callback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int UnlockTrophyWithContextIdAndHandleId(int contextId, int handle, int trophyId);

	public unsafe static int UnlockTrophy(ref string userId, int trophyId)
	{
		FString userId2 = FString.AllocTemp(userId);
		int result = __UnlockTrophy_Internal(ref userId2, trophyId);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetUInt64(long proPtr, ref string key, long value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetUInt64_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetUInt32(long proPtr, ref string key, int value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetUInt32_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetString(long proPtr, ref string key, ref string value)
	{
		FString key2 = FString.AllocTemp(key);
		FString value2 = FString.AllocTemp(value);
		int result = __UdsEventPropertyObjectSetString_Internal(proPtr, ref key2, ref value2);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		value = FString.ToString(in value2);
		FString.NativeDestruct(&value2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetInt64(long proPtr, ref string key, long value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetInt64_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetInt32(long proPtr, ref string key, int value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetInt32_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetFloat64(long proPtr, ref string key, double value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetFloat64_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetFloat32(long proPtr, ref string key, float value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetFloat32_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyObjectSetBool(long proPtr, ref string key, bool value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyObjectSetBool_Internal(proPtr, ref key2, value);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static int UdsEventPropertyArraySetString(long proPtr, ref string key, ref TArray<string>? value)
	{
		FString key2 = FString.AllocTemp(key);
		int result = __UdsEventPropertyArraySetString_Internal(proPtr, ref key2, (value ?? new TArray<string>()).NativePtr);
		key = FString.ToString(in key2);
		FString.NativeDestruct(&key2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int TerminateWebBrowser();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void TerminateMessageDialog();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int ShowPsStoreIcon(int position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPlayerSessionJoinableUserType(int joinableUserType);

	public unsafe static int SceNpGetNpReachabilityState(ref string userId, ref int outState)
	{
		FString userId2 = FString.AllocTemp(userId);
		fixed (int* ptr = &outState)
		{
			void* ptr2 = ptr;
			int result = __SceNpGetNpReachabilityState_Internal(ref userId2, ref outState);
			userId = FString.ToString(in userId2);
			FString.NativeDestruct(&userId2);
			return result;
		}
	}

	public unsafe static void RemoveCacheElement(string key)
	{
		FString key2 = FString.AllocTemp(key);
		__RemoveCacheElement_Internal(in key2);
		FString.NativeDestruct(&key2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int RegisterUdsContext(int context, int handle);

	public unsafe static void RegisterTrophyContextAsync(ref int context, ref int handle, string optionsLong, in FPlayStationRegisterContextCallBack? callback)
	{
		FString optionsLong2 = FString.AllocTemp(optionsLong);
		fixed (int* ptr = &context)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &handle)
			{
				void* ptr4 = ptr3;
				__RegisterTrophyContextAsync_Internal(ref context, ref handle, in optionsLong2, callback?.NativePtr ?? 0);
				FString.NativeDestruct(&optionsLong2);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int PostUdsEvent(int context, int handle, long eventPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool PollWebBrowser();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int PollCheckoutDialogResult();

	public unsafe static int OpenWebView(ref string Url)
	{
		FString Url2 = FString.AllocTemp(Url);
		int result = __OpenWebView_Internal(ref Url2);
		Url = FString.ToString(in Url2);
		FString.NativeDestruct(&Url2);
		return result;
	}

	public unsafe static void OpenWebBrowser(ref string Url)
	{
		FString Url2 = FString.AllocTemp(Url);
		__OpenWebBrowser_Internal(ref Url2);
		Url = FString.ToString(in Url2);
		FString.NativeDestruct(&Url2);
	}

	public unsafe static void OpenMessageDialog(ref string userId, int openMode, int msgType, in FPlayStationOpenDialogCallBack? callback)
	{
		FString userId2 = FString.AllocTemp(userId);
		__OpenMessageDialog_Internal(ref userId2, openMode, msgType, callback?.NativePtr ?? 0);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
	}

	public unsafe static int OpenCheckoutDialog(ref string ProductLabel)
	{
		FString ProductLabel2 = FString.AllocTemp(ProductLabel);
		int result = __OpenCheckoutDialog_Internal(ref ProductLabel2);
		ProductLabel = FString.ToString(in ProductLabel2);
		FString.NativeDestruct(&ProductLabel2);
		return result;
	}

	public unsafe static void NotifyPremiumFeature(ref string userId, bool isPlayStationOnly)
	{
		FString userId2 = FString.AllocTemp(userId);
		__NotifyPremiumFeature_Internal(ref userId2, isPlayStationOnly);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
	}

	public unsafe static void NotifyPremium(ref string userId)
	{
		FString userId2 = FString.AllocTemp(userId);
		__NotifyPremium_Internal(ref userId2);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LeavePlayerSession();

	public unsafe static void JoinPlayerSession(ref string playerSessionId)
	{
		FString playerSessionId2 = FString.AllocTemp(playerSessionId);
		__JoinPlayerSession_Internal(ref playerSessionId2);
		playerSessionId = FString.ToString(in playerSessionId2);
		FString.NativeDestruct(&playerSessionId2);
	}

	public unsafe static int InitWebApi(ref string userId)
	{
		FString userId2 = FString.AllocTemp(userId);
		int result = __InitWebApi_Internal(ref userId2);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int InitNpUniversalDataSystem(int poolSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int HidePsStoreIcon();

	public unsafe static string GetUserIdByAccountId(ref string accountId)
	{
		FString accountId2 = FString.AllocTemp(accountId);
		string result = FString.ToStringAndDeleteNativePtr(__GetUserIdByAccountId_Internal(ref accountId2));
		accountId = FString.ToString(in accountId2);
		FString.NativeDestruct(&accountId2);
		return result;
	}

	public unsafe static string GetUserId()
	{
		return FString.ToStringAndDeleteNativePtr(__GetUserId_Internal());
	}

	public unsafe static void GetTrophyListWithContextIdAndHandleIdAsync(ref int inputOffset, int length, int context, int handle, in FGetTrophyCallBack? callback)
	{
		fixed (int* ptr = &inputOffset)
		{
			void* ptr2 = ptr;
			__GetTrophyListWithContextIdAndHandleIdAsync_Internal(ref inputOffset, length, context, handle, callback?.NativePtr ?? 0);
		}
	}

	public unsafe static FTrophyInfoData GetTrophyListWithContextIdAndHandleId(int context, int handle, ref int inputOffset, int length)
	{
		fixed (int* ptr = &inputOffset)
		{
			void* ptr2 = ptr;
			return new FTrophyInfoData(__GetTrophyListWithContextIdAndHandleId_Internal(context, handle, ref inputOffset, length), null);
		}
	}

	public unsafe static FTrophyInfoData GetTrophyList(ref string userId, ref int inputOffset, int length)
	{
		FString userId2 = FString.AllocTemp(userId);
		fixed (int* ptr = &inputOffset)
		{
			void* ptr2 = ptr;
			FTrophyInfoData result = new FTrophyInfoData(__GetTrophyList_Internal(ref userId2, ref inputOffset, length), null);
			userId = FString.ToString(in userId2);
			FString.NativeDestruct(&userId2);
			return result;
		}
	}

	public static TArray<FProductData> GetStoreProductsWithParams(int ServiceLabel, int Offset, int Limit)
	{
		return new TArray<FProductData>(__GetStoreProductsWithParams_Internal(ServiceLabel, Offset, Limit), null);
	}

	public static TArray<FProductData> GetStoreProducts()
	{
		return new TArray<FProductData>(__GetStoreProducts_Internal(), null);
	}

	public unsafe static string GetPlayerIdByPlayerSessionId(ref string playerSessionId)
	{
		FString playerSessionId2 = FString.AllocTemp(playerSessionId);
		string result = FString.ToStringAndDeleteNativePtr(__GetPlayerIdByPlayerSessionId_Internal(ref playerSessionId2));
		playerSessionId = FString.ToString(in playerSessionId2);
		FString.NativeDestruct(&playerSessionId2);
		return result;
	}

	public unsafe static string GetOnlineIdByUserId(ref string userId)
	{
		FString userId2 = FString.AllocTemp(userId);
		string result = FString.ToStringAndDeleteNativePtr(__GetOnlineIdByUserId_Internal(ref userId2));
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	public static void GetMessageDialogStateAsync(in FPlayStationGetDialogStatusCallBack? callback)
	{
		__GetMessageDialogStateAsync_Internal(callback?.NativePtr ?? 0);
	}

	public unsafe static int GetIdToken(ref string ClientId, ref string ClientSecret, ref string Scope, ref string IdToken)
	{
		FString ClientId2 = FString.AllocTemp(ClientId);
		FString ClientSecret2 = FString.AllocTemp(ClientSecret);
		FString Scope2 = FString.AllocTemp(Scope);
		FString IdToken2 = FString.AllocTemp(IdToken);
		int result = __GetIdToken_Internal(ref ClientId2, ref ClientSecret2, ref Scope2, ref IdToken2);
		ClientId = FString.ToString(in ClientId2);
		FString.NativeDestruct(&ClientId2);
		ClientSecret = FString.ToString(in ClientSecret2);
		FString.NativeDestruct(&ClientSecret2);
		Scope = FString.ToString(in Scope2);
		FString.NativeDestruct(&Scope2);
		IdToken = FString.ToString(in IdToken2);
		FString.NativeDestruct(&IdToken2);
		return result;
	}

	public unsafe static string GetCountryCodeByUserId(ref string userId)
	{
		FString userId2 = FString.AllocTemp(userId);
		string result = FString.ToStringAndDeleteNativePtr(__GetCountryCodeByUserId_Internal(ref userId2));
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	public unsafe static void GetCommunicationRestrictionStatusAsync(ref string accountId, in FPlayStationGetCommunicationStatusCallBack? callback)
	{
		FString accountId2 = FString.AllocTemp(accountId);
		__GetCommunicationRestrictionStatusAsync_Internal(ref accountId2, callback?.NativePtr ?? 0);
		accountId = FString.ToString(in accountId2);
		FString.NativeDestruct(&accountId2);
	}

	public unsafe static string GetCacheMapElement(string key)
	{
		FString key2 = FString.AllocTemp(key);
		string result = FString.ToStringAndDeleteNativePtr(__GetCacheMapElement_Internal(in key2));
		FString.NativeDestruct(&key2);
		return result;
	}

	public unsafe static void GetBlockUserListAsync(ref int offset, ref int limit, in FPlayStationGetBlockResult? Delegate)
	{
		fixed (int* ptr = &offset)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &limit)
			{
				void* ptr4 = ptr3;
				__GetBlockUserListAsync_Internal(ref offset, ref limit, Delegate?.NativePtr ?? 0);
			}
		}
	}

	public unsafe static FBlockUserData GetBlockUserList(ref int offset, ref int limit)
	{
		fixed (int* ptr = &offset)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &limit)
			{
				void* ptr4 = ptr3;
				return new FBlockUserData(__GetBlockUserList_Internal(ref offset, ref limit), null);
			}
		}
	}

	public unsafe static int GetAuthCode(ref string ClientId, ref string Scope, ref string AuthCode, ref int IssuerId)
	{
		FString ClientId2 = FString.AllocTemp(ClientId);
		FString Scope2 = FString.AllocTemp(Scope);
		FString AuthCode2 = FString.AllocTemp(AuthCode);
		fixed (int* ptr = &IssuerId)
		{
			void* ptr2 = ptr;
			int result = __GetAuthCode_Internal(ref ClientId2, ref Scope2, ref AuthCode2, ref IssuerId);
			ClientId = FString.ToString(in ClientId2);
			FString.NativeDestruct(&ClientId2);
			Scope = FString.ToString(in Scope2);
			FString.NativeDestruct(&Scope2);
			AuthCode = FString.ToString(in AuthCode2);
			FString.NativeDestruct(&AuthCode2);
			return result;
		}
	}

	public unsafe static string GetAccountIdByUserId(ref string userId)
	{
		FString userId2 = FString.AllocTemp(userId);
		string result = FString.ToStringAndDeleteNativePtr(__GetAccountIdByUserId_Internal(ref userId2));
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int DestroyUdsHandle(int handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int DestroyUdsEvent(long eventPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int DestroyUdsContext(int context);

	public unsafe static void DestroyTrophyHandleAsync(ref int handle, in FPlayStationDestroyHandleCallBack? callback)
	{
		fixed (int* ptr = &handle)
		{
			void* ptr2 = ptr;
			__DestroyTrophyHandleAsync_Internal(ref handle, callback?.NativePtr ?? 0);
		}
	}

	public unsafe static void DestroyTrophyContextAsync(ref int context, in FPlayStationDestroyContextCallBack? callback)
	{
		fixed (int* ptr = &context)
		{
			void* ptr2 = ptr;
			__DestroyTrophyContextAsync_Internal(ref context, callback?.NativePtr ?? 0);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int CreateUdsHandle(ref int handle);

	public unsafe static int CreateUdsEvent(ref string eventName, ref long outEventPtr, ref long outProPtr)
	{
		FString eventName2 = FString.AllocTemp(eventName);
		fixed (long* ptr = &outEventPtr)
		{
			void* ptr2 = ptr;
			fixed (long* ptr3 = &outProPtr)
			{
				void* ptr4 = ptr3;
				int result = __CreateUdsEvent_Internal(ref eventName2, ref outEventPtr, ref outProPtr);
				eventName = FString.ToString(in eventName2);
				FString.NativeDestruct(&eventName2);
				return result;
			}
		}
	}

	public unsafe static int CreateUdsContext(ref string userId, ref int context)
	{
		FString userId2 = FString.AllocTemp(userId);
		fixed (int* ptr = &context)
		{
			void* ptr2 = ptr;
			int result = __CreateUdsContext_Internal(ref userId2, ref context);
			userId = FString.ToString(in userId2);
			FString.NativeDestruct(&userId2);
			return result;
		}
	}

	public static void CreateTrophyHandleAsync(in FPlayStationCreateHandleCallBack? callback)
	{
		__CreateTrophyHandleAsync_Internal(callback?.NativePtr ?? 0);
	}

	public unsafe static void CreateTrophyContextAsync(string userId, int serviceLabel, string optionsLong, in FPlayStationCreateContextCallBack? callback)
	{
		FString userId2 = FString.AllocTemp(userId);
		FString optionsLong2 = FString.AllocTemp(optionsLong);
		__CreateTrophyContextAsync_Internal(in userId2, serviceLabel, in optionsLong2, callback?.NativePtr ?? 0);
		FString.NativeDestruct(&userId2);
		FString.NativeDestruct(&optionsLong2);
	}

	public unsafe static string CreatePlayerSession(int joinableUserType, ref string playerId)
	{
		FString playerId2 = FString.AllocTemp(playerId);
		string result = FString.ToStringAndDeleteNativePtr(__CreatePlayerSession_Internal(joinableUserType, ref playerId2));
		playerId = FString.ToString(in playerId2);
		FString.NativeDestruct(&playerId2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int CloseWebBrowser();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearJoinSessionHandle();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearJoinSessionDelegate();

	public unsafe static int CheckUserPremium(ref string userId)
	{
		FString userId2 = FString.AllocTemp(userId);
		int result = __CheckUserPremium_Internal(ref userId2);
		userId = FString.ToString(in userId2);
		FString.NativeDestruct(&userId2);
		return result;
	}

	public unsafe static string CheckJoinSession()
	{
		return FString.ToStringAndDeleteNativePtr(__CheckJoinSession_Internal());
	}

	public static void AddJoinSessionDelegate(in FJoinSessionCallBack? InDelegate)
	{
		__AddJoinSessionDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public unsafe static void AddCacheMapElement(string key, string value)
	{
		FString key2 = FString.AllocTemp(key);
		FString value2 = FString.AllocTemp(value);
		__AddCacheMapElement_Internal(in key2, in value2);
		FString.NativeDestruct(&key2);
		FString.NativeDestruct(&value2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int AbortUdsHandle(int handle);

	public unsafe static void AbortTrophyHandleAsync(ref int handle, in FPlayStationAbortHandleCallBack? callback)
	{
		fixed (int* ptr = &handle)
		{
			void* ptr2 = ptr;
			__AbortTrophyHandleAsync_Internal(ref handle, callback?.NativePtr ?? 0);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateTrophyProgressWithContextIdAndHandleIdAsync_Internal(int context, int handle, int trophyId, int progress, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UpdateTrophyProgress_Internal(ref FString userId, int trophyId, int progress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlockTrophyWithContextIdAndHandleIdAsync_Internal(int contextId, int handle, int trophyId, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UnlockTrophy_Internal(ref FString userId, int trophyId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetUInt64_Internal(long proPtr, ref FString key, long value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetUInt32_Internal(long proPtr, ref FString key, int value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetString_Internal(long proPtr, ref FString key, ref FString value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetInt64_Internal(long proPtr, ref FString key, long value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetInt32_Internal(long proPtr, ref FString key, int value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetFloat64_Internal(long proPtr, ref FString key, double value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetFloat32_Internal(long proPtr, ref FString key, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyObjectSetBool_Internal(long proPtr, ref FString key, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UdsEventPropertyArraySetString_Internal(long proPtr, ref FString key, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SceNpGetNpReachabilityState_Internal(ref FString userId, ref int outState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveCacheElement_Internal(in FString key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterTrophyContextAsync_Internal(ref int context, ref int handle, in FString optionsLong, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __OpenWebView_Internal(ref FString Url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenWebBrowser_Internal(ref FString Url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenMessageDialog_Internal(ref FString userId, int openMode, int msgType, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __OpenCheckoutDialog_Internal(ref FString ProductLabel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyPremiumFeature_Internal(ref FString userId, bool isPlayStationOnly);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyPremium_Internal(ref FString userId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __JoinPlayerSession_Internal(ref FString playerSessionId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __InitWebApi_Internal(ref FString userId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetUserIdByAccountId_Internal(ref FString accountId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetUserId_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTrophyListWithContextIdAndHandleIdAsync_Internal(ref int inputOffset, int length, int context, int handle, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTrophyListWithContextIdAndHandleId_Internal(int context, int handle, ref int inputOffset, int length);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTrophyList_Internal(ref FString userId, ref int inputOffset, int length);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStoreProductsWithParams_Internal(int ServiceLabel, int Offset, int Limit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStoreProducts_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPlayerIdByPlayerSessionId_Internal(ref FString playerSessionId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetOnlineIdByUserId_Internal(ref FString userId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetMessageDialogStateAsync_Internal(nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIdToken_Internal(ref FString ClientId, ref FString ClientSecret, ref FString Scope, ref FString IdToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCountryCodeByUserId_Internal(ref FString userId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetCommunicationRestrictionStatusAsync_Internal(ref FString accountId, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCacheMapElement_Internal(in FString key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetBlockUserListAsync_Internal(ref int offset, ref int limit, nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBlockUserList_Internal(ref int offset, ref int limit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAuthCode_Internal(ref FString ClientId, ref FString Scope, ref FString AuthCode, ref int IssuerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAccountIdByUserId_Internal(ref FString userId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyTrophyHandleAsync_Internal(ref int handle, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyTrophyContextAsync_Internal(ref int context, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CreateUdsEvent_Internal(ref FString eventName, ref long outEventPtr, ref long outProPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CreateUdsContext_Internal(ref FString userId, ref int context);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateTrophyHandleAsync_Internal(nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateTrophyContextAsync_Internal(in FString userId, int serviceLabel, in FString optionsLong, nint callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __CreatePlayerSession_Internal(int joinableUserType, ref FString playerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CheckUserPremium_Internal(ref FString userId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __CheckJoinSession_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddJoinSessionDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCacheMapElement_Internal(in FString key, in FString value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AbortTrophyHandleAsync_Internal(ref int handle, nint callback);

	static UKuroStaticPS5Library()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticPS5Library");
	}

	protected UKuroStaticPS5Library(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
