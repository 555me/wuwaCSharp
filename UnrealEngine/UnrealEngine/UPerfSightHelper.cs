using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/PerfSight.PerfSightHelper")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UPerfSightHelper : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/PerfSight.PerfSightHelper";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPerfSightHelper()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPerfSightHelper(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void UpdateNetLatency(int latency, string customInfo = "", string ipAddress = "")
	{
		FString customInfo2 = FString.AllocTemp(customInfo);
		FString ipAddress2 = FString.AllocTemp(ipAddress);
		__UpdateNetLatency_Internal(latency, in customInfo2, in ipAddress2);
		FString.NativeDestruct(&customInfo2);
		FString.NativeDestruct(&ipAddress2);
	}

	public unsafe static void SetVersionIden(string versionName)
	{
		FString versionName2 = FString.AllocTemp(versionName);
		__SetVersionIden_Internal(in versionName2);
		FString.NativeDestruct(&versionName2);
	}

	public unsafe static void SetUserId(string UserId)
	{
		FString UserId2 = FString.AllocTemp(UserId);
		__SetUserId_Internal(in UserId2);
		FString.NativeDestruct(&UserId2);
	}

	public unsafe static void SetUploadServerURL(string url)
	{
		FString url2 = FString.AllocTemp(url);
		__SetUploadServerURL_Internal(in url2);
		FString.NativeDestruct(&url2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetTargetFrameRate(int target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetQuality(int quality);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPostValueStrMaxLen(int length);

	public unsafe static void SetPCServerURL(string url)
	{
		FString url2 = FString.AllocTemp(url);
		__SetPCServerURL_Internal(in url2);
		FString.NativeDestruct(&url2);
	}

	public unsafe static void SetPCAppVersion(string appVer)
	{
		FString appVer2 = FString.AllocTemp(appVer);
		__SetPCAppVersion_Internal(in appVer2);
		FString.NativeDestruct(&appVer2);
	}

	public unsafe static void SetMatchId(string matchId)
	{
		FString matchId2 = FString.AllocTemp(matchId);
		__SetMatchId_Internal(in matchId2);
		FString.NativeDestruct(&matchId2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCustomizedDeviceClass(int deviceLevel);

	public unsafe static void PostValueS(string catgory, string key, string value)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		FString value2 = FString.AllocTemp(value);
		__PostValueS_Internal(in catgory2, in key2, in value2);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
		FString.NativeDestruct(&value2);
	}

	public unsafe static void PostValueI3(string catgory, string key, int a, int b, int c)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		__PostValueI3_Internal(in catgory2, in key2, a, b, c);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void PostValueI2(string catgory, string key, int a, int b)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		__PostValueI2_Internal(in catgory2, in key2, a, b);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void PostValueI1(string catgory, string key, int a)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		__PostValueI1_Internal(in catgory2, in key2, a);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void PostValueF3(string catgory, string key, float a, float b, float c)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		__PostValueF3_Internal(in catgory2, in key2, a, b, c);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void PostValueF2(string catgory, string key, float a, float b)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		__PostValueF2_Internal(in catgory2, in key2, a, b);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void PostValueF1(string catgory, string key, float a)
	{
		FString catgory2 = FString.AllocTemp(catgory);
		FString key2 = FString.AllocTemp(key);
		__PostValueF1_Internal(in catgory2, in key2, a);
		FString.NativeDestruct(&catgory2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void PostNetworkLatency(int latency, string customInfo = "", string ipAddress = "")
	{
		FString customInfo2 = FString.AllocTemp(customInfo);
		FString ipAddress2 = FString.AllocTemp(ipAddress);
		__PostNetworkLatency_Internal(latency, in customInfo2, in ipAddress2);
		FString.NativeDestruct(&customInfo2);
		FString.NativeDestruct(&ipAddress2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void PostFrame(float deltatime);

	public unsafe static void PostEvent(int key, string info = "NA")
	{
		FString info2 = FString.AllocTemp(info);
		__PostEvent_Internal(key, in info2);
		FString.NativeDestruct(&info2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MarkLevelLoadCompleted();

	public unsafe static void MarkLevelLoad(string SceneName, int quality = 0)
	{
		FString SceneName2 = FString.AllocTemp(SceneName);
		__MarkLevelLoad_Internal(in SceneName2, quality);
		FString.NativeDestruct(&SceneName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MarkLevelFin();

	public unsafe static void InitContext(string AppID)
	{
		FString AppID2 = FString.AllocTemp(AppID);
		__InitContext_Internal(in AppID2);
		FString.NativeDestruct(&AppID2);
	}

	public unsafe static int GetDeviceLevelByQcc(string configName, string gpuFamily)
	{
		FString configName2 = FString.AllocTemp(configName);
		FString gpuFamily2 = FString.AllocTemp(gpuFamily);
		int result = __GetDeviceLevelByQcc_Internal(in configName2, in gpuFamily2);
		FString.NativeDestruct(&configName2);
		FString.NativeDestruct(&gpuFamily2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EndTupleWrap();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EndTag();

	public unsafe static void EndExtTag(string TagName)
	{
		FString TagName2 = FString.AllocTemp(TagName);
		__EndExtTag_Internal(in TagName2);
		FString.NativeDestruct(&TagName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EndExclude();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableDebugMode();

	public unsafe static void BeginTupleWrap(string key)
	{
		FString key2 = FString.AllocTemp(key);
		__BeginTupleWrap_Internal(in key2);
		FString.NativeDestruct(&key2);
	}

	public unsafe static void BeginTag(string TagName)
	{
		FString TagName2 = FString.AllocTemp(TagName);
		__BeginTag_Internal(in TagName2);
		FString.NativeDestruct(&TagName2);
	}

	public unsafe static void BeginExtTag(string TagName)
	{
		FString TagName2 = FString.AllocTemp(TagName);
		__BeginExtTag_Internal(in TagName2);
		FString.NativeDestruct(&TagName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BeginExclude();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateNetLatency_Internal(int latency, in FString customInfo, in FString ipAddress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVersionIden_Internal(in FString versionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUserId_Internal(in FString UserId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUploadServerURL_Internal(in FString url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPCServerURL_Internal(in FString url);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPCAppVersion_Internal(in FString appVer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMatchId_Internal(in FString matchId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueS_Internal(in FString catgory, in FString key, in FString value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueI3_Internal(in FString catgory, in FString key, int a, int b, int c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueI2_Internal(in FString catgory, in FString key, int a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueI1_Internal(in FString catgory, in FString key, int a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueF3_Internal(in FString catgory, in FString key, float a, float b, float c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueF2_Internal(in FString catgory, in FString key, float a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostValueF1_Internal(in FString catgory, in FString key, float a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostNetworkLatency_Internal(int latency, in FString customInfo, in FString ipAddress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostEvent_Internal(int key, in FString info);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkLevelLoad_Internal(in FString SceneName, int quality);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitContext_Internal(in FString AppID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDeviceLevelByQcc_Internal(in FString configName, in FString gpuFamily);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndExtTag_Internal(in FString TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginTupleWrap_Internal(in FString key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginTag_Internal(in FString TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginExtTag_Internal(in FString TagName);

	static UPerfSightHelper()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/PerfSight.PerfSightHelper");
	}

	protected UPerfSightHelper(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
